// Feature-layer scan engine. One thread, one batched read per tick, no second
// handle on the game.
#include "sx/features/scanner.hpp"
#include "sx/mem/modules.hpp"

#include <algorithm>
#include <chrono>
#include <cmath>
#include <cstring>
#include <fstream>
#include <sstream>

namespace sx::features {
namespace {

constexpr size_t kMaxEntities = 512;

uint32_t ParseUint(const std::string& text, size_t& cursor) {
    while (cursor < text.size() && !std::isdigit(static_cast<unsigned char>(text[cursor]))) ++cursor;
    uint32_t value = 0;
    while (cursor < text.size() && std::isdigit(static_cast<unsigned char>(text[cursor]))) {
        value = value * 10 + static_cast<uint32_t>(text[cursor] - '0');
        ++cursor;
    }
    return value;
}

std::string ParseString(const std::string& text, size_t& cursor) {
    const size_t open = text.find('"', cursor);
    if (open == std::string::npos) { cursor = text.size(); return {}; }
    const size_t close = text.find('"', open + 1);
    if (close == std::string::npos) { cursor = text.size(); return {}; }
    cursor = close + 1;
    return text.substr(open + 1, close - open - 1);
}

bool SeekKey(const std::string& text, const char* key, size_t& cursor) {
    const std::string needle = std::string("\"") + key + "\"";
    const size_t at = text.find(needle, cursor);
    if (at == std::string::npos) return false;
    const size_t colon = text.find(':', at + needle.size());
    if (colon == std::string::npos) return false;
    cursor = colon + 1;
    return true;
}

bool ParseChain(const std::string& text, const char* key, std::vector<uint32_t>& out,
                std::string& error) {
    size_t cursor = 0;
    if (!SeekKey(text, key, cursor)) { error = std::string("missing key: ") + key; return false; }
    const size_t open = text.find('[', cursor);
    const size_t close = text.find(']', cursor);
    if (open == std::string::npos || close == std::string::npos || close < open) {
        error = std::string("malformed array: ") + key;
        return false;
    }
    out.clear();
    size_t scan = open + 1;
    while (scan < close) {
        while (scan < close && !std::isdigit(static_cast<unsigned char>(text[scan]))) ++scan;
        if (scan >= close) break;
        out.push_back(ParseUint(text, scan));
    }
    if (out.empty()) { error = std::string("empty chain: ") + key; return false; }
    return true;
}

}  // namespace

bool LoadPack(const std::wstring& path, const std::string& buildHash, OffsetsPack& out,
              std::string& error) {
    std::ifstream file(path, std::ios::binary);
    if (!file) { error = "cannot open pack"; return false; }
    std::stringstream buffer;
    buffer << file.rdbuf();
    const std::string text = buffer.str();
    if (text.empty()) { error = "empty pack"; return false; }

    size_t cursor = 0;
    if (SeekKey(text, "buildHash", cursor)) out.buildHash = ParseString(text, cursor);
    if (!out.buildHash.empty() && out.buildHash != buildHash) {
        error = "pack build hash " + out.buildHash + " != " + buildHash;
        return false;
    }
    cursor = 0;
    if (SeekKey(text, "module", cursor)) out.module = ParseString(text, cursor);

    if (!ParseChain(text, "localChain", out.localChain, error)) return false;
    if (!ParseChain(text, "listChain", out.listChain, error)) return false;
    if (!ParseChain(text, "entityChain", out.entityChain, error)) return false;

    size_t scan = 0;
    if (SeekKey(text, "listCountOffset", scan)) out.listCountOffset = ParseUint(text, scan);
    scan = 0;
    if (SeekKey(text, "listStride", scan)) out.listStride = ParseUint(text, scan);
    scan = 0;
    if (SeekKey(text, "kindOffset", scan)) out.kindOffset = ParseUint(text, scan);

    if (out.listStride == 0) { error = "listStride is zero"; return false; }
    return true;
}

Scanner::~Scanner() { Stop(); }

void Scanner::Attach(sx::mem::GameProcess* game) { game_ = game; }

Snapshot Scanner::Latest() const {
    std::lock_guard<std::mutex> guard(lock_);
    return snapshot_;
}

bool Scanner::Start(const OffsetsPack& pack, uint32_t intervalMs) {
    if (!game_ || !game_->valid()) return false;
    if (running_) return true;
    pack_ = pack;
    stop_ = false;
    running_ = true;
    thread_ = std::thread([this, intervalMs] {
        while (!stop_) {
            Run();
            std::this_thread::sleep_for(std::chrono::milliseconds(intervalMs));
        }
    });
    return true;
}

void Scanner::Stop() {
    if (!running_) return;
    stop_ = true;
    if (thread_.joinable()) thread_.join();
    running_ = false;
}

bool Scanner::FollowChain(uintptr_t base, const std::vector<uint32_t>& chain,
                          uintptr_t& out) const {
    uintptr_t current = base;
    for (const uint32_t offset : chain) {
        current += offset;
        auto value = game_->ReadObject<uintptr_t>(current);
        if (!value.ok() || value.value() == 0) return false;
        current = value.value();
    }
    out = current;
    return true;
}

bool Scanner::Resolve(uintptr_t moduleBase, uintptr_t& listOut, uint32_t& countOut) const {
    uintptr_t list = 0;
    if (!FollowChain(moduleBase, pack_.listChain, list)) return false;
    auto count = game_->ReadObject<uint32_t>(list + pack_.listCountOffset);
    if (!count.ok()) return false;
    listOut = list;
    countOut = static_cast<uint32_t>((std::min)(static_cast<size_t>(count.value()), kMaxEntities));
    return countOut > 0;
}

void Scanner::Run() {
    if (!game_ || !game_->valid()) return;
    ++ticks_;

    Snapshot next;
    next.tick = ticks_.load();
    next.takenMs = ::GetTickCount64();

    auto publish = [this, &next] {
        std::lock_guard<std::mutex> guard(lock_);
        snapshot_ = next;
    };

    auto modules = sx::mem::SnapshotModules(game_->pid(), nullptr);
    if (!modules.ok()) { publish(); return; }

    uintptr_t moduleBase = 0;
    for (const auto& module : modules.value()) {
        if (module.name == pack_.module) { moduleBase = module.base; break; }
    }
    if (moduleBase == 0) { publish(); return; }

    uintptr_t local = 0;
    const bool haveLocal = FollowChain(moduleBase, pack_.localChain, local);
    float lx = 0.0f, ly = 0.0f, lz = 0.0f;
    if (haveLocal) {
        auto position = game_->Read(local, 12);
        if (position.ok()) {
            std::memcpy(&lx, position.value().data(), 4);
            std::memcpy(&ly, position.value().data() + 4, 4);
            std::memcpy(&lz, position.value().data() + 8, 4);
        }
    }

    uintptr_t list = 0;
    uint32_t count = 0;
    if (!Resolve(moduleBase, list, count)) { publish(); return; }

    std::vector<sx::mem::ReadRequest> slots;
    slots.reserve(count);
    for (uint32_t i = 0; i < count; ++i) {
        slots.push_back({list + 4 + static_cast<uintptr_t>(i) * pack_.listStride,
                         sizeof(uintptr_t)});
    }
    auto pointers = game_->ReadBatch(slots);
    if (!pointers.ok()) { publish(); return; }

    std::vector<uintptr_t> resolved;
    resolved.reserve(pointers.value().size());
    for (const auto& pointer : pointers.value()) {
        if (!pointer.ok || pointer.bytes.size() < sizeof(uintptr_t)) continue;
        uintptr_t entity = 0;
        std::memcpy(&entity, pointer.bytes.data(), sizeof(uintptr_t));
        if (entity != 0) resolved.push_back(entity);
    }

    for (const uint32_t offset : pack_.entityChain) {
        if (resolved.empty()) break;
        std::vector<sx::mem::ReadRequest> hop;
        hop.reserve(resolved.size());
        for (const uintptr_t address : resolved) {
            hop.push_back({address + offset, sizeof(uintptr_t)});
        }
        auto results = game_->ReadBatch(hop);
        if (!results.ok()) break;
        std::vector<uintptr_t> survivors;
        survivors.reserve(results.value().size());
        for (const auto& result : results.value()) {
            if (!result.ok || result.bytes.size() < sizeof(uintptr_t)) continue;
            uintptr_t value = 0;
            std::memcpy(&value, result.bytes.data(), sizeof(uintptr_t));
            if (value != 0) survivors.push_back(value);
        }
        resolved = std::move(survivors);
    }

    std::vector<sx::mem::ReadRequest> positions;
    positions.reserve(resolved.size());
    for (const uintptr_t address : resolved) positions.push_back({address, 12});
    auto read = game_->ReadBatch(positions);
    if (!read.ok()) { publish(); return; }

    next.resolved = true;
    next.entities.reserve(read.value().size());
    for (const auto& item : read.value()) {
        if (!item.ok || item.bytes.size() < 12) continue;
        Entity entity;
        entity.address = item.address;
        std::memcpy(&entity.x, item.bytes.data(), 4);
        std::memcpy(&entity.y, item.bytes.data() + 4, 4);
        std::memcpy(&entity.z, item.bytes.data() + 8, 4);
        if (!std::isfinite(entity.x) || !std::isfinite(entity.y) || !std::isfinite(entity.z)) {
            continue;
        }
        if (haveLocal) {
            const float dx = entity.x - lx;
            const float dy = entity.y - ly;
            const float dz = entity.z - lz;
            entity.distance = std::sqrt(dx * dx + dy * dy + dz * dz);
            if (entity.distance > pack_.maxDistance) continue;
        }
        next.entities.push_back(entity);
    }

    publish();
}

}  // namespace sx::features