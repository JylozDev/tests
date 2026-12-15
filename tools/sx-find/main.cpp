// sx-find - auxiliary memory forensics for Singularity-X phase 4
// Standalone: no sx-core linkage, own process handle and region walk.
#define _CRT_SECURE_NO_WARNINGS
#include <windows.h>
#include <tlhelp32.h>
#include <cstdio>
#include <cstdint>
#include <cstring>
#include <cstdlib>
#include <string>
#include <vector>
#include <algorithm>

namespace {

const wchar_t* kProcessName = L"ROB RUN.exe";
const wchar_t* kModuleName  = L"GameAssembly.dll";
const char*    kCacheFile   = "sx-table.txt";

struct Region { uint64_t base; uint64_t size; DWORD prot; };

HANDLE   g_proc   = nullptr;
uint64_t g_base   = 0;
uint64_t g_imgEnd = 0;

uint64_t ModuleBase(DWORD pid, const wchar_t* name) {
    HANDLE snap = CreateToolhelp32Snapshot(TH32CS_SNAPMODULE | TH32CS_SNAPMODULE32, pid);
    if (snap == INVALID_HANDLE_VALUE) return 0;
    MODULEENTRY32W me{}; me.dwSize = sizeof(me);
    uint64_t r = 0;
    if (Module32FirstW(snap, &me)) do {
        if (_wcsicmp(me.szModule, name) == 0) { r = (uint64_t)me.modBaseAddr; break; }
    } while (Module32NextW(snap, &me));
    CloseHandle(snap);
    return r;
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
    for (DWORD p : pids) if (ModuleBase(p, kModuleName)) return p;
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

bool IsKlassFor(uint64_t slot, uint64_t v, const char* wantNs) {
    if (slot < 0x18) return false;
    uint64_t klass = slot - 0x10;
    uint64_t namePtr = 0, nsPtr = 0;
    if (!ReadProcessMemory(g_proc, (LPCVOID)(klass + 0x10), &namePtr, 8, nullptr)) return false;
    if (namePtr != v) return false;
    if (!wantNs) return true;
    if (!ReadProcessMemory(g_proc, (LPCVOID)(klass + 0x18), &nsPtr, 8, nullptr)) return false;
    char ns[48];
    if (!ReadStr(nsPtr, ns, sizeof(ns))) return false;
    return strcmp(ns, wantNs) == 0;
}

bool ScanAnchor(uint64_t from, uint64_t to, uint64_t* outKlass) {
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
            if (!IsKlassFor(va + i, v, "System")) continue;
            if (outKlass) *outKlass = va + i - 0x10;
            return true;
        }
    }
    return false;
}

bool DiscoverBand(uint64_t& lo, uint64_t& hi) {
    std::vector<Region> regs;
    if (!CollectRegions(regs)) return false;
    for (size_t ri = 0; ri < regs.size(); ri++) {
        if (!ScanAnchor(regs[ri].base, regs[ri].base + regs[ri].size, nullptr)) continue;
        uint64_t l = regs[ri].base;
        uint64_t h = regs[ri].base + regs[ri].size;
        for (size_t k = ri; k-- > 0;) {
            if (l - (regs[k].base + regs[k].size) > 0x4000000ULL) break;
            l = regs[k].base;
        }
        for (size_t k = ri + 1; k < regs.size(); k++) {
            if (regs[k].base - h > 0x4000000ULL) break;
            h = regs[k].base + regs[k].size;
        }
        if (h - l > 0x80000000ULL) h = l + 0x80000000ULL;
        lo = l; hi = h;
        return true;
    }
    return false;
}

bool ValidBand(uint64_t lo, uint64_t hi) {
    uint64_t probeEnd = lo + 0x80000ULL;
    if (hi < probeEnd) probeEnd = hi;
    return ScanAnchor(lo, probeEnd, nullptr);
}

bool LoadBand(uint64_t& lo, uint64_t& hi) {
    FILE* f = fopen(kCacheFile, "r");
    if (f) {
        unsigned long long a = 0, b = 0;
        if (fscanf(f, "%llx %llx", &a, &b) == 2 && b > a) { lo = a; hi = b; }
        fclose(f);
        if (lo && hi && ValidBand(lo, hi)) return true;
    }
    if (!DiscoverBand(lo, hi)) return false;
    FILE* o = fopen(kCacheFile, "w");
    if (o) { fprintf(o, "%llX %llX\n", lo, hi); fclose(o); }
    return true;
}

bool WaitBand(uint64_t& lo, uint64_t& hi, int seconds) {
    for (int i = 0; i < seconds; i++) {
        if (LoadBand(lo, hi)) return true;
        Sleep(1000);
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
    printf("private RW regions: %zu  total=%llu MB\n", regs.size(), total / (1024 * 1024));
    for (const auto& r : regs)
        printf("  %016llX  size=%08llX  prot=%03lX\n", r.base, r.size, r.prot);
    return 0;
}

int CmdHeapScan(uint64_t rva, uint64_t len, size_t maxOut) {
    std::vector<Region> regs;
    if (!CollectRegions(regs)) { fprintf(stderr, "region walk failed\n"); return 1; }
    uint64_t start = g_base + rva;
    uint64_t end   = start + len;
    if (end > g_imgEnd) end = g_imgEnd;
    const size_t kChunk = 0x10000;
    std::vector<uint8_t> buf(kChunk);
    size_t printed = 0, hits = 0;
    uint64_t qwords = 0;
    for (uint64_t va = start; va < end; va += kChunk) {
        size_t want = (size_t)std::min<uint64_t>(kChunk, end - va);
        SIZE_T got = 0;
        if (!ReadProcessMemory(g_proc, (LPCVOID)va, buf.data(), want, &got) || got == 0) {
            printf("%08llX  <unreadable>\n", va - g_base);
            continue;
        }
        for (size_t i = 0; i + 8 <= got; i += 8) {
            uint64_t v;
            memcpy(&v, buf.data() + i, 8);
            qwords++;
            if (v < 0x10000) continue;
            const Region* r = FindRegion(regs, v);
            if (!r) continue;
            hits++;
            if (printed < maxOut) {
                printf("%08llX  %016llX  -> %016llX size=%08llX prot=%03lX\n",
                       va + i - g_base, v, r->base, r->size, r->prot);
                printed++;
            }
        }
    }
    printf("hits=%zu printed=%zu scanned_qwords=%llu\n", hits, printed, qwords);
    return 0;
}

int CmdFindStr(uint64_t rva, uint64_t len, const char* pat) {
    size_t plen = strlen(pat);
    if (plen == 0) { fprintf(stderr, "empty pattern\n"); return 1; }
    uint64_t start = g_base + rva;
    uint64_t end   = start + len;
    if (end > g_imgEnd) end = g_imgEnd;
    const size_t kChunk = 0x100000;
    std::vector<uint8_t> buf(kChunk + plen);
    size_t hits = 0;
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

// Single-read helpers that work in module RVAs, so nothing has to be added
// by hand and no bulk scan is needed.
int CmdRva(uint64_t rva, size_t len) { return CmdPeek(g_base + rva, len); }
int CmdRvaQw(uint64_t rva, size_t count) { return CmdQw(g_base + rva, count); }

// Follow a pointer chain: read qword at base+rva, then add each offset in turn.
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
    if (!WaitBand(lo, hi, seconds)) { fprintf(stderr, "class table not found after %ds\n", seconds); return 1; }
    FILE* o = fopen(kCacheFile, "w");
    if (o) { fprintf(o, "%llX %llX\n", lo, hi); fclose(o); }
    printf("band=%llX-%llX cached to %s\n", lo, hi, kCacheFile);
    return 0;
}

int CmdResolve(const char* name, size_t maxOut) {
    uint64_t lo = 0, hi = 0;
    if (!LoadBand(lo, hi)) { fprintf(stderr, "class table not found\n"); return 1; }
    printf("band=%llX-%llX\n", lo, hi);
    const size_t kChunk = 0x10000;
    std::vector<uint8_t> buf(kChunk);
    size_t found = 0;
    for (uint64_t va = lo; va < hi; va += kChunk) {
        size_t want = (size_t)std::min<uint64_t>(kChunk, hi - va);
        SIZE_T got = 0;
        if (!ReadProcessMemory(g_proc, (LPCVOID)va, buf.data(), want, &got) || got == 0) continue;
        for (size_t i = 0; i + 8 <= got; i += 8) {
            uint64_t v;
            memcpy(&v, buf.data() + i, 8);
            if (v < lo || v >= hi) continue;
            char s[96];
            if (!ReadStr(v, s, sizeof(s))) continue;
            if (strcmp(s, name) != 0) continue;
            uint64_t slot = va + i;
            if (!IsKlassFor(slot, v, nullptr)) continue;
            uint64_t klass = slot - 0x10;
            uint64_t nsPtr = 0;
            ReadProcessMemory(g_proc, (LPCVOID)(klass + 0x18), &nsPtr, 8, nullptr);
            char ns[96];
            bool hasNs = ReadStr(nsPtr, ns, sizeof(ns));
            found++;
            printf("klass=%016llX  name=\"%s\"  ns=\"%s\"\n", klass, s, hasNs ? ns : "");
            if (found >= maxOut) { printf("classes=%zu (capped)\n", found); return 0; }
        }
    }
    printf("classes=%zu\n", found);
    return found ? 0 : 1;
}

int CmdWorld(int seconds) {
    uint64_t lo = 0, hi = 0;
    if (!WaitBand(lo, hi, seconds)) { fprintf(stderr, "class table not found\n"); return 1; }
    printf("band=%llX-%llX\n", lo, hi);
    const char* names[] = { "Transform", "GameObject", "Camera", "RectTransform", "MonoBehaviour" };
    const size_t kNames = sizeof(names) / sizeof(names[0]);
    std::vector<uint64_t> klasses(kNames, 0);
    const size_t kChunk = 0x10000;
    std::vector<uint8_t> buf(kChunk);
    for (uint64_t va = lo; va < hi; va += kChunk) {
        size_t want = (size_t)std::min<uint64_t>(kChunk, hi - va);
        SIZE_T got = 0;
        if (!ReadProcessMemory(g_proc, (LPCVOID)va, buf.data(), want, &got) || got == 0) continue;
        for (size_t i = 0; i + 8 <= got; i += 8) {
            uint64_t v;
            memcpy(&v, buf.data() + i, 8);
            if (v < lo || v >= hi) continue;
            char s[96];
            if (!ReadStr(v, s, sizeof(s))) continue;
            size_t idx = kNames;
            for (size_t k = 0; k < kNames; k++)
                if (klasses[k] == 0 && strcmp(s, names[k]) == 0) { idx = k; break; }
            if (idx == kNames) continue;
            uint64_t slot = va + i;
            if (!IsKlassFor(slot, v, nullptr)) continue;
            klasses[idx] = slot - 0x10;
        }
    }
    for (size_t k = 0; k < kNames; k++)
        printf("%-16s %s\n", names[k], klasses[k] ? "resolved" : "<not found>");
    if (!klasses[0]) return 1;
    for (int s = 0; s < seconds; s++) {
        size_t n = CountInstances(klasses[0], 5);
        printf("t=%03ds transform_instances=%zu\n", s, n);
        if (n) {
            for (size_t k = 1; k < kNames; k++)
                if (klasses[k]) printf("%-16s instances=%zu\n", names[k], CountInstances(klasses[k], 0));
            printf("world=present\n");
            return 0;
        }
        Sleep(1000);
    }
    printf("world=absent\n");
    return 1;
}

int CmdFindName(const char* name, uint64_t start, uint64_t end) {
    if (end <= start) { fprintf(stderr, "bad band\n"); return 1; }
    const size_t kChunk = 0x10000;
    std::vector<uint8_t> buf(kChunk);
    size_t found = 0;
    for (uint64_t va = start; va < end; va += kChunk) {
        size_t want = (size_t)std::min<uint64_t>(kChunk, end - va);
        SIZE_T got = 0;
        if (!ReadProcessMemory(g_proc, (LPCVOID)va, buf.data(), want, &got) || got == 0) continue;
        for (size_t i = 0; i + 8 <= got; i += 8) {
            uint64_t v;
            memcpy(&v, buf.data() + i, 8);
            if (v < start || v >= end) continue;
            char s[96];
            if (!ReadStr(v, s, sizeof(s))) continue;
            if (!ContainsI(s, name)) continue;
            uint64_t slot = va + i;
            if (!IsKlassFor(slot, v, nullptr)) continue;
            uint64_t klass = slot - 0x10, nsPtr = 0;
            ReadProcessMemory(g_proc, (LPCVOID)(klass + 0x18), &nsPtr, 8, nullptr);
            char ns[96];
            bool hasNs = ReadStr(nsPtr, ns, sizeof(ns));
            found++;
            printf("klass=%016llX  name=\"%s\"  ns=\"%s\"\n", klass, s, hasNs ? ns : "");
        }
    }
    printf("classes=%zu\n", found);
    return found ? 0 : 1;
}

int CmdFindNs(const char* ns, uint64_t start, uint64_t end) {
    if (end <= start) { fprintf(stderr, "bad band\n"); return 1; }
    const size_t kChunk = 0x10000;
    std::vector<uint8_t> buf(kChunk);
    size_t found = 0;
    for (uint64_t va = start; va < end; va += kChunk) {
        size_t want = (size_t)std::min<uint64_t>(kChunk, end - va);
        SIZE_T got = 0;
        if (!ReadProcessMemory(g_proc, (LPCVOID)va, buf.data(), want, &got) || got == 0) continue;
        for (size_t i = 0; i + 8 <= got; i += 8) {
            uint64_t v;
            memcpy(&v, buf.data() + i, 8);
            if (v < start || v >= end) continue;
            char nm[96];
            if (!ReadStr(v, nm, sizeof(nm))) continue;
            uint64_t slot = va + i;
            if (!IsKlassFor(slot, v, nullptr)) continue;
            uint64_t klass = slot - 0x10, nsPtr = 0;
            ReadProcessMemory(g_proc, (LPCVOID)(klass + 0x18), &nsPtr, 8, nullptr);
            char nsb[96];
            if (!ReadStr(nsPtr, nsb, sizeof(nsb))) continue;
            if (!ContainsI(nsb, ns)) continue;
            found++;
            printf("klass=%016llX  name=\"%s\"  ns=\"%s\"\n", klass, nm, nsb);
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
        "  resolve   <exactName> [max]\n"
        "  world     [waitSec]\n"
        "  fields    <klassVA> [max]\n"
        "  heapscan  <rva> <len> [max]\n"
        "  findstr   <rva> <len> <utf8>\n"
        "  peek      <va> [len]\n"
        "  qw        <va> <count>\n"
        "  name      <objectVA>\n"
        "  scanobj   <klassVA> [max]\n"
        "  findname  <name> <startVA> <endVA>\n"
        "  findns    <nsSubstr> <startVA> <endVA>\n");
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

    g_base = ModuleBase(pid, kModuleName);
    if (!g_base) { fprintf(stderr, "GameAssembly.dll not loaded in pid %lu\n", pid); CloseHandle(g_proc); return 1; }
    g_imgEnd = g_base + 0x10000000ULL;

    printf("pid=%lu base=%016llX\n", pid, g_base);

    std::string cmd = argv[1];
    int rc = 2;
    if (cmd == "rva" && argc >= 3) {
        size_t len = (argc >= 4) ? (size_t)strtoul(argv[3], nullptr, 16) : 0x80;
        rc = CmdRva(ParseHex(argv[2]), len);
    }
    else if (cmd == "rvaqw" && argc >= 4) rc = CmdRvaQw(ParseHex(argv[2]), (size_t)strtoul(argv[3], nullptr, 10));
    else if (cmd == "walk" && argc >= 3) rc = CmdWalk(ParseHex(argv[2]), &argv[3], (size_t)(argc - 3));
    else if (cmd == "regions") rc = CmdRegions();
    else if (cmd == "table") rc = CmdTable((argc >= 3) ? atoi(argv[2]) : 60);
    else if (cmd == "world") rc = CmdWorld((argc >= 3) ? atoi(argv[2]) : 90);
    else if (cmd == "resolve" && argc >= 3) {
        size_t maxOut = (argc >= 4) ? (size_t)strtoul(argv[3], nullptr, 10) : 20;
        rc = CmdResolve(argv[2], maxOut);
    }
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
    else if (cmd == "findname" && argc >= 5) rc = CmdFindName(argv[2], ParseHex(argv[3]), ParseHex(argv[4]));
    else if (cmd == "findns" && argc >= 5) rc = CmdFindNs(argv[2], ParseHex(argv[3]), ParseHex(argv[4]));
    else Usage();

    CloseHandle(g_proc);
    return rc;
}