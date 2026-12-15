// sx-find - auxiliary memory forensics for Singularity-X phase 4
// Standalone: no sx-core linkage, own process handle and region walk.
#define _CRT_SECURE_NO_WARNINGS
#include <windows.h>
#include <tlhelp32.h>
#include <cstdio>
#include <cstdint>
#include <cstring>
#include <cstdlib>
#include <cctype>
#include <string>
#include <vector>
#include <algorithm>

namespace {

const wchar_t* kProcessName = L"ROB RUN.exe";
const wchar_t* kModuleName  = L"GameAssembly.dll";
const char*    kCacheFile   = "sx-table.txt";

struct Region { uint64_t base; uint64_t size; DWORD prot; };

HANDLE   g_proc    = nullptr;
uint64_t g_base    = 0;
uint64_t g_modSize = 0;
uint64_t g_imgEnd  = 0;

bool ModuleInfo(DWORD pid, const wchar_t* name, uint64_t* base, uint64_t* size) {
    HANDLE snap = CreateToolhelp32Snapshot(TH32CS_SNAPMODULE | TH32CS_SNAPMODULE32, pid);
    if (snap == INVALID_HANDLE_VALUE) return false;
    MODULEENTRY32W me{}; me.dwSize = sizeof(me);
    bool ok = false;
    if (Module32FirstW(snap, &me)) do {
        if (_wcsicmp(me.szModule, name) == 0) {
            if (base) *base = (uint64_t)me.modBaseAddr;
            if (size) *size = (uint64_t)me.modBaseSize;
            ok = true; break;
        }
    } while (Module32NextW(snap, &me));
    CloseHandle(snap);
    return ok;
}

std::vector<DWORD> PidsByName(const wchar_t* name) {
    std::vector<DWORD> out;
    HANDLE snap = CreateToolhelp32Snapshot(TH32CS_SNAPPROCESS, 0);
    if (snap == INVALID_HANDLE_VALUE) return out;
    PROCESSENTRY32W pe{}; pe.dwSize = sizeof(pe);
    if (Process32FirstW(snap, &pe)) do {
        if (_wcsicmp(pe.szExeFile, name) == 0) out.push_back(pe.th32ProcessID);
    } while (Process32NextW(snap, &pe));
    CloseHandle(snap);
    return out;
}

DWORD PickPid(size_t* candidateCount) {
    std::vector<DWORD> pids = PidsByName(kProcessName);
    if (candidateCount) *candidateCount = pids.size();
    for (DWORD p : pids) if (ModuleInfo(p, kModuleName, nullptr, nullptr)) return p;
    return pids.empty() ? 0 : pids[0];
}

bool Readable(DWORD prot) {
    if (prot & PAGE_GUARD) return false;
    switch (prot & 0xFF) {
    case PAGE_READONLY:
    case PAGE_READWRITE:
    case PAGE_WRITECOPY:
    case PAGE_EXECUTE_READ:
    case PAGE_EXECUTE_WRITECOPY:
    case PAGE_EXECUTE_READWRITE:
        return true;
    default:
        return false;
    }
}

bool CollectRegions(std::vector<Region>& out) {
    uint64_t va = 0x10000;
    const uint64_t kTop = 0x7FFFFFFEFFFFULL;
    MEMORY_BASIC_INFORMATION mbi{};
    while (va < kTop) {
        if (!VirtualQueryEx(g_proc, (LPCVOID)va, &mbi, sizeof(mbi))) break;
        uint64_t base = (uint64_t)mbi.BaseAddress;
        uint64_t size = (uint64_t)mbi.RegionSize;
        if (mbi.State == MEM_COMMIT && mbi.Type == MEM_PRIVATE && Readable(mbi.Protect)) {
            uint64_t end = base + size;
            bool overlapsImage = (base < g_imgEnd) && (end > g_base);
            if (!overlapsImage && size >= 0x1000) out.push_back({ base, size, mbi.Protect });
        }
        if (size == 0) break;
        va = base + size;
    }
    std::sort(out.begin(), out.end(),
              [](const Region& a, const Region& b) { return a.base < b.base; });
    return !out.empty();
}

const Region* FindRegion(const std::vector<Region>& regs, uint64_t v) {
    size_t lo = 0, hi = regs.size();
    while (lo < hi) {
        size_t mid = (lo + hi) / 2;
        if (v < regs[mid].base) hi = mid;
        else if (v >= regs[mid].base + regs[mid].size) lo = mid + 1;
        else return &regs[mid];
    }
    return nullptr;
}

uint64_t ParseHex(const char* s) { return (uint64_t)_strtoui64(s, nullptr, 16); }

// Accepts a module RVA or a full VA. Anything below the module size is an RVA;
// anything at or above is already a VA (module or heap).
uint64_t ResolveAddr(uint64_t arg) {
    return (arg < g_modSize) ? (g_base + arg) : arg;
}

bool ReadStr(uint64_t ptr, char* out, size_t cap) {
    out[0] = 0;
    if (!ptr || ptr < 0x10000) return false;
    SIZE_T got = 0;
    if (!ReadProcessMemory(g_proc, (LPCVOID)ptr, out, cap - 1, &got) || got == 0) return false;
    out[cap - 1] = 0;
    for (size_t i = 0; i < got; i++) {
        uint8_t c = (uint8_t)out[i];
        if (c == 0) { out[i] = 0; return i > 0; }
        if (c < 0x20 || c > 0x7E) { out[i] = 0; return i > 0; }
    }
    return true;
}

bool ContainsI(const char* hay, const char* needle) {
    size_t hl = strlen(hay), nl = strlen(needle);
    if (nl == 0 || nl > hl) return false;
    for (size_t i = 0; i + nl <= hl; i++) {
        size_t j = 0;
        while (j < nl && tolower((unsigned char)hay[i + j]) == tolower((unsigned char)needle[j])) j++;
        if (j == nl) return true;
    }
    return false;
}

bool IsKlassFor(uint64_t slot, uint64_t v) {
    if (slot < 0x20) return false;
    uint64_t klass = slot - 0x10;
    uint64_t namePtr = 0;
    if (!ReadProcessMemory(g_proc, (LPCVOID)(klass + 0x10), &namePtr, 8, nullptr)) return false;
    return namePtr == v;
}

void PrintKlass(uint64_t slot, uint64_t v) {
    uint64_t klass = slot - 0x10, nsPtr = 0;
    char ns[96];
    ReadProcessMemory(g_proc, (LPCVOID)(klass + 0x18), &nsPtr, 8, nullptr);
    bool hasNs = ReadStr(nsPtr, ns, sizeof(ns));
    printf("klass=%016llX  name=\"%s\"  ns=\"%s\"\n", klass, (const char*)nullptr, hasNs ? ns : "");
}

bool ScanAnchorRange(uint64_t from, uint64_t to, uint64_t* outKlass) {
    const size_t kChunk = 0x10000;
    std::vector<uint8_t> buf(kChunk);
    for (uint64_t va = from; va < to; va += kChunk) {
        size_t want = (size_t)std::min<uint64_t>(kChunk, to - va);
        SIZE_T got = 0;
        if (!ReadProcessMemory(g_proc, (LPCVOID)va, buf.data(), want, &got) || got == 0) continue;
        for (size_t i = 0; i + 8 <= got; i += 8) {
            uint64_t v;
            memcpy(&v, buf.data() + i, 8);
            if (v < 0x10000) continue;
            char s[48];
            if (!ReadStr(v, s, sizeof(s))) continue;
            if (strcmp(s, "String") != 0) continue;
            if (!IsKlassFor(va + i, v)) continue;
            if (outKlass) *outKlass = va + i - 0x10;
            return true;
        }
    }
    return false;
}

bool ValidBand(uint64_t lo, uint64_t hi) {
    uint64_t probeEnd = lo + 0x80000ULL;
    if (hi < probeEnd) probeEnd = hi;
    return ScanAnchorRange(lo, probeEnd, nullptr);
}

bool LoadBand(uint64_t& lo, uint64_t& hi) {
    FILE* f = fopen(kCacheFile, "r");
    if (f) {
        unsigned long long a = 0, b = 0;
        if (fscanf(f, "%llx %llx", &a, &b) == 2 && b > a) { lo = a; hi = b; }
        fclose(f);
        if (lo && hi && ValidBand(lo, hi)) return true;
    }
    std::vector<Region> regs;
    if (!CollectRegions(regs)) return false;
    for (const auto& r : regs) {
        if (!ScanAnchorRange(r.base, r.base + r.size, nullptr)) continue;
        lo = r.base; hi = r.base + r.size;
        FILE* o = fopen(kCacheFile, "w");
        if (o) { fprintf(o, "%llX %llX\n", lo, hi); fclose(o); }
        return true;
    }
    return false;
}

size_t CountInstances(uint64_t klass, size_t maxOut) {
    std::vector<Region> regs;
    if (!CollectRegions(regs)) return 0;
    const size_t kChunk = 0x10000;
    std::vector<uint8_t> buf(kChunk);
    size_t printed = 0, hits = 0;
    for (const auto& r : regs) {
        for (uint64_t va = r.base; va < r.base + r.size; va += kChunk) {
            size_t want = (size_t)std::min<uint64_t>(kChunk, r.base + r.size - va);
            SIZE_T got = 0;
            if (!ReadProcessMemory(g_proc, (LPCVOID)va, buf.data(), want, &got) || got == 0) continue;
            for (size_t i = 0; i + 8 <= got; i += 8) {
                uint64_t v;
                memcpy(&v, buf.data() + i, 8);
                if (v != klass) continue;
                hits++;
                if (printed < maxOut) { printf("    %016llX\n", va + i); printed++; }
            }
        }
    }
    return hits;
}

int CmdRegions() {
    std::vector<Region> regs;
    if (!CollectRegions(regs)) { fprintf(stderr, "region walk failed\n"); return 1; }
    uint64_t total = 0;
    for (const auto& r : regs) total += r.size;
    printf("module base=%016llX size=%08llX end=%016llX\n", g_base, g_modSize, g_imgEnd);
    printf("private RW regions: %zu  total=%llu MB\n", regs.size(), total / (1024 * 1024));
    for (const auto& r : regs)
        printf("  %016llX  size=%08llX  prot=%03lX\n", r.base, r.size, r.prot);
    return 0;
}

int CmdHeapScan(uint64_t arg, uint64_t len, size_t maxOut) {
    std::vector<Region> regs;
    if (!CollectRegions(regs)) { fprintf(stderr, "region walk failed\n"); return 1; }
    uint64_t start = ResolveAddr(arg);
    uint64_t end   = start + len;
    const size_t kChunk = 0x10000;
    std::vector<uint8_t> buf(kChunk);
    size_t printed = 0, hits = 0;
    uint64_t qwords = 0;
    printf("start=%016llX end=%016llX\n", start, end);
    for (uint64_t va = start; va < end; va += kChunk) {
        size_t want = (size_t)std::min<uint64_t>(kChunk, end - va);
        SIZE_T got = 0;
        if (!ReadProcessMemory(g_proc, (LPCVOID)va, buf.data(), want, &got) || got == 0) continue;
        for (size_t i = 0; i + 8 <= got; i += 8) {
            uint64_t v;
            memcpy(&v, buf.data() + i, 8);
            qwords++;
            if (v < 0x10000) continue;
            const Region* r = FindRegion(regs, v);
            if (!r) continue;
            hits++;
            if (printed < maxOut) {
                printf("%016llX  %016llX  -> %016llX size=%08llX prot=%03lX\n",
                       va + i, v, r->base, r->size, r->prot);
                printed++;
            }
        }
    }
    printf("hits=%zu printed=%zu scanned_qwords=%llu\n", hits, printed, qwords);
    return 0;
}

int CmdFindStr(uint64_t arg, uint64_t len, const char* pat) {
    size_t plen = strlen(pat);
    if (plen == 0) { fprintf(stderr, "empty pattern\n"); return 1; }
    uint64_t start = ResolveAddr(arg);
    if (len > 0x40000000ULL) len = 0x40000000ULL;
    uint64_t end = start + len;
    const size_t kChunk = 0x100000;
    std::vector<uint8_t> buf(kChunk + plen);
    size_t hits = 0;
    printf("start=%016llX end=%016llX pat=\"%s\"\n", start, end, pat);
    for (uint64_t va = start; va < end; va += kChunk) {
        size_t want = (size_t)std::min<uint64_t>(kChunk + plen - 1, end - va);
        SIZE_T got = 0;
        if (!ReadProcessMemory(g_proc, (LPCVOID)va, buf.data(), want, &got) || got < plen) continue;
        for (size_t i = 0; i + plen <= got; i++) {
            if (memcmp(buf.data() + i, pat, plen) != 0) continue;
            hits++;
            printf("%016llX  rva=%08llX  \"%s\"\n", va + i, va + i - g_base, pat);
        }
    }
    printf("hits=%zu\n", hits);
    return 0;
}

int CmdPeek(uint64_t va, size_t len) {
    std::vector<uint8_t> buf(len);
    SIZE_T got = 0;
    if (!ReadProcessMemory(g_proc, (LPCVOID)va, buf.data(), len, &got) || got == 0) {
        fprintf(stderr, "unreadable at %016llX\n", va);
        return 1;
    }
    for (size_t i = 0; i < got; i += 16) {
        printf("%016llX  ", va + i);
        for (size_t j = 0; j < 16; j++) {
            if (i + j < got) printf("%02X ", buf[i + j]);
            else             printf("   ");
        }
        printf(" ");
        for (size_t j = 0; j < 16 && i + j < got; j++) {
            uint8_t c = buf[i + j];
            putchar((c >= 0x20 && c < 0x7F) ? c : '.');
        }
        putchar('\n');
    }
    return 0;
}

int CmdQw(uint64_t va, size_t count) {
    std::vector<uint64_t> buf(count);
    SIZE_T got = 0;
    if (!ReadProcessMemory(g_proc, (LPCVOID)va, buf.data(), count * 8, &got) || got == 0) {
        fprintf(stderr, "unreadable at %016llX\n", va);
        return 1;
    }
    for (size_t i = 0; i < got / 8; i++)
        printf("%016llX  %016llX\n", va + i * 8, buf[i]);
    return 0;
}

int CmdRva(uint64_t rva, size_t len) { return CmdPeek(g_base + rva, len); }
int CmdRvaQw(uint64_t rva, size_t count) { return CmdQw(g_base + rva, count); }

int CmdWalk(uint64_t rva, const char* const* offs, size_t n) {
    uint64_t va = g_base + rva;
    uint64_t v = 0;
    for (size_t i = 0; i <= n; i++) {
        if (!ReadProcessMemory(g_proc, (LPCVOID)va, &v, 8, nullptr)) {
            printf("%016llX  <unreadable>\n", va);
            return 1;
        }
        printf("%016llX  %016llX\n", va, v);
        if (i == n) break;
        if (v < 0x10000) { printf("  chain broken (null)\n"); return 1; }
        va = v + ParseHex(offs[i]);
    }
    return 0;
}

int CmdName(uint64_t obj) {
    uint64_t klass = 0;
    if (!ReadProcessMemory(g_proc, (LPCVOID)obj, &klass, 8, nullptr) || !klass) {
        printf("%016llX  <bad object>\n", obj);
        return 1;
    }
    printf("%016llX  klass=%016llX\n", obj, klass);
    const uint64_t offs[] = { 0x00, 0x08, 0x10, 0x18, 0x20, 0x28 };
    for (uint64_t off : offs) {
        uint64_t p = 0;
        if (!ReadProcessMemory(g_proc, (LPCVOID)(klass + off), &p, 8, nullptr)) continue;
        char s[192];
        if (ReadStr(p, s, sizeof(s)))
            printf("    +%02llX  %016llX  \"%s\"\n", off, p, s);
    }
    return 0;
}

int CmdScanObj(uint64_t klass, size_t maxOut) {
    size_t n = CountInstances(klass, maxOut);
    printf("instances=%zu\n", n);
    return n ? 0 : 1;
}

// klass+0xB8 is static_fields. Read it, then read the field twice.
int CmdStatic(uint64_t klass, uint64_t off) {
    uint64_t sf = 0;
    if (!ReadProcessMemory(g_proc, (LPCVOID)(klass + 0xB8), &sf, 8, nullptr) || sf < 0x10000) {
        printf("klass=%016llX  static_fields=<none>\n", klass);
        return 1;
    }
    printf("klass=%016llX  static_fields=%016llX  field=+%llX\n", klass, sf, off);
    uint64_t a = 0, b = 0;
    ReadProcessMemory(g_proc, (LPCVOID)(sf + off), &a, 8, nullptr);
    Sleep(120);
    ReadProcessMemory(g_proc, (LPCVOID)(sf + off), &b, 8, nullptr);
    printf("  read1=%016llX  read2=%016llX  %s\n", a, b, a == b ? "stable" : "UNSTABLE");
    return 0;
}

// image / name / namespace of a klass, plus the image's own name for validation
int CmdKimg(uint64_t klass) {
    uint64_t image = 0, namePtr = 0, nsPtr = 0;
    ReadProcessMemory(g_proc, (LPCVOID)(klass + 0x00), &image, 8, nullptr);
    ReadProcessMemory(g_proc, (LPCVOID)(klass + 0x10), &namePtr, 8, nullptr);
    ReadProcessMemory(g_proc, (LPCVOID)(klass + 0x18), &nsPtr, 8, nullptr);
    char name[128], ns[128], iname[128];
    bool hn = ReadStr(namePtr, name, sizeof(name));
    bool hns = ReadStr(nsPtr, ns, sizeof(ns));
    uint64_t imgName = 0;
    if (image >= 0x10000) ReadProcessMemory(g_proc, (LPCVOID)image, &imgName, 8, nullptr);
    bool hi = ReadStr(imgName, iname, sizeof(iname));
    printf("klass=%016llX image=%016llX image_name=\"%s\"\n", klass, image, hi ? iname : "");
    printf("  name=\"%s\" ns=\"%s\"\n", hn ? name : "", hns ? ns : "");
    return 0;
}

// decode an Il2CppMetadataUsage token: kind = raw >> 29, index = raw & 0x1FFFFFFF
int CmdUsage(uint64_t arg) {
    uint64_t va = ResolveAddr(arg);
    uint32_t raw = 0;
    if (!ReadProcessMemory(g_proc, (LPCVOID)va, &raw, 4, nullptr)) {
        fprintf(stderr, "unreadable at %016llX\n", va);
        return 1;
    }
    uint32_t kind = raw >> 29, idx = raw & 0x1FFFFFFF;
    static const char* kinds[] = { "Invalid", "TypeInfo", "Il2CppType", "MethodDef",
                                   "FieldInfo", "StringLiteral", "MethodRef" };
    printf("va=%016llX rva=%08llX raw=%08X kind=%u (%s) index=%u\n",
           va, va - g_base, raw, kind, kind <= 6 ? kinds[kind] : "?", idx);
    return 0;
}

int CmdSlots() {
    struct H { const char* name; uint64_t rva; };
    const H hints[] = {
        { "worldmodel",         0x81D36C8 },
        { "battlecameramodel",  0x81CB420 },
        { "worldentitiesmodel", 0x81D0710 },
        { "battlecharactermodel", 0x8196748 },
    };
    for (const H& h : hints) {
        uint64_t raw64 = 0;
        if (!ReadProcessMemory(g_proc, (LPCVOID)(g_base + h.rva), &raw64, 8, nullptr)) {
            printf("%-22s rva=%08llX <unreadable>\n", h.name, h.rva);
            continue;
        }
        uint32_t raw32 = (uint32_t)raw64;
        uint32_t kind = raw32 >> 29, idx = raw32 & 0x1FFFFFFF;
        const char* cls = "pointer";
        if (kind >= 1 && kind <= 6 && idx < 0x20000000 && (raw64 >> 32) == 0) cls = "usage-token";
        printf("%-22s rva=%08llX raw=%016llX kind=%u idx=%u -> %s\n",
               h.name, h.rva, raw64, kind, idx, cls);
    }
    return 0;
}

int CmdFields(uint64_t klass, size_t max) {
    char cls[96];
    uint64_t np = 0;
    ReadProcessMemory(g_proc, (LPCVOID)(klass + 0x10), &np, 8, nullptr);
    if (!ReadStr(np, cls, sizeof(cls))) { fprintf(stderr, "not a klass\n"); return 1; }
    printf("klass=%016llX name=\"%s\"\n", klass, cls);
    size_t shown = 0;
    for (uint64_t off = 0x20; off < 0x200 && shown < max; off += 8) {
        uint64_t namePtr = 0, typePtr = 0;
        if (!ReadProcessMemory(g_proc, (LPCVOID)(klass + off), &namePtr, 8, nullptr)) break;
        char fname[96];
        if (!ReadStr(namePtr, fname, sizeof(fname))) continue;
        ReadProcessMemory(g_proc, (LPCVOID)(klass + off + 8), &typePtr, 8, nullptr);
        printf("  +%03llX  name=\"%s\"  type=%016llX\n", off, fname, typePtr);
        shown++;
    }
    printf("fields=%zu\n", shown);
    return shown ? 0 : 1;
}

int CmdTable(int seconds) {
    uint64_t lo = 0, hi = 0;
    for (int i = 0; i < seconds; i++) { if (LoadBand(lo, hi)) break; Sleep(1000); }
    if (!lo) { fprintf(stderr, "class table not found\n"); return 1; }
    printf("band=%llX-%llX cached to %s\n", lo, hi, kCacheFile);
    return 0;
}

// Name lookup. No band, no in-band filter on the name pointer: real il2cpp
// names live in the module string table, not in any heap band.
int CmdFindName(const char* name, uint64_t start, uint64_t end) {
    std::vector<Region> regs;
    if (start == 0 && end == 0) {
        if (!CollectRegions(regs)) { fprintf(stderr, "region walk failed\n"); return 1; }
    } else {
        regs.push_back({ start, end - start, PAGE_READWRITE });
    }
    const size_t kChunk = 0x10000;
    std::vector<uint8_t> buf(kChunk);
    size_t found = 0;
    for (const auto& r : regs) {
        for (uint64_t va = r.base; va < r.base + r.size; va += kChunk) {
            size_t want = (size_t)std::min<uint64_t>(kChunk, r.base + r.size - va);
            SIZE_T got = 0;
            if (!ReadProcessMemory(g_proc, (LPCVOID)va, buf.data(), want, &got) || got == 0) continue;
            for (size_t i = 0; i + 8 <= got; i += 8) {
                uint64_t v;
                memcpy(&v, buf.data() + i, 8);
                if (v < 0x10000) continue;
                char s[96];
                if (!ReadStr(v, s, sizeof(s))) continue;
                if (!ContainsI(s, name)) continue;
                uint64_t slot = va + i;
                if (!IsKlassFor(slot, v)) continue;
                uint64_t klass = slot - 0x10, nsPtr = 0;
                ReadProcessMemory(g_proc, (LPCVOID)(klass + 0x18), &nsPtr, 8, nullptr);
                char ns[96];
                bool hasNs = ReadStr(nsPtr, ns, sizeof(ns));
                found++;
                printf("klass=%016llX  name=\"%s\"  ns=\"%s\"\n", klass, s, hasNs ? ns : "");
            }
        }
    }
    printf("classes=%zu\n", found);
    return found ? 0 : 1;
}

int CmdFindNs(const char* ns, uint64_t start, uint64_t end) {
    std::vector<Region> regs;
    if (start == 0 && end == 0) {
        if (!CollectRegions(regs)) { fprintf(stderr, "region walk failed\n"); return 1; }
    } else {
        regs.push_back({ start, end - start, PAGE_READWRITE });
    }
    const size_t kChunk = 0x10000;
    std::vector<uint8_t> buf(kChunk);
    size_t found = 0;
    for (const auto& r : regs) {
        for (uint64_t va = r.base; va < r.base + r.size; va += kChunk) {
            size_t want = (size_t)std::min<uint64_t>(kChunk, r.base + r.size - va);
            SIZE_T got = 0;
            if (!ReadProcessMemory(g_proc, (LPCVOID)va, buf.data(), want, &got) || got == 0) continue;
            for (size_t i = 0; i + 8 <= got; i += 8) {
                uint64_t v;
                memcpy(&v, buf.data() + i, 8);
                if (v < 0x10000) continue;
                char nm[96];
                if (!ReadStr(v, nm, sizeof(nm))) continue;
                uint64_t slot = va + i;
                if (!IsKlassFor(slot, v)) continue;
                uint64_t klass = slot - 0x10, nsPtr = 0;
                ReadProcessMemory(g_proc, (LPCVOID)(klass + 0x18), &nsPtr, 8, nullptr);
                char nsb[96];
                if (!ReadStr(nsPtr, nsb, sizeof(nsb))) continue;
                if (!ContainsI(nsb, ns)) continue;
                found++;
                printf("klass=%016llX  name=\"%s\"  ns=\"%s\"\n", klass, nm, nsb);
            }
        }
    }
    printf("classes=%zu\n", found);
    return found ? 0 : 1;
}

void Usage() {
    fprintf(stderr,
        "sx-find <cmd> ...\n"
        "  rva       <rva> [len]\n"
        "  rvaqw     <rva> <count>\n"
        "  walk      <rva> [off ...]\n"
        "  regions\n"
        "  table     [waitSec]\n"
        "  slots\n"
        "  usage     <rva|va>\n"
        "  kimg      <klassVA>\n"
        "  static    <klassVA> <fieldOffsetHex>\n"
        "  fields    <klassVA> [max]\n"
        "  heapscan  <rva|va> <len> [max]\n"
        "  findstr   <rva|va> <len> <utf8>\n"
        "  peek      <va> [len]\n"
        "  qw        <va> <count>\n"
        "  name      <objectVA>\n"
        "  scanobj   <klassVA> [max]\n"
        "  findname  <name> [startVA endVA]\n"
        "  findns    <nsSubstr> [startVA endVA]\n"
        "  (rva below module size is an RVA, at or above is a VA)\n");
}

} // namespace

int main(int argc, char** argv) {
    if (argc < 2) { Usage(); return 2; }

    size_t candidates = 0;
    DWORD pid = PickPid(&candidates);
    if (!pid) { fprintf(stderr, "no game: process not running: ROB RUN.exe\n"); return 1; }
    if (candidates > 1) fprintf(stderr, "note: %zu matching processes, using %lu\n", candidates, pid);

    g_proc = OpenProcess(PROCESS_QUERY_INFORMATION | PROCESS_VM_READ, FALSE, pid);
    if (!g_proc) { fprintf(stderr, "OpenProcess failed (%lu)\n", GetLastError()); return 1; }

    if (!ModuleInfo(pid, kModuleName, &g_base, &g_modSize)) {
        fprintf(stderr, "GameAssembly.dll not loaded in pid %lu\n", pid);
        CloseHandle(g_proc); return 1;
    }
    if (!g_modSize) g_modSize = 0x10000000ULL;
    g_imgEnd = g_base + g_modSize;

    printf("pid=%lu base=%016llX size=%08llX\n", pid, g_base, g_modSize);

    std::string cmd = argv[1];
    int rc = 2;
    if (cmd == "rva" && argc >= 3) {
        size_t len = (argc >= 4) ? (size_t)strtoul(argv[3], nullptr, 16) : 0x80;
        rc = CmdRva(ParseHex(argv[2]), len);
    }
    else if (cmd == "rvaqw" && argc >= 4) rc = CmdRvaQw(ParseHex(argv[2]), (size_t)strtoul(argv[3], nullptr, 10));
    else if (cmd == "walk" && argc >= 3) rc = CmdWalk(ParseHex(argv[2]), &argv[3], (size_t)(argc - 3));
    else if (cmd == "regions") rc = CmdRegions();
    else if (cmd == "table") rc = CmdTable((argc >= 3) ? atoi(argv[2]) : 30);
    else if (cmd == "slots") rc = CmdSlots();
    else if (cmd == "usage" && argc >= 3) rc = CmdUsage(ParseHex(argv[2]));
    else if (cmd == "kimg" && argc >= 3) rc = CmdKimg(ParseHex(argv[2]));
    else if (cmd == "static" && argc >= 4) rc = CmdStatic(ParseHex(argv[2]), ParseHex(argv[3]));
    else if (cmd == "fields" && argc >= 3) {
        size_t max = (argc >= 4) ? (size_t)strtoul(argv[3], nullptr, 10) : 64;
        rc = CmdFields(ParseHex(argv[2]), max);
    }
    else if (cmd == "heapscan" && argc >= 4) {
        size_t maxOut = (argc >= 5) ? (size_t)strtoul(argv[4], nullptr, 10) : 4000;
        rc = CmdHeapScan(ParseHex(argv[2]), ParseHex(argv[3]), maxOut);
    }
    else if (cmd == "findstr" && argc >= 5) rc = CmdFindStr(ParseHex(argv[2]), ParseHex(argv[3]), argv[4]);
    else if (cmd == "peek" && argc >= 3) {
        size_t len = (argc >= 4) ? (size_t)strtoul(argv[3], nullptr, 16) : 0x100;
        rc = CmdPeek(ParseHex(argv[2]), len);
    }
    else if (cmd == "qw" && argc >= 4) rc = CmdQw(ParseHex(argv[2]), (size_t)strtoul(argv[3], nullptr, 10));
    else if (cmd == "name" && argc >= 3) rc = CmdName(ParseHex(argv[2]));
    else if (cmd == "scanobj" && argc >= 3) {
        size_t maxOut = (argc >= 4) ? (size_t)strtoul(argv[3], nullptr, 10) : 100;
        rc = CmdScanObj(ParseHex(argv[2]), maxOut);
    }
    else if (cmd == "findname" && argc >= 3)
        rc = (argc >= 5) ? CmdFindName(argv[2], ParseHex(argv[3]), ParseHex(argv[4]))
                         : CmdFindName(argv[2], 0, 0);
    else if (cmd == "findns" && argc >= 3)
        rc = (argc >= 5) ? CmdFindNs(argv[2], ParseHex(argv[3]), ParseHex(argv[4]))
                         : CmdFindNs(argv[2], 0, 0);
    else Usage();

    CloseHandle(g_proc);
    return rc;
}