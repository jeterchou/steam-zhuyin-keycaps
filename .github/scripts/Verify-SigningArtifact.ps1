param(
    [Parameter(Mandatory)][string]$Path,
    [Parameter(Mandatory)][string]$Version,
    [Parameter(Mandatory)][ValidateSet('Unsigned','Signed')][string]$State,
    [string]$SignerSubject
)

$ErrorActionPreference = 'Stop'
if ($Version -cnotmatch '^[0-9]+\.[0-9]+\.[0-9]+(?:-beta)?$') {
    throw 'Expected a version such as 0.2.2-beta.'
}
$exe = Get-Item -LiteralPath $Path
$metadata = $exe.VersionInfo
if ($metadata.ProductName -cne 'Steam Zhuyin Keycaps' -or $metadata.ProductVersion -cne $Version) {
    throw "Unexpected product metadata: $($metadata.ProductName) / $($metadata.ProductVersion)"
}
$expectedFileVersion = ($Version -replace '-beta$', '') + '.0'
if ($metadata.FileVersion -cne $expectedFileVersion) {
    throw "Unexpected file version: $($metadata.FileVersion)"
}
$signature = Get-AuthenticodeSignature -LiteralPath $exe.FullName
if ($State -eq 'Unsigned') {
    if ($signature.Status -ne 'NotSigned') { throw "Expected an unsigned build: $($signature.Status)" }
} else {
    if (!$SignerSubject -or $signature.Status -ne 'Valid' -or
        $signature.SignerCertificate.Subject -cne $SignerSubject -or !$signature.TimeStamperCertificate) {
        throw 'The signed output lacks a valid, timestamped Authenticode signature from the configured publisher.'
    }
}
Write-Output "Verified $State $($metadata.ProductName) $Version"
