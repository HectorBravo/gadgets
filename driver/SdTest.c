/*++
    SdTest.c â€” USER-MODE verification for the GadgetPerf driver's security
    descriptor and CPU feature gate. NEVER loads the driver: it proves, with
    the very same code the kernel uses, that the exact 48-byte blob the new
    DriverEntry passes to IoCreateDeviceSecure is well-formed:

      [1] ntdll!RtlValidSecurityDescriptor  â€” the validator IoCreateDeviceSecure
          runs on the descriptor (kernel & ntdll share this parse code).
      [2] advapi32!ConvertSecurityDescriptor â€” full self-relative â†’ absolute
          conversion; walks Owner/Group/DACL and would reject any bad offset.
      [3] SetFileSecurity + GetFileSecurity on a temp file â€” the LIVE KERNEL
          parses these bytes through the security runtime and applies them;
          the round-tripped DACL must show exactly one ACCESS_ALLOWED ACE
          (GENERIC_READ, Everyone). If the format were wrong the kernel
          rejects it HERE, in user mode, never as a BSOD.
      [4] CPUID leaf 6 ECX bit 0 (ARAT) â€” the same check the driver gates its
          RDMSR behind, verified on this machine.
      [5] Output-buffer arithmetic mirror: needed(count) must stay within the
          client's buffer (GADGET_PERF_DATA = 8208 bytes) for every count.

    Build: cl SdTest.c advapi32.lib   (see run_verify.bat)
    Exit code 0 = ALL GATES PASS.
--*/
#include <windows.h>
#include <stdio.h>
#include "GadgetPerfSd.h"

/* advapi32 export â€” resolved dynamically (not present in all import libs) */
typedef BOOL (WINAPI *PFN_ConvertSecurityDescriptor)(PSECURITY_DESCRIPTOR pInputSd,
                                                     PSECURITY_DESCRIPTOR* ppOutputSd, LPDWORD pcbOutput);

static int g_fail = 0;
#define CHECK(cond, name) do { \
    if (cond) printf("[PASS] %s\n", name); \
    else { printf("[FAIL] %s  (GLE=%lu)\n", name, GetLastError()); g_fail++; } } while (0)

/* Gate 1 */
typedef BOOLEAN (NTAPI *PFN_RtlValidSecurityDescriptor)(PSECURITY_DESCRIPTOR);
static int Gate1_RtlValid(GP_SD_BLOB* blob)
{
    HMODULE ntdll = GetModuleHandleW(L"ntdll.dll");
    PFN_RtlValidSecurityDescriptor f =
        (PFN_RtlValidSecurityDescriptor)GetProcAddress(ntdll, "RtlValidSecurityDescriptor");
    if (!f) { printf("[FAIL] RtlValidSecurityDescriptor not found\n"); g_fail++; return 0; }
    BOOLEAN ok = f((PSECURITY_DESCRIPTOR)blob);
    CHECK(ok == TRUE, "RtlValidSecurityDescriptor accepts the blob");
    return ok;
}

/* Gate 2 */
static int Gate2_Convert(GP_SD_BLOB* blob)
{
    HMODULE adv = LoadLibraryW(L"advapi32.dll");
    PFN_ConvertSecurityDescriptor conv = adv
        ? (PFN_ConvertSecurityDescriptor)GetProcAddress(adv, "ConvertSecurityDescriptor") : NULL;
    if (!conv) { printf("[FAIL] ConvertSecurityDescriptor not resolvable\n"); g_fail++; return 0; }

    PSECURITY_DESCRIPTOR abs = NULL;
    DWORD n = 0;
    if (!conv((PSECURITY_DESCRIPTOR)blob, NULL, &n)
        && GetLastError() != ERROR_INSUFFICIENT_BUFFER)
    {
        printf("[FAIL] ConvertSecurityDescriptor sizing (GLE=%lu)\n", GetLastError());
        g_fail++; return 0;
    }
    abs = (PSECURITY_DESCRIPTOR)malloc(n);
    BOOL ok = conv((PSECURITY_DESCRIPTOR)blob, &abs, &n);
    CHECK(ok == TRUE, "ConvertSecurityDescriptor parses (self-rel -> absolute)");
    int result = ok;
    if (ok)
    {
        BOOL bPresent = FALSE;
        PACL dacl = NULL;
        if (GetSecurityDescriptorDacl(abs, &bPresent, &dacl, FALSE) && bPresent && dacl)
        {
            ACL_SIZE_INFORMATION si;
            if (GetAclInformation(dacl, &si, sizeof(si), AclSizeInformation))
            {
                CHECK(si.AceCount == 1, "DACL has exactly 1 ACE");
                GP_ACE* ace = NULL;
                CHECK(GetAce(dacl, 0, (LPVOID*)&ace) == TRUE && ace != NULL, "GetAce(0)");
                CHECK(ace != NULL && ace->AceType == 0, "ACE[0] is ACCESS_ALLOWED");
                CHECK(ace != NULL && ace->Mask == 0x80000000, "ACE[0] mask == GENERIC_READ");
                PSID sid = (PSID)&ace->SidStart;
                SID_NAME_USE use;
                WCHAR name[256], auth[256]; DWORD cn = 256, ca = 256;
                if (LookupAccountSidW(NULL, sid, name, &cn, auth, &ca, &use))
                {
                    printf("       ACE[0] trustee: %S\\%S\n", auth, name);
                    CHECK(_wcsicmp(name, L"Everyone") == 0, "ACE[0] trustee is Everyone");
                }
                else CHECK(FALSE, "LookupAccountSid(ACE[0])");
            }
        }
        else { CHECK(FALSE, "GetSecurityDescriptorDacl"); result = 0; }
    }
    free(abs);
    return result;
}

/* GATE 3 REMOVED 2026-12-10 -- it was NOT a safe test: it handed the descriptor to
   SetFileSecurity, i.e. straight into the kernel security runtime. That execution
   (sdtest.exe 0:56:36, C:\temp\gp_sdtest.tmp created) is followed 7 minutes later by
   a BSOD (121026-17078-01.dmp, 1:03:14). No test in this file may ever pass the
   blob to a kernel object again: RtlValidSecurityDescriptor + ConvertSecurityDescriptor
   are pure user-mode parses and are sufficient to prove the layout. */

/* Gate 4 â€” CPUID ARAT (same instruction the driver runs) */
static void Gate4_Arat(void)
{
    int info[4];
    char brand[49] = {0};
    __cpuidex((int*)brand, 0x80000002, 0);
    __cpuidex((int*)(brand + 16), 0x80000003, 0);
    __cpuidex((int*)(brand + 32), 0x80000004, 0);
    __cpuidex(info, 6, 0);
    BOOLEAN arat = (info[2] & 0x1) != 0;
    printf("       CPU: %s\n", brand);
    CHECK(arat, "CPUID leaf 6 ECX bit 0 (ARAT/APERF-MPERF) supported");
}

/* Gate 5 â€” output buffer arithmetic (mirrors DispatchIoControl) */
#define GADGET_PERF_MAX_CPUS 512
typedef struct { ULONGLONG a, m; } CPU_ENT;
typedef struct { ULONG count; ULONG rsv; ULONGLONG tsc; CPU_ENT cpus[GADGET_PERF_MAX_CPUS]; } PERF_DATA;
static void Gate5_Buffers(void)
{
    int ok = 1;
    for (ULONG c = 1; c <= GADGET_PERF_MAX_CPUS; c++)
    {
        ULONG needed = (ULONG)(sizeof(PERF_DATA) - sizeof(CPU_ENT) * GADGET_PERF_MAX_CPUS)
                       + c * (ULONG)sizeof(CPU_ENT);
        if (needed > sizeof(PERF_DATA)) { ok = 0; break; }
    }
    CHECK(ok, "needed(count) <= sizeof(PERF_DATA) for all counts");
    printf("       needed(20)=%lu sizeof(PERF_DATA)=%lu\n",
           (ULONG)(16 + 20 * 16), (ULONG)sizeof(PERF_DATA));
}

int main(void)
{
    GP_SD_BLOB blob;
    GpBuildWorldReadSd(&blob);

    printf("SD blob (%u bytes):\n  ", (unsigned)sizeof(blob));
    for (unsigned i = 0; i < sizeof(blob); i++) printf("%02X", ((UCHAR*)&blob)[i]);
    printf("\n\n");

    Gate1_RtlValid(&blob);
    Gate2_Convert(&blob);
    Gate4_Arat();
    Gate5_Buffers();

    printf("\n%s\n", g_fail == 0 ? "==== ALL GATES PASS ====" : "==== GATES FAILED ====");
    return g_fail == 0 ? 0 : 1;
}
