# release-csharp.ps1 — build + package + publish the C#/WPF gadgets to GitHub Releases.
#
# Two packaging modes:
#   * default (framework-dependent SINGLE-FILE): one exe per gadget (zip contains
#     ONLY <Name>.exe). The target machine must have the .NET 8 Desktop Runtime
#     installed. (r52: was a loose publish with exe + GadgetCore.dll + json.)
#   * -SelfContained: PublishSingleFile + SelfContained win-x64 → ONE big exe per
#     gadget with the whole .NET runtime bundled; runs anywhere, no install needed.
#
# Tag format: <gadget>/<yyyyMMdd_HHmm> (matches UpdateService expectations). Self-
# contained tags get a "-sc" suffix so they never collide with framework builds.
#
# Usage (from repo root):
#   .\release-csharp.ps1 [-Stamp yyyyMMdd_HHmm] [-SelfContained]
param(
    [string]$Stamp = (Get-Date -Format 'yyyyMMdd_HHmm'),
    [switch]$SelfContained,
    [string]$NotesFile = ''
)
$ErrorActionPreference = 'Stop'
$Repo = 'HectorBravo/gadgets'
$Root = $PSScriptRoot

# Optional release notes (markdown) for this stamp's releases.
# Read as UTF-8 explicitly — PS 5.1's Get-Content defaults to ANSI and would
# double-encode any emoji in the notes (round 31 release incident).
$NotesRaw = ''
if ($NotesFile -and (Test-Path $NotesFile)) { $NotesRaw = [System.IO.File]::ReadAllText($NotesFile, [System.Text.Encoding]::UTF8) }

# Split the shared notes file into top-level (## ) sections so each gadget's
# release carries ONLY the Common block + that gadget's own section (Rule 6) —
# not every component's changes pasted into every release.
function Split-Notes([string]$text) {
    $map = [ordered]@{}
    $key = ''; $sb = New-Object System.Text.StringBuilder
    foreach ($line in ($text -split "\r?\n")) {
        if ($line -match '^##\s+(.+?)\s*$') {
            if ($key) { $map[$key] = $sb.ToString().TrimEnd() }
            $key = $matches[1]; $sb = New-Object System.Text.StringBuilder
        }
        if ($key) { [void]$sb.AppendLine($line) }
    }
    if ($key) { $map[$key] = $sb.ToString().TrimEnd() }
    return $map
}
$Sections = if ($NotesRaw) { Split-Notes $NotesRaw } else { $null }

# gadget slug -> assembly name
$Gadgets = [ordered]@{
    'cpu-meter'      = 'CpuMeter'
    'drives-meter'   = 'DrivesMeter'
    'network-meter'  = 'NetworkMeter'
    'digital-clock'  = 'DigitalClock'
    'etihad-flights' = 'EtihadFlights'
}

foreach ($slug in $Gadgets.Keys) {
    $asm = $Gadgets[$slug]
    $proj = Join-Path $Root "src\$asm\$asm.csproj"
    $pubDir = Join-Path $Root "src\$asm\bin\publish$(if ($SelfContained) { '-sc' })"

    # EMBED the release tag as the binary's InformationalVersion so the updater compares
    # version STRINGS (myTag == latestTag) instead of file mtimes — immune to timezone/zip
    # timestamp corruption (gris.vpn banner bug, r52). Line 85 recomputes the identical $tag.
    $tag = "$slug/$Stamp$(if ($SelfContained) { '-sc' })"

    if (Test-Path $pubDir) { Remove-Item -LiteralPath $pubDir -Recurse -Force }

    Write-Host "`n=== Publishing $asm ($slug) stamp=$Stamp $(if ($SelfContained) {'[self-contained single-file]'}) ===" -ForegroundColor Cyan
    if ($SelfContained) {
        dotnet publish $proj -c Release -o $pubDir -r win-x64 --self-contained true `
            -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
            -p:InformationalVersion=$tag -p:IncludeSourceRevisionInInformationalVersion=false --nologo
    } else {
        dotnet publish $proj -c Release -o $pubDir -r win-x64 --self-contained false `
            -p:PublishSingleFile=true `
            -p:InformationalVersion=$tag -p:IncludeSourceRevisionInInformationalVersion=false --nologo
    }
    if ($LASTEXITCODE -ne 0) { throw "publish $asm FAILED" }

    # Stamp the published binary(ies) with the release time (UpdateService compares its own LastWriteTime).
    foreach ($f in @("$pubDir\$asm.dll", "$pubDir\$asm.exe")) {
        if (Test-Path $f) { (Get-Item $f).LastWriteTime = Get-Date }
    }

    # Zip exe + dlls + json only (no .pdb). For single-file this is just the one exe.
    $files = Get-ChildItem $pubDir | Where-Object { $_.Extension.TrimStart('.') -in @('exe','dll','json') }
    $suffix = if ($SelfContained) { '-sc' } else { '' }
    $zip = Join-Path $env:TEMP "$slug-$Stamp$suffix.zip"
    if (Test-Path $zip) { Remove-Item -LiteralPath $zip }
    Compress-Archive -Path $files.FullName -DestinationPath $zip

    $tag = "$slug/$Stamp$(if ($SelfContained) { '-sc' })"
    # Idempotency: skip if this exact tag already exists.
    $prevEa = $ErrorActionPreference; $ErrorActionPreference = 'Continue'
    gh release view $tag --repo $Repo 2>$null | Out-Null
    $exists = $LASTEXITCODE -eq 0
    $ErrorActionPreference = $prevEa
    if ($exists) { Write-Host "[skip] $tag already exists" -ForegroundColor Gray; continue }

    # Rule 6 body = intro + Common section + THIS gadget's own section only.
    # NOTE: Split-Notes stores each section's value WITH its own "## " heading,
    # so the sections are concatenated as-is (do NOT re-prefix the heading).
    $ownSection  = if ($Sections -and $Sections.Contains("$asm changes")) { $Sections["$asm changes"] } else { '' }
    $commonSec   = if ($Sections) { ($Sections.Keys | Where-Object { $_ -like 'Common*' } | Select-Object -First 1) } else { $null }
    $commonBlock = if ($commonSec) { $Sections[$commonSec] } else { '' }
    $buildIntro = if ($SelfContained) {
        "C#/WPF build of the $asm gadget (stamp $Stamp). Self-contained single-file: no .NET install required, runs on any 64-bit Windows. Contents: $asm.exe."
    } else {
        "C#/WPF build of the $asm gadget (stamp $Stamp). Framework-dependent single-file: install the .NET 8 Desktop Runtime to run. Contents: $asm.exe (a single binary)."
    }
    $tail = @($buildIntro, $commonBlock, $ownSection) | Where-Object { $_ } 
    $notes = ($tail -join "`r`n`r`n")
    if (-not $notes) { $notes = "C#/WPF build (stamp $Stamp)." }
    # gh --notes chokes on multiline strings → always pass a per-gadget notes FILE.
    # UTF8Encoding($true): with BOM, matching the encoding of previous release bodies.
    $NotesTmp = Join-Path $env:TEMP "gadgets-release-notes-$Stamp-$slug.md"
    [System.IO.File]::WriteAllText($NotesTmp, $notes, (New-Object System.Text.UTF8Encoding($true)))
    # Idempotent create-or-update so a re-run refreshes the body of an existing tag.
    if ($exists) {
        gh release edit $tag --repo $Repo --notes-file $NotesTmp 2>$null | Out-Null
        if ($LASTEXITCODE -ne 0) { throw "release edit $tag FAILED" }
        Write-Host "[ok] updated body of existing $tag" -ForegroundColor Green
        continue
    }
    gh release create $tag $zip --repo $Repo --title "$asm ($slug) - $Stamp$(if ($SelfContained) { ' [self-contained]' })" --notes-file $NotesTmp
    if ($LASTEXITCODE -ne 0) { throw "release $tag FAILED" }

    Remove-Item -LiteralPath $zip -ErrorAction Ignore
    Write-Host "[ok] published $tag" -ForegroundColor Green
}

Write-Host "`nAll C# gadget releases published for stamp $Stamp." -ForegroundColor Green

