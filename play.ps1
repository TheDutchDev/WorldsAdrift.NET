<#
.SYNOPSIS
Starts the unmodified Worlds Adrift client and points it at the local server.
.DESCRIPTION
Everything is passed as launch options. No file in the game folder is changed. Steam must be running.
.PARAMETER ShowOptions
Prints the launch options instead of starting the game.
#>
param(
    [string] $GameDir = $(if ($env:WORLDS_ADRIFT_DIR) { $env:WORLDS_ADRIFT_DIR } else {
        "$env:ProgramFiles\Steam\steamapps\content\app_322780\depot_322783" }),
    [uri] $Server = 'http://127.0.0.1:8085',
    [switch] $ShowOptions
)

$ErrorActionPreference = 'Stop'
$steamAppId = '322780'
$address = $Server.GetLeftPart('Authority')

$options = @(
    # The services that used to run at Bossa.
    '--BossaNet.RestServerUrl', $address
    '--BossaNet.DeploymentStatusUrl', "$address/deploymentStatus"
    '--BossaNet.VersionCheckUrl', "$address/checkVersion"
    '--BossaNet.ClientReleaseNotesUrl', "$address/clientReleaseNotes"
    '--BossaNet.GameDBServerUrl', $address
    '--Alliances.ServerUrl', $address
    '--Bootstrap.NtpServer', 'time.windows.com'
    # The SpatialOS game server: connect directly, not through Improbable's cloud.
    '--Improbable.Ip', $Server.Host
    '--Improbable.Port', $Server.Port
    '--Improbable.LinkProtocol', 'Tcp'
    '--Improbable.SendSteamToken', 'false'
    # Services that no longer exist.
    '--Bootstrap.EnableEAC', 'false'
    '--VOIP.Enabled', 'false'
    '--Analytics.Enabled', 'false'
    '--Analytics.DDNAEnabled', 'false'
    '--Analytics.BossaEnabled', 'false'
    # Load islands from the game folder.
    '+projectName', 'worlds_adrift'
    '+assetDatabaseStrategy', 'Local'
    '+localAssetDatabasePath', 'Assets\'
)

if ($ShowOptions) {
    return $options -join ' '
}

$game = Join-Path $GameDir 'UnityClient@Windows.exe'
if (-not (Test-Path -LiteralPath (Join-Path $GameDir 'Assets\unity'))) {
    throw "'$GameDir' is not the game build this server supports. See Requirements in README.md."
}

if (-not (Get-Process -Name steam -ErrorAction SilentlyContinue)) {
    throw 'Start Steam first.'
}

try {
    $null = Invoke-WebRequest -Uri "$address/deploymentStatus" -UseBasicParsing -TimeoutSec 5
}
catch {
    throw "The server does not answer at $address. Start it first: dotnet run --project src\Host"
}

# Tells Steam which game this is, because it is not started from the Steam library. Only applies to this window.
$env:SteamAppId = $steamAppId
$env:SteamGameId = $steamAppId
Start-Process -FilePath $game -ArgumentList $options -WorkingDirectory $GameDir
