[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Debug',
    [switch]$SkipPck
)

$ErrorActionPreference = 'Stop'
$Root = Split-Path -Parent $MyInvocation.MyCommand.Path

function Write-GodotPck {
    param(
        [Parameter(Mandatory = $true)][string]$OutputPath,
        [Parameter(Mandatory = $true)][string]$SourceRoot,
        [Parameter(Mandatory = $true)][string]$ResPrefix
    )

    $utf8 = [System.Text.UTF8Encoding]::new($false)
    $sourceRootFull = [System.IO.Path]::GetFullPath($SourceRoot)

    $files = Get-ChildItem -Path $sourceRootFull -File -Recurse | Sort-Object FullName
    if ($files.Count -eq 0) {
        throw "No files found under '$SourceRoot' to pack."
    }

    $entries = foreach ($file in $files) {
        $rel = $file.FullName.Substring($sourceRootFull.Length).TrimStart('\', '/')
        $resPath = ($ResPrefix.TrimEnd('/') + '/' + ($rel -replace '\\', '/'))
        [pscustomobject]@{
            ResPath   = $resPath
            LocalPath = $file.FullName
            Bytes     = [System.IO.File]::ReadAllBytes($file.FullName)
        }
    }

    # Godot 4.5 PCK v2 layout:
    #   header: magic(4) + version(4) + major(4) + minor(4) + patch(4)
    #           + flags(4) + file_base(8) + reserved(64) + file_count(4)
    #   directory: path_len(4) + path + offset(8) + size(8) + md5(16) + flags(4)
    #   then the raw file data.
    $headerSize = 100
    foreach ($entry in $entries) {
        $headerSize += 4 + $utf8.GetByteCount($entry.ResPath) + 8 + 8 + 16 + 4
    }

    # file_base points at the start of the data section; directory offsets are
    # relative to it.
    $relativeOffset = 0
    $md5 = [System.Security.Cryptography.MD5]::Create()
    foreach ($entry in $entries) {
        $entry | Add-Member -NotePropertyName Offset -NotePropertyValue $relativeOffset
        $entry | Add-Member -NotePropertyName Md5 -NotePropertyValue ($md5.ComputeHash($entry.Bytes))
        $relativeOffset += $entry.Bytes.Length
    }

    $fs = [System.IO.File]::Create($OutputPath)
    try {
        $bw = [System.IO.BinaryWriter]::new($fs, $utf8, $false)
        try {
            $bw.Write([uint32]0x43504447)   # "GDPC"
            $bw.Write([uint32]2)            # pack format version
            $bw.Write([uint32]4)            # engine major
            $bw.Write([uint32]5)            # engine minor
            $bw.Write([uint32]1)            # engine patch
            $bw.Write([uint32]0)            # pack flags
            $bw.Write([uint64]$headerSize)  # file_base (start of data section)
            $bw.Write([byte[]](New-Object byte[] 64))  # reserved
            $bw.Write([uint32]$entries.Count)

            foreach ($entry in $entries) {
                $pathBytes = $utf8.GetBytes($entry.ResPath)
                $bw.Write([uint32]$pathBytes.Length)
                $bw.Write($pathBytes)
                $bw.Write([uint64]$entry.Offset)
                $bw.Write([uint64]$entry.Bytes.Length)
                $bw.Write($entry.Md5)
                $bw.Write([uint32]0)   # per-file flags
            }

            foreach ($entry in $entries) {
                $bw.Write($entry.Bytes)
            }
        }
        finally {
            $bw.Dispose()
        }
    }
    finally {
        $fs.Dispose()
    }
}

Set-Location $Root

$localProps = Join-Path $Root "local.props"
if (-not (Test-Path $localProps)) {
    throw "Missing local.props. Copy local.props.template to local.props and set Sts2Dir."
}
$sts2Dir = ([xml](Get-Content -LiteralPath $localProps -Raw)).Project.PropertyGroup.Sts2Dir
if ([string]::IsNullOrWhiteSpace($sts2Dir)) {
    throw "Could not read Sts2Dir from local.props."
}

# Steam updates the game independently of the RitsuLib API baseline.
# Check both before dotnet build can copy the mod to the game directory.
$baseline = ([xml](Get-Content -LiteralPath .\Forefinger.csproj -Raw)).Project.PropertyGroup
$game = Get-Content -LiteralPath (Join-Path $sts2Dir 'release_info.json') -Raw | ConvertFrom-Json
$runtimeDir = Join-Path $sts2Dir 'mods\STS2-RitsuLib'
$runtime = Get-Content -LiteralPath (Join-Path $runtimeDir 'mod_manifest.json') -Raw | ConvertFrom-Json
$mod = Get-Content -LiteralPath .\Forefinger.json -Raw | ConvertFrom-Json
$dependency = $mod.dependencies | Where-Object id -eq 'STS2-RitsuLib'
$api = $baseline.Sts2ApiVersion
$apiDir = Join-Path $runtimeDir "compat\$api"
if ($game.version -ne "v$($baseline.Sts2GameVersion)") {
    throw "Installed game $($game.version) differs from the pinned v$($baseline.Sts2GameVersion). See COMPATIBILITY.md."
}
if ($runtime.id -ne 'STS2-RitsuLib' -or $runtime.version -ne $baseline.RitsuLibVersion -or
    $runtime.min_game_version -ne $mod.min_game_version -or
    $dependency.min_version -ne $baseline.RitsuLibVersion -or
    -not (Test-Path -LiteralPath (Join-Path $runtimeDir 'STS2-RitsuLib.dll') -PathType Leaf) -or
    -not (Test-Path -LiteralPath (Join-Path $apiDir 'STS2-RitsuLib.Runtime.dll') -PathType Leaf) -or
    (Get-Content -LiteralPath (Join-Path $apiDir 'compat-target.txt') -Raw).Trim() -ne $api) {
    throw "Expected RitsuLib $($baseline.RitsuLibVersion) for API $api. Check the installed runtime and Forefinger.json."
}
Write-Host "Building Forefinger ($Configuration) for $($game.version), API $api, RitsuLib $($runtime.version)..."
dotnet build .\Forefinger.csproj -c $Configuration -p:RestoreLockedMode=true
if ($LASTEXITCODE -ne 0) {
    throw "dotnet build failed with exit code $LASTEXITCODE."
}
$modOutputDir = Join-Path $sts2Dir "mods\Forefinger"

if (-not $SkipPck) {
    $pckOut = Join-Path $Root "Forefinger.pck"
    Write-Host "Packing localization into $pckOut ..."
    Write-GodotPck -OutputPath $pckOut -SourceRoot (Join-Path $Root "resources\Forefinger") -ResPrefix "res://Forefinger"
    Write-Host "PCK packed: $((Get-Item $pckOut).Length) bytes."

    New-Item -ItemType Directory -Force -Path $modOutputDir | Out-Null
    Copy-Item -Path $pckOut -Destination (Join-Path $modOutputDir "Forefinger.pck") -Force
    Write-Host "Deployed PCK to $modOutputDir."
}

Write-Host "Done."
