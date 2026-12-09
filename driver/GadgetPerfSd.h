/*++

    GadgetPerfSd.h — builds the SELF-RELATIVE security descriptor for the
    GadgetPerf device: Everyone gets GENERIC_READ (the APERF/MPERF counters
    are not sensitive; there is no write path in the driver).

    INCIDENT 2026-12-10: the previous hand-rolled blob used the field order
    Owner/Group/Sacl/Dacl/Control with raw byte offsets. The actual
    self-relative SECURITY_DESCRIPTOR layout is
        Revision(1) Sbz1(1) Control(2) Owner(4) Group(4) Dacl(4) Sacl(4)
    so the kernel read a Sacl offset of 0x8000 (past the buffer end) and
    IoCreateDeviceSecure dereferenced a wild pointer → BSOD 0x50.

    This header therefore derives the layout from the DOCUMENTED structures
    only (no raw offsets), and the driver additionally refuses to pass the
    descriptor to IoCreateDeviceSecure unless RtlValidSecurityDescriptor()
    accepts it first (falls back to the default device SD otherwise).

    The same file is compiled by the user-mode validator (SdTest.c), which
    proves the blob parses (ConvertSecurityDescriptor / RtlValidSecurityDescriptor)
    BEFORE the driver is ever loaded.

--*/
#pragma once

/* The 20-byte self-relative security descriptor header (documented layout).
   A private name is used so the identical code compiles under both
   <ntddk.h> and <windows.h>. */
typedef struct _GP_SD_REL_HEADER {
    UCHAR  Revision;          /* SECURITY_DESCRIPTOR_REVISION (1)   */
    UCHAR  Sbz1;
    USHORT Control;           /* SE_SELF_RELATIVE (0x8000)          */
    ULONG  Owner;             /* offset of owner SID               */
    ULONG  Group;             /* offset of group SID               */
    ULONG  Dacl;              /* offset of DACL                    */
    ULONG  Sacl;              /* 0 — no SACL                        */
} GP_SD_REL_HEADER;

/* Whole descriptor: header + one-ACE DACL. The World SID is stored once and
   referenced by Owner, Group and the ACE (SidStart overlaps its first 4
   bytes — that is how ACCESS_ALLOWED_ACE is defined).

     [0..19]   header
     [20..27]  ACL header               (Dacl offset = 20)
     [28..35]  ACE type/flags/size/mask
     [36..47]  World SID S-1-1-0        (Owner/Group offsets = 36)

   AceSize = 4 + 4 + 12 - 4 = 20  (see GP_ACE)
   AclSize = 8 + 20 = 28                                                           */

/* ACCESS_ALLOWED_ACE's exact in-memory layout (AceType/AceFlags/AceSize are
   ACE_HEADER's three fields). A private name is used because the um and km
   winnt.h spell the struct differently (named ACE_HEADER member vs flat
   fields); the BYTES are identical and documented. */
typedef struct _GP_ACE {
    UCHAR  AceType;      /* ACCESS_ALLOWED_ACE_TYPE (0) */
    UCHAR  AceFlags;
    USHORT AceSize;
    ULONG  Mask;         /* ACCESS_MASK                */
    ULONG  SidStart;     /* first 4 bytes of the trustee SID */
} GP_ACE;

#pragma pack(push, 1)
typedef struct _GP_SD_BLOB {
    GP_SD_REL_HEADER   Sd;    /* 20 bytes */
    ACL                Dacl;  /* 8 bytes  */
    GP_ACE             Ace;   /* 12 bytes — SidStart at offset 36 */
    UCHAR              SidTail[8];   /* rest of the 12-byte SID   */
} GP_SD_BLOB;                 /* total 48 bytes */
#pragma pack(pop)

/* Compile-time layout guards: the blob MUST be exactly 48 bytes with the
   SidStart dword at offset 36 (== ACL 8 + GP_ACE 12 + header 20 + tail 8). */
typedef char GP_SD_ASSERT_SIZE[(sizeof(GP_SD_BLOB) == 48) ? 1 : -1];
typedef char GP_SD_ASSERT_SIDSTART[(FIELD_OFFSET(GP_SD_BLOB, Ace) + 8 == 36) ? 1 : -1];

/* World SID S-1-1-0 (12 bytes). */
static const UCHAR g_gpWorldSid[12] = {
    0x01, 0x01,                                       /* rev=1, 1 subauth  */
    0x00, 0x00, 0x00, 0x00, 0x00, 0x00,               /* world authority   */
    0x00, 0x00, 0x00, 0x00                            /* subauth 0         */
};

static __inline void GpBuildWorldReadSd(GP_SD_BLOB* b)
{
    const ULONG sidLen = 12;   /* == RtlLengthSid(g_gpWorldSid) */
    const ULONG aceSize  = (ULONG)(sizeof(GP_ACE) - sizeof(ULONG)) + sidLen; /* 8+12 = 20 */
    const ULONG ownerOff = (ULONG)FIELD_OFFSET(GP_SD_BLOB, Ace) + 8u;  /* SidStart = 36 */

    RtlZeroMemory(b, sizeof(*b));

    b->Sd.Revision = SECURITY_DESCRIPTOR_REVISION;
    b->Sd.Control  = SE_SELF_RELATIVE;
    b->Sd.Owner    = ownerOff;
    b->Sd.Group    = ownerOff;
    b->Sd.Dacl     = (ULONG)FIELD_OFFSET(GP_SD_BLOB, Dacl);   /* 20 */
    b->Sd.Sacl     = 0;

    b->Dacl.AclRevision = ACL_REVISION;
    b->Dacl.Sbz1        = 0;
    b->Dacl.AclSize     = (USHORT)(sizeof(ACL) + aceSize);   /* 8+20 = 28 */
    b->Dacl.AceCount    = 1;

    b->Ace.AceType  = 0;              /* ACCESS_ALLOWED_ACE_TYPE */
    b->Ace.AceFlags = 0;
    b->Ace.AceSize  = (USHORT)aceSize;
    b->Ace.Mask     = 0x80000000;     /* GENERIC_READ */

    /* The SID occupies bytes 36..47: its first four live in Ace.SidStart,
       the remaining eight in SidTail. */
    RtlCopyMemory(&b->Ace.SidStart, g_gpWorldSid, sizeof(ULONG));
    RtlCopyMemory(b->SidTail, ((const UCHAR*)g_gpWorldSid) + sizeof(ULONG), sidLen - sizeof(ULONG));
}