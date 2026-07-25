[CmdletBinding()]
param(
    [string]$EnvironmentFile = (Join-Path $PSScriptRoot 'TripleG3.YouVersion\.env')
)

$ErrorActionPreference = 'Stop'

if (-not (Test-Path -LiteralPath $EnvironmentFile -PathType Leaf)) {
    throw "The YouVersion environment file was not found: $EnvironmentFile"
}

$apiKeyLine = Get-Content -LiteralPath $EnvironmentFile |
    ForEach-Object { $_.TrimStart([char]0xFEFF) } |
    Where-Object { $_ -match '^\s*YOUVERSION_API_KEY\s*=' } |
    Select-Object -First 1

if ($null -eq $apiKeyLine) {
    throw 'YOUVERSION_API_KEY was not found in the environment file.'
}

$apiKey = ($apiKeyLine -replace '^\s*YOUVERSION_API_KEY\s*=\s*', '').Trim().Trim('"', "'")
if ([string]::IsNullOrWhiteSpace($apiKey)) {
    throw 'YOUVERSION_API_KEY must not be empty.'
}

$originalApiKey = [Environment]::GetEnvironmentVariable('YOUVERSION_API_KEY', 'Process')
$originalManualRun = [Environment]::GetEnvironmentVariable('RUN_YOUVERSION_INTEGRATION_TESTS', 'Process')

try {
    $env:YOUVERSION_API_KEY = $apiKey
    $env:RUN_YOUVERSION_INTEGRATION_TESTS = 'true'

    & dotnet test (Join-Path $PSScriptRoot 'TripleG3.YouVersion.IntegrationTests\TripleG3.YouVersion.IntegrationTests.csproj') --filter 'Category=ManualIntegration' --verbosity minimal
    $exitCode = $LASTEXITCODE
}
finally {
    [Environment]::SetEnvironmentVariable('YOUVERSION_API_KEY', $originalApiKey, 'Process')
    [Environment]::SetEnvironmentVariable('RUN_YOUVERSION_INTEGRATION_TESTS', $originalManualRun, 'Process')
}

exit $exitCode