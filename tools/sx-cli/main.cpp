// sx-cli — self-test and control harness.
//   sx-cli selftest     protocol, crypto, journal, discovery, handle discipline
//   sx-cli status       status snapshot from a running sx-core
//   sx-cli shutdown     ask sx-core to stop
// Exit 0 only when every check passes.
#include <windows.h>

#include <array>
#include <cctype>
#include <cstdio>
#include <cstdlib>
#include <cstring>
#include <string>
#include <vector>

#include "sx/buildhash.hpp"
#include "sx/config.hpp"
#include "sx/features/scanner.hpp"
#include "sx/discovery.hpp"
#include "sx/ipc/pipe.hpp"
#include "sx/journal.hpp"
#include "sx/mem/modules.hpp"
#include "sx/mem/process.hpp"
#include "sx/paths.hpp"
#include "sx/probe.hpp"
#include "sx/setup.hpp"
#include "sx/sha256.hpp"
#include "sx/strings.hpp"
#include "sx/win32.hpp"

namespace {

int g_checks = 0;
int g_failures = 0;

void Check(bool condition, const char* name, const std::string& detail = {}) {
    ++g_checks;
    if (condition) {
        std::printf("  PASS  %s\n", name);
        return;
    }
    ++g_failures;
    std::printf("  FAIL  %s%s%s\n", name, detail.empty() ? "" : " - ", detail.c_str());
}

std::wstring TempDir() {
    wchar_t base[MAX_PATH];
    const DWORD len = ::GetTempPathW(MAX_PATH, base);
    std::wstring path = std::wstring(base, len) + L"sx-" + sx::ToUtf16(sx::Uuid4().substr(0, 8));
    ::CreateDirectoryW(path.c_str(), nullptr);
    return path;
}

void WriteFileBytes(const std::wstring& path, const std::string& bytes) {
    sx::UniqueHandle file(::CreateFileW(path.c_str(), GENERIC_WRITE, 0, nullptr, CREATE_ALWAYS,
                                        FILE_ATTRIBUTE_NORMAL, nullptr),
                          sx::HandleCloser{});
    DWORD written = 0;
    if (file) ::WriteFile(file.get(), bytes.data(), static_cast<DWORD>(bytes.size()), &written, nullptr);
}

/** Minimal valid x64 PE header window used by the discovery/buildhash tests. */
std::string FakePeImage() {
    std::string image(sx::kHeaderWindow, '\0');
    image[0] = 'M';
    image[1] = 'Z';
    const uint32_t peOffset = 0x80;
    std::memcpy(&image[0x3C], &peOffset, sizeof(peOffset));
    std::memcpy(&image[0x80], "PE\0\0", 4);
    const uint16_t machine = 0x8664;
    std::memcpy(&image[0x84], &machine, sizeof(machine));
    const uint32_t timestamp = 0x5F5E1000;
    std::memcpy(&image[0x88], &timestamp, sizeof(timestamp));
    const uint16_t magic = 0x20B;
    std::memcpy(&image[0x98], &magic, sizeof(magic));
    const uint32_t imageSize = 0x40000;
    std::memcpy(&image[0x98 + 56], &imageSize, sizeof(imageSize));
    return image;
}

// ---------------------------------------------------------------- selftests

void TestSha256() {
    std::printf("[sha256]\n");
    static const char* kEmpty = "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855";
    static const char* kAbc = "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad";
    const std::string emptyHex = sx::HexEncode(sx::Sha256::Digest("").data(), 32);
    Check(emptyHex == kEmpty, "empty digest", emptyHex);
    const std::string abcHex = sx::HexEncode(sx::Sha256::Digest("abc").data(), 32);
    Check(abcHex == kAbc, "abc digest", abcHex);
    sx::Sha256 hash;
    hash.Update("a");
    hash.Update("b");
    hash.Update("c");
    const std::string splitHex = sx::HexEncode(hash.Finish().data(), 32);
    Check(splitHex == kAbc, "chunked equals single shot", splitHex);
}

void TestWireAndFrames() {
    std::printf("[wire]\n");
    sx::wire::Writer w;
    w.VarintField(1, 300);
    w.StringField(2, "sx");
    w.BoolField(3, true);
    auto bytes = w.Take();

    sx::wire::Reader r(bytes);
    sx::wire::Field f;
    bool ok = r.Next(f) && f.number == 1 && f.type == sx::wire::Varint && f.varint == 300;
    ok = ok && r.Next(f) && f.number == 2 && std::string(f.bytes.begin(), f.bytes.end()) == "sx";
    ok = ok && r.Next(f) && f.number == 3 && f.varint == 1;
    ok = ok && !r.Next(f) && !r.failed();
    Check(ok, "varint/string/bool roundtrip");

    sx::wire::Writer big;
    big.VarintField(1, 0xFFFFFFFFFFFFFFFFull);
    sx::wire::Reader br(big.buffer());
    sx::wire::Field bf;
    Check(br.Next(bf) && bf.varint == 0xFFFFFFFFFFFFFFFFull, "64-bit varint");

    std::span<const uint8_t> shortSpan(bytes.data(), bytes.size() - 1);
    sx::wire::Reader tr(shortSpan);
    while (tr.Next(f)) {
    }
    Check(tr.failed(), "truncation detected");

    std::printf("[frames]\n");
    sx::msg::Probe probe;
    probe.kind = sx::msg::ProbeKind::Auth;
    probe.level = sx::msg::ProbeLevel::Denied;
    probe.source = "EasyAntiCheat_EOS.exe";
    probe.symbol = "EOS_Auth_Login";
    probe.detail = "user=0x0 \xC3\xA9";
    probe.returned = "EOS_Success";
    probe.ok = true;
    probe.monotonicUs = 123456789;

    const auto frame = sx::msg::Make(sx::msg::FrameType::Probe, 42, probe, 41);
    auto encoded = sx::msg::EncodeFrame(frame);
    Check(encoded.ok(), "frame encodes", encoded.status().message);
    if (!encoded.ok()) return;
    auto decoded = sx::msg::DecodeFrame(std::span<const uint8_t>(encoded.value()));
    Check(decoded.ok(), "frame decodes");
    if (!decoded.ok()) return;
    sx::msg::Probe back;
    const bool parsed = sx::msg::Decode(decoded.value().payload, back);
    Check(parsed && back.symbol == probe.symbol && back.detail == probe.detail &&
              back.kind == probe.kind && back.level == probe.level &&
              back.monotonicUs == probe.monotonicUs,
          "probe payload survives");
    Check(decoded.value().seq == 42 && decoded.value().replyTo == 41, "seq/replyTo survive");

    const std::vector<uint8_t> junk{0x0A, 0x7F};
    Check(!sx::msg::DecodeFrame(std::span<const uint8_t>(junk)).ok(), "truncated frame rejected");
    const std::vector<uint8_t> empty;
    Check(!sx::msg::DecodeFrame(std::span<const uint8_t>(empty)).ok(), "empty frame rejected");
}

void TestPipe() {
    std::printf("[pipe]\n");
    sx::PipeServer server;
    const std::string sandbox = "test-" + sx::Uuid4().substr(0, 8);
    auto started = server.Start({sandbox, 4, {}},
                                [&](const sx::msg::Frame& request, sx::msg::Frame& reply) {
        if (request.type == sx::msg::FrameType::Ping) {
            sx::msg::Ping ping;
            sx::msg::Decode(request.payload, ping);
            reply = sx::msg::Make(sx::msg::FrameType::Pong, 0, sx::msg::Pong{ping.nonce});
            return sx::Status{};
        }
        if (request.type == sx::msg::FrameType::Hello) {
            sx::msg::HelloAck ack;
            ack.sessionId = server.sessionId();
            reply = sx::msg::Make(sx::msg::FrameType::HelloAck, 0, ack);
            return sx::Status{};
        }
        return sx::Fail(sx::Code::NotSupported, "nope");
    });
    Check(started.ok(), "server start", started.message);
    if (!started.ok()) return;

    sx::PipeClient client;
    auto connected = client.Connect(server.name(), 2000);
    Check(connected.ok(), "client connect", connected.message);
    if (connected.ok()) {
        auto hello = client.Hello("sx-cli", "0.1.0");
        Check(hello.ok() && client.sessionId() == server.sessionId(), "hello handshake");
        auto pong = client.Call(
            sx::msg::Make(sx::msg::FrameType::Ping, client.NextSeq(), sx::msg::Ping{0xDEADBEEF}), 2000);
        bool matched = false;
        if (pong.ok()) {
            sx::msg::Pong body;
            matched = sx::msg::Decode(pong.value().payload, body) && body.nonce == 0xDEADBEEF;
        }
        Check(matched, "ping/pong correlates");

        auto unsupported = client.Call(
            sx::msg::Make(sx::msg::FrameType::LaunchRequest, client.NextSeq(), sx::msg::LaunchRequest{}),
            2000);
        Check(unsupported.ok() && unsupported.value().errorCode ==
                                      static_cast<uint32_t>(sx::Code::NotSupported),
              "error reply carries the code");
        client.Close();
    }

    server.Stop();
    Check(!server.running(), "server stops");
    sx::PipeClient late;
    Check(!late.Connect(server.name(), 300).ok(), "late connect refused");
}

void TestJournal() {
    std::printf("[journal]\n");
    const std::wstring dir = TempDir();
    auto journal = sx::Journal::Open(dir + L"\\state.journal");
    Check(journal.ok(), "journal opens", journal.status().message);
    if (!journal.ok()) return;

    auto first = journal.value().Append(sx::JournalOp::FileCreate, "C:\\a.txt", "", "", "aa", "shim");
    auto second = journal.value().Append(sx::JournalOp::RegistryValue,
                                         "HKCU\\Software\\EasyAntiCheat\\x", "", "bb", "cc", "reg");
    Check(first.ok() && second.ok() && second.value() > first.value(), "append returns sequence");

    Check(journal.value().Complete(first.value(), true).ok(), "complete marks done");
    auto undone = journal.value().LoadReverse(true);
    // The seq-0 session header is never completed, so undone = header + second.
    Check(undone.ok() && undone.value().size() == 2, "undone excludes completed");
    if (undone.ok() && !undone.value().empty()) {
        Check(undone.value().front().seq == second.value(), "undone is newest first");
        Check(undone.value().front().target == "HKCU\\Software\\EasyAntiCheat\\x", "target survives");
    }
    auto all = journal.value().LoadAll();
    Check(all.ok() && all.value().size() == 3, "all entries load");
    Check(journal.value().MarkRestored(second.value()).ok(), "mark restored");
    Check(journal.value().Compact().ok(), "compact runs");
    auto after = journal.value().LoadAll();
    Check(after.ok() && after.value().size() == 2, "compact keeps unfinished work");

    auto reopened = sx::Journal::Open(dir + L"\\state.journal");
    Check(reopened.ok() && reopened.value().nextSeq() == 2, "sequence survives reopen");
}

std::wstring BuildFixture() {
    const std::wstring root = TempDir();
    const std::wstring apps = root + L"\\steamapps";
    const std::wstring game = apps + L"\\common\\RobRun";
    const std::wstring win64 = game + L"\\Binaries\\Win64";
    const std::wstring eac = win64 + L"\\EasyAntiCheat";
    for (const auto& dir : {apps, apps + L"\\common", game, game + L"\\Binaries", win64, eac}) {
        ::CreateDirectoryW(dir.c_str(), nullptr);
    }
    WriteFileBytes(apps + L"\\appmanifest_4262460.acf",
                   "\"AppState\"\r\n{\r\n\t\"appid\"\t\t\"4262460\"\r\n\t\"installdir\"\t\t\"RobRun\"\r\n}\r\n");
    WriteFileBytes(win64 + L"\\RobRun-Win64-Shipping.exe", FakePeImage());
    WriteFileBytes(win64 + L"\\EOSSDK-Win64-Shipping.dll", "MZ fake sdk");
    WriteFileBytes(eac + L"\\EasyAntiCheat_EOS_Setup.exe", "fake setup");
    WriteFileBytes(eac + L"\\EasyAntiCheat_EOS.exe", "fake stub");
    WriteFileBytes(eac + L"\\EasyAntiCheat_EOS.sys", "fake driver");
    WriteFileBytes(eac + L"\\EasyAntiCheat_EOS.service", "fake service");
    return root;
}

void TestDiscovery() {
    std::printf("[discovery]\n");
    const std::wstring root = BuildFixture();
    const std::string rootUtf8 = sx::ToUtf8(root);

    auto acf = sx::ParseVdfValue("\t\"installdir\"\t\t\"RobRun\"\r\n", "installdir");
    Check(acf.ok() && acf.value() == "RobRun", "vdf parse");
    Check(!sx::ParseVdfValue("\"a\" \"b\"", "zzz").ok(), "vdf missing key");

    auto layout = sx::DiscoverLayout(sx::kRobRunAppId, rootUtf8, "");
    Check(layout.ok(), "fixture resolves", layout.status().message + " " + layout.status().detail);
    if (layout.ok()) {
        Check(sx::ToUtf8(layout.value().shippingExe).ends_with("-Win64-Shipping.exe"),
              "shipping exe found");
        Check(sx::ToUtf8(layout.value().eacDir).ends_with("\\EasyAntiCheat"), "eac dir found");
        Check(layout.value().fingerprint.machine == 0x8664, "fingerprint is x64");
        Check(sx::IsPackKey(layout.value().fingerprint.packKey()), "pack key shape");
        auto again = sx::FingerprintBuild(layout.value().shippingExe);
        Check(again.ok() && again.value().headerHash == layout.value().fingerprint.headerHash,
              "fingerprint is stable");
    }

    const std::wstring win64 = root + L"\\steamapps\\common\\RobRun\\Binaries\\Win64";
    WriteFileBytes(win64 + L"\\Other-Win64-Shipping.exe", FakePeImage());
    auto ambiguous = sx::DiscoverLayout(sx::kRobRunAppId, rootUtf8, "");
    Check(!ambiguous.ok() && ambiguous.status().code == sx::Code::ShapeChanged, "ambiguity detected");
    Check(ambiguous.status().detail.find("candidate") != std::string::npos,
          "ambiguity names candidates");
    ::DeleteFileW((win64 + L"\\Other-Win64-Shipping.exe").c_str());

    ::MoveFileW((win64 + L"\\EasyAntiCheat").c_str(),
                (root + L"\\steamapps\\common\\RobRun\\Binaries\\EasyAntiCheat").c_str());
    auto missing = sx::DiscoverLayout(sx::kRobRunAppId, rootUtf8, "");
    const std::string missingText = missing.status().message + missing.status().detail;
    Check(!missing.ok() && missing.status().code == sx::Code::ShapeChanged &&
              missingText.find("EasyAntiCheat") != std::string::npos,
          "missing eac dir detected", missingText);
}

void TestUnityProfile() {
    std::printf("[unity profile]\n");
    const std::wstring root = TempDir();
    const std::wstring apps = root + L"\\steamapps";
    const std::wstring game = apps + L"\\common\\RobRun";
    const std::wstring data = game + L"\\ROB RUN_Data";
    const std::wstring plugins = data + L"\\Plugins\\x86_64";
    const std::wstring eac = game + L"\\EasyAntiCheat";
    const std::wstring certs = eac + L"\\Certificates";
    for (const auto& dir : {apps, apps + L"\\common", game, data, data + L"\\Plugins", plugins, eac, certs}) {
        ::CreateDirectoryW(dir.c_str(), nullptr);
    }
    WriteFileBytes(apps + L"\\appmanifest_4262460.acf",
                   "\"AppState\"\r\n{\r\n\t\"installdir\"\t\t\"RobRun\"\r\n}\r\n");
    WriteFileBytes(game + L"\\ROB RUN.exe", FakePeImage());
    WriteFileBytes(game + L"\\start_protected_game.exe", FakePeImage());
    WriteFileBytes(plugins + L"\\EOSSDK-Win64-Shipping.dll", "MZ fake sdk");
    WriteFileBytes(eac + L"\\EasyAntiCheat_EOS_Setup.exe", "fake setup");
    WriteFileBytes(certs + L"\\base.bin", "fake cert");
    const std::wstring settings = eac + L"\\Settings.json";
    const std::string good =
        "{\r\n  \"title\": \"ROB RUN\",\r\n  \"executable\": \"ROB RUN.exe\",\r\n"
        "  \"productid\": \"7bac88ee604f45689f68596156b03a67\"\r\n}\r\n";
    WriteFileBytes(settings, good);

    const std::string rootUtf8 = sx::ToUtf8(root);
    auto layout = sx::DiscoverLayout(sx::kRobRunAppId, rootUtf8, "");
    Check(layout.ok(), "unity fixture resolves", layout.status().message + " " + layout.status().detail);
    if (layout.ok()) {
        Check(layout.value().profile == sx::GameProfile::Unity, "profile detected as unity");
        Check(sx::ToUtf8(layout.value().shippingExe).ends_with("ROB RUN.exe"), "player exe from settings");
        Check(layout.value().eacProductId == "7bac88ee604f45689f68596156b03a67", "product id captured");
        Check(sx::ToUtf8(layout.value().eosSdkPath).ends_with("EOSSDK-Win64-Shipping.dll"),
              "eos sdk located under Plugins");
    }

    // settings without "executable"
    WriteFileBytes(settings, "{\r\n  \"title\": \"ROB RUN\"\r\n}\r\n");
    auto noExe = sx::DiscoverLayout(sx::kRobRunAppId, rootUtf8, "");
    Check(!noExe.ok() && noExe.status().code == sx::Code::ShapeChanged, "settings without exe rejected");

    // settings pointing at the bootstrap
    WriteFileBytes(settings, "{\r\n  \"executable\": \"start_protected_game.exe\"\r\n}\r\n");
    auto bootstrap = sx::DiscoverLayout(sx::kRobRunAppId, rootUtf8, "");
    Check(!bootstrap.ok(), "bootstrap as executable rejected");

    WriteFileBytes(settings, good);
    ::MoveFileW(certs.c_str(), (game + L"\\certs_gone").c_str());
    auto noCerts = sx::DiscoverLayout(sx::kRobRunAppId, rootUtf8, "");
    const std::string certText = noCerts.status().message + noCerts.status().detail;
    Check(!noCerts.ok() && certText.find("ertificate") != std::string::npos,
          "missing certificate store rejected", certText);
    ::MoveFileW((game + L"\\certs_gone").c_str(), certs.c_str());

    Check(sx::ParseJsonString(good, "productid").ok(), "json string parser");
    Check(!sx::ParseJsonString(good, "nope").ok(), "json parser reports missing keys");
}

int ArmCommand() {
    auto layout = sx::DiscoverLayout(sx::kRobRunAppId, "", "");
    if (!layout.ok()) {
        std::fprintf(stderr, "resolve failed (%s): %s\n%s\n", sx::CodeName(layout.status().code),
                     layout.status().message.c_str(), layout.status().detail.c_str());
        return 4;
    }
    auto journal = sx::Journal::Open(sx::DefaultJournalPath());
    if (!journal.ok()) {
        std::fprintf(stderr, "journal: %s\n", journal.status().message.c_str());
        return 5;
    }
    auto armed = sx::ArmInstall(layout.value(), sx::ProxySourcePath(), journal.value());
    if (!armed.ok()) {
        std::fprintf(stderr, "arm failed (%s): %s\n%s\n", sx::CodeName(armed.status().code),
                     armed.status().message.c_str(), armed.status().detail.c_str());
        return 4;
    }
    std::printf("armed %s\nbuild %s\nbackup %s\n", sx::ToUtf8(layout.value().eosSdkPath).c_str(),
                armed.value().buildKey.c_str(), armed.value().backupDir.c_str());
    return 0;
}

int RestoreCommand() {
    auto journal = sx::Journal::Open(sx::DefaultJournalPath());
    if (!journal.ok()) {
        std::fprintf(stderr, "journal: %s\n", journal.status().message.c_str());
        return 5;
    }
    auto restored = sx::RestoreInstall(journal.value());
    if (!restored.ok()) {
        std::fprintf(stderr, "restore failed: %s\n", restored.status().message.c_str());
        return 4;
    }
    std::printf("restored %zu, skipped %zu, conflicts %zu\n", restored.value().restored,
                restored.value().skipped, restored.value().conflicts);
    return restored.value().conflicts == 0 ? 0 : 7;
}

void TestArmRestore() {
    std::printf("[arm/restore]\n");
    // fixture: Unity layout with a fake (large enough) SDK dll
    const std::wstring root = BuildFixture();
    const std::wstring game = root + L"\\steamapps\\common\\RobRun";
    // BuildFixture is Unreal-shaped; add the Unity pieces so either profile works
    const std::wstring eac = game + L"\\Binaries\\Win64\\EasyAntiCheat";
    WriteFileBytes(eac + L"\\Settings.json", "{\"executable\": \"RobRun-Win64-Shipping.exe\"}\r\n");
    ::CreateDirectoryW((eac + L"\\Certificates").c_str(), nullptr);

    auto layout = sx::DiscoverLayout(sx::kRobRunAppId, sx::ToUtf8(root), "");
    Check(layout.ok(), "fixture resolves for arm", layout.status().message);
    if (!layout.ok()) return;

    const std::wstring sdk = layout.value().eosSdkPath;
    const std::wstring proxySrc = root + L"\\proxy.dll";
    WriteFileBytes(proxySrc, "MZ proxy singularityx+eac-emulation");
    const auto before = sx::HashFile(sdk);

    auto journal = sx::Journal::Open(root + L"\\state.journal");
    Check(journal.ok(), "journal opens");
    if (!journal.ok()) return;

    auto armed = sx::ArmInstall(layout.value(), proxySrc, journal.value());
    Check(armed.ok(), "arm succeeds", armed.status().message);
    if (armed.ok()) {
        Check(sx::ProxyInstalled(layout.value()), "proxy detected as installed");
        const auto now = sx::HashFile(sdk);
        Check(now.ok() && !(now.value() == before.value()), "dll bytes replaced");
        auto again = sx::ArmInstall(layout.value(), proxySrc, journal.value());
        Check(!again.ok() && again.status().code == sx::Code::AlreadyExists, "double arm refused");
    }

    auto restored = sx::RestoreInstall(journal.value());
    Check(restored.ok() && restored.value().restored == 1 && restored.value().conflicts == 0,
          "restore reverts the dll", restored.ok() ? "" : restored.status().message);
    const auto after = sx::HashFile(sdk);
    Check(after.ok() && after.value() == before.value(), "original bytes back");
    Check(!sx::ProxyInstalled(layout.value()), "proxy no longer installed");
}

void TestHandleDiscipline() {
    std::printf("[handle]\n");
    DWORD before = 0;
    ::GetProcessHandleCount(::GetCurrentProcess(), &before);

    sx::mem::GameProcess process;
    auto opened = process.Open(::GetCurrentProcessId());
    Check(opened.ok(), "open self", opened.message);
    if (!opened.ok()) return;

    DWORD after = 0;
    ::GetProcessHandleCount(::GetCurrentProcess(), &after);
    Check(after == before + 1, "exactly one handle added",
          std::to_string(before) + " -> " + std::to_string(after));

    auto module = sx::mem::MainModule(process.pid(), process.handle());
    Check(module.ok(), "main module via snapshot");
    if (module.ok()) {
        Check(!module.value().name.empty(), "module has name");
        auto region = process.QueryRegion(module.value().base);
        Check(region.ok() && region.value().size > 0, "region query");
        auto read = process.ReadBatch({{module.value().base, 2}, {module.value().base, 0}, {0x10, 4}});
        Check(read.ok() && read.value()[0].ok && read.value()[1].ok && !read.value()[2].ok,
              "batch read flags per item");
    }

    process.Close();
    DWORD closed = 0;
    ::GetProcessHandleCount(::GetCurrentProcess(), &closed);
    Check(closed == before, "close releases the handle");
}

void TestSettings() {
    std::printf("[settings]\n");
    const std::wstring dir = TempDir();
    const std::wstring path = dir + L"\\settings.ini";
    auto loaded = sx::IniStore::Load(path);
    Check(loaded.ok(), "fresh store loads");
    if (!loaded.ok()) return;
    loaded.value().Set("settings", "overlay_fps", "144");
    loaded.value().Set("settings", "armed", "1");
    Check(loaded.value().Save().ok(), "store saves");

    auto again = sx::IniStore::Load(path);
    Check(again.ok(), "store reloads");
    if (!again.ok()) return;
    auto fps = again.value().Get("settings", "overlay_fps");
    Check(fps.ok() && fps.value() == "144", "value persists");
    Check(!again.value().Get("settings", "nope").ok(), "missing key reports");
    again.value().Remove("settings", "armed");
    Check(!again.value().Has("settings", "armed"), "remove works");
    Check(!again.value().Has("settings", "[settings]"), "section header is not a key");
}

void TestBuildHash() {
    std::printf("[buildhash]\n");
    const std::wstring dir = TempDir();
    const std::wstring exe = dir + L"\\fake-Win64-Shipping.exe";
    WriteFileBytes(exe, FakePeImage());
    auto fingerprint = sx::FingerprintBuild(exe);
    Check(fingerprint.ok(), "fingerprint reads header", fingerprint.status().message);
    if (fingerprint.ok()) {
        Check(fingerprint.value().headerHash.size() == 16, "header hash is 16 hex");
        Check(fingerprint.value().timestamp == 0x5F5E1000, "timestamp captured");
        Check(fingerprint.value().fileSize == sx::kHeaderWindow, "size captured");
        Check(sx::IsPackKey(fingerprint.value().packKey()), "pack key valid");
    }
    Check(!sx::IsPackKey("zzz") && !sx::IsPackKey("0123456789abcdef-x-1"), "pack key rejects junk");
    WriteFileBytes(dir + L"\\notpe.exe", "hello");
    Check(sx::FingerprintBuild(dir + L"\\notpe.exe").status().code == sx::Code::ShapeChanged,
          "non-PE rejected");
    Check(!sx::FingerprintBuild(dir + L"\\nope.exe").ok(), "missing file rejected");
}

void TestProbeBus() {
    std::printf("[probe bus]\n");
    sx::ProbeBus& bus = sx::GlobalProbes();
    bus.Clear();
    size_t seen = 0;
    const size_t id = bus.Subscribe([&](const sx::msg::Probe&) { ++seen; });
    {
        sx::ProbeScope scope(sx::msg::ProbeKind::Handshake, "test", "EOS_Auth_Login", "user=0");
        scope.SetReturned("EOS_Success", true);
    }
    Check(seen == 1 && bus.Count() == 1, "scope publishes");
    bus.Unsubscribe(id);
    {
        sx::ProbeScope second(sx::msg::ProbeKind::Service, "test", "probe", "");
        second.SetReturned("ok", true);
    }
    Check(seen == 1 && bus.Count() == 2, "unsubscribe stops delivery");
    Check(bus.Backlog(1).size() == 1, "backlog is bounded");
    Check(bus.Backlog(1).front().source == "test", "scope carries source");
    Check(bus.Backlog(1).front().symbol == "probe", "ring keeps newest");
}

int RunSelfTest() {
    std::setvbuf(stdout, nullptr, _IONBF, 0);
    std::printf("sx-cli selftest - protocol/control spine\n");
    TestSha256();
    TestWireAndFrames();
    TestPipe();
    TestJournal();
    TestDiscovery();
    TestUnityProfile();
    TestArmRestore();
    TestHandleDiscipline();
    TestSettings();
    TestBuildHash();
    TestProbeBus();
    std::printf("\n%d checks, %d failed\n", g_checks, g_failures);
    return g_failures == 0 ? 0 : 1;
}

int StatusCommand(const std::string& sandbox) {
    sx::PipeClient client;
    if (auto connected = client.Connect(sx::PipeName(sandbox), 3000); !connected.ok()) {
        std::fprintf(stderr, "no sx-core: %s\n", connected.message.c_str());
        return 5;
    }
    if (auto hello = client.Hello("sx-cli", "0.1.0"); !hello.ok()) return 5;
    auto reply = client.Call(
        sx::msg::Make(sx::msg::FrameType::StatusRequest, client.NextSeq(), sx::msg::StatusRequest{}),
        3000);
    if (!reply.ok()) return 6;
    sx::msg::StatusSnapshot snapshot;
    if (!sx::msg::Decode(reply.value().payload, snapshot)) return 6;
    std::printf("state   : %s\n", snapshot.emulationState.c_str());
    std::printf("armed   : %s\n", snapshot.armed ? "yes" : "no");
    std::printf("probes  : %llu\n", static_cast<unsigned long long>(snapshot.probeCount));
    std::printf("game pid: %u\n", snapshot.gamePid);
    std::printf("build   : %s\n", snapshot.buildHash.c_str());
    std::printf("handles : %u\n", snapshot.handleCount);
    client.Close();
    return 0;
}

// Loads the build pack, runs one scan tick against the live game and prints the
// result. Run from the repo root so data\offsets.json resolves.
std::vector<uint32_t> ParseOffsets(const std::string& spec) {
    std::vector<uint32_t> out;
    size_t i = 0;
    while (i < spec.size()) {
        while (i < spec.size() && !std::isxdigit(static_cast<unsigned char>(spec[i]))) ++i;
        if (i >= spec.size()) break;
        char* end = nullptr;
        const unsigned long value = std::strtoul(spec.c_str() + i, &end, 16);
        out.push_back(static_cast<uint32_t>(value));
        i = static_cast<size_t>(end - spec.c_str());
    }
    return out;
}

int ModulesCommand() {
    sx::mem::GameProcess game;
    if (auto opened = game.OpenByName(L"ROB RUN.exe"); !opened.ok()) {
        std::fprintf(stderr, "no game: %s\n", opened.message.c_str());
        return 5;
    }
    auto modules = sx::mem::SnapshotModules(game.pid(), game.borrow());
    if (!modules.ok()) {
        std::fprintf(stderr, "snapshot failed\n");
        return 6;
    }
    for (const auto& module : modules.value()) {
        std::printf("%016llX  %s\n", static_cast<unsigned long long>(module.base), module.name.c_str());
    }
    return 0;
}

// Walks a hex offset chain from the GameAssembly base, printing every hop so a
// pack can be authored by observation instead of guesswork.
int ChainCommand(const std::string& spec) {
    const auto offsets = ParseOffsets(spec);
    if (offsets.empty()) {
        std::fprintf(stderr, "usage: sx-cli chain off1,off2,...\n");
        return 2;
    }
    sx::mem::GameProcess game;
    if (auto opened = game.OpenByName(L"ROB RUN.exe"); !opened.ok()) {
        std::fprintf(stderr, "no game: %s\n", opened.message.c_str());
        return 5;
    }
    auto modules = sx::mem::SnapshotModules(game.pid(), game.borrow());
    if (!modules.ok()) return 6;
    uintptr_t base = 0;
    for (const auto& module : modules.value()) {
        if (module.name == "GameAssembly.dll") { base = module.base; break; }
    }
    if (base == 0) {
        std::fprintf(stderr, "GameAssembly.dll not loaded\n");
        return 6;
    }
    std::printf("base %016llX\n", static_cast<unsigned long long>(base));
    uintptr_t current = base;
    for (const uint32_t offset : offsets) {
        current += offset;
        auto value = game.ReadObject<uintptr_t>(current);
        if (!value.ok()) {
            std::printf("  +0x%X -> %016llX  READ FAILED\n", offset,
                        static_cast<unsigned long long>(current));
            return 7;
        }
        std::printf("  +0x%X -> %016llX = %016llX\n", offset,
                    static_cast<unsigned long long>(current),
                    static_cast<unsigned long long>(value.value()));
        current = value.value();
        if (current == 0) {
            std::printf("  null\n");
            return 0;
        }
    }
    return 0;
}
// Walks pointer-sized slots across a module range and reports those that resolve
// to readable memory - candidate class statics for chain authoring.
int SweepCommand(const std::string& startSpec, const std::string& lengthSpec) {
    const uint32_t start = static_cast<uint32_t>(std::strtoul(startSpec.c_str(), nullptr, 16));
    const uint32_t length = static_cast<uint32_t>(std::strtoul(lengthSpec.c_str(), nullptr, 16));
    if (length == 0) {
        std::fprintf(stderr, "usage: sx-cli sweep <hexOffset> <hexLength>\n");
        return 2;
    }
    sx::mem::GameProcess game;
    if (auto opened = game.OpenByName(L"ROB RUN.exe"); !opened.ok()) {
        std::fprintf(stderr, "no game: %s\n", opened.message.c_str());
        return 5;
    }
    auto modules = sx::mem::SnapshotModules(game.pid(), game.borrow());
    if (!modules.ok()) return 6;
    uintptr_t base = 0;
    for (const auto& module : modules.value()) {
        if (module.name == "GameAssembly.dll") { base = module.base; break; }
    }
    if (base == 0) { std::fprintf(stderr, "GameAssembly.dll not loaded\n"); return 6; }

    size_t hits = 0;
    for (uint32_t offset = start; offset < start + length; offset += 8) {
        auto slot = game.ReadObject<uintptr_t>(base + offset);
        if (!slot.ok() || slot.value() < 0x10000) continue;
        auto probe = game.Read(slot.value(), 8);
        if (!probe.ok() || probe.value().size() < 8) continue;
        std::printf("%08X  %016llX  ", offset, static_cast<unsigned long long>(slot.value()));
        for (size_t i = 0; i < 8; ++i) std::printf("%02X ", probe.value()[i]);
        std::printf("\n");
        if (++hits >= 300) { std::printf("... truncated\n"); break; }
    }
    std::printf("%zu candidates\n", hits);
    return 0;
}
int ScanCommand() {
    sx::mem::GameProcess game;
    if (auto opened = game.OpenByName(L"ROB RUN.exe"); !opened.ok()) {
        std::fprintf(stderr, "no game: %s\n", opened.message.c_str());
        return 5;
    }

    sx::features::OffsetsPack pack;
    std::string error;
    if (!sx::features::LoadPack(L"data\\offsets.json", "", pack, error)) {
        std::fprintf(stderr, "pack: %s\n", error.c_str());
        return 6;
    }

    sx::features::Scanner scanner;
    scanner.Attach(&game);
    if (!scanner.Start(pack, 50)) {
        std::fprintf(stderr, "scanner did not start\n");
        return 7;
    }
    ::Sleep(400);
    scanner.Stop();

    const auto snapshot = scanner.Latest();
    std::printf("tick %llu resolved=%d entities=%zu\n",
                static_cast<unsigned long long>(snapshot.tick), snapshot.resolved ? 1 : 0,
                snapshot.entities.size());
    for (size_t i = 0; i < snapshot.entities.size() && i < 10; ++i) {
        const auto& entity = snapshot.entities[i];
        std::printf("  %zu  %.1f %.1f %.1f  d=%.1f  kind=%u\n", i, entity.x, entity.y, entity.z,
                    entity.distance, entity.kind);
    }
    return 0;
}
int ShutdownCommand(const std::string& sandbox) {
    sx::PipeClient client;
    if (auto connected = client.Connect(sx::PipeName(sandbox), 3000); !connected.ok()) return 5;
    if (auto hello = client.Hello("sx-cli", "0.1.0"); !hello.ok()) return 5;
    sx::msg::Shutdown shutdown;
    shutdown.reason = "operator";
    auto reply =
        client.Call(sx::msg::Make(sx::msg::FrameType::Shutdown, client.NextSeq(), shutdown), 3000);
    client.Close();
    return reply.ok() ? 0 : 6;
}

}  // namespace

int wmain(int argc, wchar_t** argv) {
    ::SetConsoleOutputCP(CP_UTF8);
    const std::string command = argc > 1 ? sx::ToUtf8(argv[1]) : "selftest";
    std::string sandbox = "live";
    for (int i = 2; i < argc; ++i) {
        if (std::wstring(argv[i]) == L"--sandbox" && i + 1 < argc) sandbox = sx::ToUtf8(argv[++i]);
    }
    if (command == "selftest") return RunSelfTest();
    if (command == "status") return StatusCommand(sandbox);
    if (command == "shutdown") return ShutdownCommand(sandbox);
    if (command == "scan") return ScanCommand();
    if (command == "modules") return ModulesCommand();
    if (command == "chain") return ChainCommand(argc > 2 ? sx::ToUtf8(argv[2]) : std::string{});
    if (command == "sweep") return SweepCommand(argc > 2 ? sx::ToUtf8(argv[2]) : std::string{}, argc > 3 ? sx::ToUtf8(argv[3]) : std::string{});
    if (command == "arm") return ArmCommand();
    if (command == "restore") return RestoreCommand();
    std::printf("usage: sx-cli [selftest|status|shutdown|arm|restore|scan|modules|chain|sweep] [--sandbox NAME]\n");
    return 2;
}


