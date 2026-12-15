#pragma once
// Feature-layer scan engine. One fixed-tick thread, one batched read per tick,
// and no handle of its own - it borrows sx::mem::GameProcess.
//
// ROB RUN is Unity IL2CPP, so traversal starts at the GameAssembly.dll module
// base and follows a chain of static-field offsets. There is no UWorld/GNames.
#include <atomic>
#include <cstdint>
#include <mutex>
#include <string>
#include <thread>
#include <vector>

#include "sx/mem/process.hpp"

namespace sx::features {

enum class Risk { Green, Amber, Red };

struct Entity {
    uintptr_t address = 0;
    float x = 0.0f;
    float y = 0.0f;
    float z = 0.0f;
    float distance = 0.0f;
    uint32_t kind = 0;
};

struct Snapshot {
    uint64_t tick = 0;
    uint64_t takenMs = 0;
    bool resolved = false;
    std::vector<Entity> entities;
};

// A pack is build-keyed. Chains are static-field offsets from the module base,
// each step dereferenced before the next is added.
struct OffsetsPack {
    std::string buildHash;
    std::string module = "GameAssembly.dll";
    std::vector<uint32_t> localChain;
    std::vector<uint32_t> listChain;
    uint32_t listCountOffset = 0;
    uint32_t listStride = 8;
    std::vector<uint32_t> entityChain;
    uint32_t kindOffset = 0;
    float maxDistance = 500.0f;
};

// Parses a pack. Returns false and fills `error` on any structural problem, so a
// half-written pack fails loudly instead of scanning nonsense.
bool LoadPack(const std::wstring& path, const std::string& buildHash, OffsetsPack& out,
              std::string& error);

class Scanner {
public:
    ~Scanner();

    void Attach(sx::mem::GameProcess* game);
    bool Start(const OffsetsPack& pack, uint32_t intervalMs = 50);
    void Stop();

    bool running() const { return running_; }
    uint64_t ticks() const { return ticks_; }
    Snapshot Latest() const;

private:
    void Run();
    bool Resolve(uintptr_t moduleBase, uintptr_t& listOut, uint32_t& countOut) const;
    bool FollowChain(uintptr_t base, const std::vector<uint32_t>& chain, uintptr_t& out) const;

    sx::mem::GameProcess* game_ = nullptr;
    OffsetsPack pack_{};
    std::thread thread_;
    std::atomic<bool> running_{false};
    std::atomic<bool> stop_{false};
    std::atomic<uint64_t> ticks_{0};
    mutable std::mutex lock_;
    Snapshot snapshot_{};
};

}  // namespace sx::features