$repositoryRoot = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
Set-Location -LiteralPath $repositoryRoot

$solutionPath = Join-Path $repositoryRoot '3902 proj.sln'
$projectPath = Join-Path $repositoryRoot 'RegressionChecks\RegressionChecks.csproj'
$previewPath = Join-Path $repositoryRoot 'Documentation\BossArena-Preview.png'
$previewExisted = Test-Path -LiteralPath $previewPath
$previewBackupPath = Join-Path ([System.IO.Path]::GetTempPath()) ("BossArena-Preview-" + [Guid]::NewGuid().ToString('N') + '.png')
$previewBackedUp = $false
$passed = 0
$failures = @()
$exitCode = 0

# The default run plus every flag handled in Program.cs makes 28 modes.
$modes = @(
    $null
    '--collision-reliability'
    '--crate-colors'
    '--weapon-videos'
    '--hub-entry'
    '--boomerang-crates'
    '--energon'
    '--ammo-crates'
    '--outfits'
    '--boomerang-bounces'
    '--shield-protection'
    '--enemy-room-motion'
    '--boss-enemies'
    '--merge'
    '--checkpoints'
    '--arena-render'
    '--boss-stages'
    '--restart'
    '--eagle'
    '--boss'
    '--selfie'
    '--door-interactions'
    '--audio'
    '--pickups'
    '--crate-drops'
    '--room-progress'
    '--crumbling'
    '--extended'
)

try {
    if ($previewExisted) {
        Copy-Item -LiteralPath $previewPath -Destination $previewBackupPath -ErrorAction Stop
        $previewBackedUp = $true
    }

    Write-Host 'Building the solution in Strict configuration...'
    $buildOutput = @(& dotnet build $solutionPath --configuration Strict 2>&1 | ForEach-Object { "$_" })
    $buildExitCode = $LASTEXITCODE
    foreach ($line in $buildOutput) {
        Write-Host $line
    }

    if ($buildExitCode -ne 0) {
        Write-Host "BUILD FAILED (exit code $buildExitCode). Regression modes were not run."
        $exitCode = $buildExitCode
    }
    else {
        foreach ($mode in $modes) {
            if ($null -eq $mode) {
                $modeName = 'default room checks'
            }
            else {
                $modeName = $mode
            }

            Write-Host "`n=== $modeName ==="
            $runArguments = @('run', '--no-build', '--project', $projectPath, '--configuration', 'Debug')
            if ($null -ne $mode) {
                $runArguments += @('--', $mode)
            }

            $modeOutput = @(& dotnet @runArguments 2>&1 | ForEach-Object { "$_" })
            $modeExitCode = $LASTEXITCODE
            foreach ($line in $modeOutput) {
                Write-Host "  $line"
            }

            if ($modeExitCode -eq 0) {
                Write-Host "PASS: $modeName"
                $passed++
            }
            else {
                Write-Host "FAIL: $modeName (exit code $modeExitCode)"
                $failures += [PSCustomObject]@{
                    Name = $modeName
                    ExitCode = $modeExitCode
                    Output = $modeOutput
                }
            }
        }

        Write-Host "`nRegression summary: $passed passed, $($failures.Count) failed, $($modes.Count) total."
        if ($failures.Count -gt 0) {
            Write-Host 'Failure details:'
            foreach ($failure in $failures) {
                Write-Host "  $($failure.Name) (exit code $($failure.ExitCode))"
                foreach ($line in $failure.Output) {
                    Write-Host "    $line"
                }
            }

            Write-Host 'Overall status: FAILED'
            $exitCode = 1
        }
        else {
            Write-Host 'Overall status: PASSED'
        }
    }
}
finally {
    if ($previewBackedUp) {
        Move-Item -LiteralPath $previewBackupPath -Destination $previewPath -Force -ErrorAction Stop
    }
    elseif (-not $previewExisted -and (Test-Path -LiteralPath $previewPath)) {
        Remove-Item -LiteralPath $previewPath -ErrorAction Stop
    }
}

exit $exitCode
