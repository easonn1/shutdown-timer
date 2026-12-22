$ErrorActionPreference = 'Stop'
$cli = Join-Path $PSScriptRoot '..\ShutdownTimer-CLI.exe'
foreach ($case in @('30','--cancel','1','5256000','0','-1','5256001','1.5','30 60','--cancel 30','--invalid')) {
    $tokens = $case.Split(' ')
    $output = & $cli --dry-run --en @tokens 2>$null
    $expected = switch ($case) {
        '30' { '/s /t 1800' }
        '1' { '/s /t 60' }
        '5256000' { '/s /t 315360000' }
        '--cancel' { '/a' }
        default { '' }
    }
    if ($expected) {
        if ($LASTEXITCODE -ne 0 -or "$output" -notlike "*$expected") { throw $case }
    } elseif ($LASTEXITCODE -ne 2) { throw $case }
}
'CLI: 11 passed'
