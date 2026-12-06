<#
.SYNOPSIS
    Builds an Advent of Code year project in Release and runs the compiled binary.
    Year and day default to today's puzzle.
.EXAMPLE
    ./aoc.ps1                 # today's puzzle
    ./aoc.ps1 test            # today's puzzle, test mode
    ./aoc.ps1 6               # day 6, current AoC year
    ./aoc.ps1 6 test
    ./aoc.ps1 2025 6
    ./aoc.ps1 2025 6 test
#>
param(
    [Parameter(ValueFromRemainingArguments)][string[]]$Arguments
)

$ErrorActionPreference = "Stop"

# Split arguments into the literal "test" token and numbers.
$isTest = $false
$numbers = @()
foreach ($a in $Arguments) {
    if ($a -eq "test")
    {
        $isTest = $true
    }
    elseif ($a -match "^\d+$")
    {
        $numbers += [int]$a
    }
    else
    {
        throw "Unrecognised argument '$a'. Usage: aoc.ps1 [[year] day] [test]"
    }
}
if ($numbers.Count -gt 2)
{
    throw "Too many numbers. Usage: aoc.ps1 [[year] day] [test]"
}

# Use the machine's local time zone for date defaults.
$now = [DateTimeOffset]::Now

switch ($numbers.Count)
{
    2 { $Year = $numbers[0]; $Day = $numbers[1] }
    1 { $Day = $numbers[0] }
}

if (-not $Year)
{
    # Before December, the latest event is last year's.
    $Year = $now.Month -eq 12 ? $now.Year : $now.Year - 1
}
if (-not $Day)
{
    if ($now.Month -ne 12 -or $now.Year -ne $Year)
    {
        throw "No day given and it's not December $Year, so there's no 'today' to default to."
    }
    $Day = $now.Day
}

$yearDir = Join-Path $PSScriptRoot $Year
if (-not (Test-Path $yearDir))
{
    throw "No directory for year $Year at $yearDir"
}

$proj = Get-ChildItem -Path $yearDir -Filter *.csproj -File | Select-Object -First 1
if (-not $proj)
{
    throw "No .csproj found in $yearDir"
}

$outDir = Join-Path $yearDir "bin/aoc-release"

write-host "Building $($proj.Name) for year $Year, day $Day..."
dotnet build $proj.FullName -c Release -o $outDir --nologo -v quiet --no-restore
if ($LASTEXITCODE -ne 0)
{
    throw "Build failed (exit $LASTEXITCODE)"
}

# $exeName = $proj.BaseName + $($IsWindows -or $env:OS -eq "Windows_NT" ? ".exe" : "")
# $exe = Join-Path $outDir $exeName
$dll = Join-Path $outDir ($proj.BaseName + ".dll")
if (-not (Test-Path $dll))
{
    throw "Built binary not found at $dll"
}

$runArgs = @("$Day")
if ($isTest)
{
    $runArgs += "test"
}

write-host "Running $exe with arguments $($runArgs -join ' ')..."
& dotnet $dll @runArgs
exit $LASTEXITCODE