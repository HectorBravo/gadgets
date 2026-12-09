<#
.SYNOPSIS
    Builds, signs (self-signed, test-signing) and installs the GadgetPerf kernel
    driver used by the CpuMeter gadget for true per-core APERF/MPERF clocks.

.DESCRIPTION
    One-time setup (requires an ELEVATED PowerShell):
      1. creates + trusts a self-signed code-signing certificate,
      2. compiles GadgetPerf.c with the VS Build Tools C/C++ compiler and links
         it against the WDK kernel import libraries,
      3. signs the resulting .sys,
      4. enables Windows test-signing mode (bcdedit) and installs the driver as
         an auto-start kernel service named 'GadgetPerf'.
    After running this, REBOOT: the driver only loads under test-signing mode,
    and the CpuMeter gadget picks it up automatically (\\.\GadgetPerf).

    To UNINSTALL later:  sc.exe delete GadgetPerf ; bcdedit /set testsigning off
    then reboot.

.NOTES
    Run from an elevated PowerShell:
      Set-ExecutionPolicy Bypass -Scope Process -Force
      .\Install-GadgetPerf.ps1 [-BuildDir <path>]
#>
[CmdletBinding()]
param(
    [string]$BuildDir = (Join-Path $env:TEMP ('gadgetperf_' + (Get-Date -Format 'yyyyMMdd_HHmmss')))
)

$ErrorActionPreference = 'Stop'
$src = Join-Path $PSScriptRoot 'GadgetPerf.c'
if (-not (Test-Path $src)) { throw "GadgetPerf.c not found next to this script." }

# ── 0. admin check ────────────────────────────────────────────────────────────
$id = [Security.Principal.WindowsIdentity]::GetCurrent()
if (-not (New-Object Security.Principal.WindowsPrincipal($id)).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator))
{ throw 'Run this script from an ELEVATED PowerShell.' }

# ── 1. locate toolchain ───────────────────────────────────────────────────────
$vs = & 'C:\Program Files (x86)\Microsoft Visual Studio\Installer\vswhere.exe' `
    -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 `
    -property installationPath
if (-not $vs) { throw 'VS Build Tools (C++ x64) not found. Install with: winget install Microsoft.VisualStudio.2022.BuildTools --override "--add Microsoft.VisualStudio.Workload.VCTools --quiet"' }
$vcvars = Join-Path $vs 'VC\Auxiliary\Build\vcvars64.bat'
$cl = Get-ChildItem (Join-Path $vs 'VC\Tools\MSVC') -Directory | Sort-Object Name -Descending |
    Select-Object -First 1
$link = Join-Path $cl.FullName 'bin\Hostx64\x64\link.exe'

$kitRoot = 'C:\Program Files (x86)\Windows Kits\10'
$kitVer = (Get-ChildItem (Join-Path $kitRoot 'Include') -Directory |
    Where-Object { Test-Path (Join-Path $_.FullName 'um\Windows.h') } |
    Sort-Object Name -Descending | Select-Object -First 1).Name
if (-not $kitVer) { throw 'Windows SDK not found.' }
$inc = Join-Path $kitRoot "Include\$kitVer"
$lib = Join-Path $kitRoot "Lib\$kitVer\km\x64"
$signtool = Get-ChildItem (Join-Path $kitRoot 'bin') -Directory |
    Where-Object { Test-Path (Join-Path $_.FullName "x64\signtool.exe") } |
    Sort-Object Name -Descending | Select-Object -First 1
$signtool = Join-Path $signtool.FullName 'x64\signtool.exe'

New-Item -ItemType Directory -Path $BuildDir -Force | Out-Null
Copy-Item $src (Join-Path $BuildDir 'GadgetPerf.c') -Force

# ── 2. compile + link ─────────────────────────────────────────────────────────
$env:LIB = $lib
$clCmd = "`"$vcvars`" && cd /d `"$BuildDir`" && cl /c /Zl /Gs /Oxs /W3 GadgetPerf.c " +
         "/I`"$inc\km`" /I`"$inc\km\crt`" /I`"$inc\shared`" /D_AMD64_=1 /DAMD64 /DWINNT=1"
cmd /c $clCmd | Out-Null
if (-not (Test-Path (Join-Path $BuildDir 'GadgetPerf.obj'))) { throw 'Compile failed.' }
if (Test-Path (Join-Path $BuildDir 'GadgetPerf.sys')) { Remove-Item (Join-Path $BuildDir 'GadgetPerf.sys') -Force }
& $link /DRIVER /SUBSYSTEM:NATIVE /ENTRY:DriverEntry /MACHINE:X64 /NODEFAULTLIB `
    "/OUT:$BuildDir\GadgetPerf.sys" (Join-Path $BuildDir 'GadgetPerf.obj') `
    ntoskrnl.lib hal.lib
if (-not (Test-Path (Join-Path $BuildDir 'GadgetPerf.sys'))) { throw 'Link failed.' }

# ── 3. self-signed certificate + sign ────────────────────────────────────────
$cert = Get-ChildItem Cert:\LocalMachine\My |
    Where-Object { $_.Subject -eq 'CN=GadgetPerf Test Signing' -and $_.NotAfter -gt (Get-Date) } |
    Select-Object -First 1
if (-not $cert)
{
    $cert = New-SelfSignedCertificate -Type CodeSigningCert -Subject 'CN=GadgetPerf Test Signing' `
        -CertStoreLocation Cert:\LocalMachine\My -NotAfter (Get-Date).AddYears(5)
    $cer = Join-Path $BuildDir 'gadgets-perf-test.cer'
    Export-Certificate -Cert $cert -FilePath $cer -Type Cert | Out-Null
    certutil -addstore Root $cer | Out-Null
    certutil -addstore TrustedPublisher $cer | Out-Null
}
& $signtool sign /fd SHA256 /sm /sha1 $cert.ThumbPrint (Join-Path $BuildDir 'GadgetPerf.sys') | Out-Null
& $signtool verify /pa (Join-Path $BuildDir 'GadgetPerf.sys') | Out-Null

# ── 4. install: copy, test-signing on, kernel service ────────────────────────
$dst = 'C:\Program Files\GadgetPerf'
New-Item -ItemType Directory -Path $dst -Force | Out-Null
Copy-Item (Join-Path $BuildDir 'GadgetPerf.sys') (Join-Path $dst 'GadgetPerf.sys') -Force

bcdedit /set testsigning on | Out-Null
# start= demand ON PURPOSE (incident 2026-12-10): a kernel driver registered
# with start= auto loads during boot, so any defect in it bricks the machine
# before you can react. demand means it NEVER loads unless you run
# 'sc start GadgetPerf' explicitly — so a reboot is always a clean recovery.
sc.exe create GadgetPerf type= kernel start= demand binPath= "$dst\GadgetPerf.sys" DisplayName= 'Gadget Performance Clocks' | Out-Null
sc.exe description GadgetPerf 'Per-logical-CPU APERF/MPERF counters for the CpuMeter gadget (true effective clock).' | Out-Null

Write-Host ''
Write-Host 'GadgetPerf installed. REBOOT to activate (test-signing mode).' -ForegroundColor Green
Write-Host 'After reboot the CpuMeter gadget reports true per-core clocks automatically.'
Write-Host "Build artifacts: $BuildDir"