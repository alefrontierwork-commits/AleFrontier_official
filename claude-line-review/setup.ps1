# Creates a practice Git repository with one deliberate bug in calc.py.
# The bug moves from line 6 (committed version) to line 7 (current file).

$ErrorActionPreference = 'Stop'
$folder = Join-Path $PSScriptRoot 'line-review'

if (-not (Get-Command git -ErrorAction SilentlyContinue)) {
    Write-Host 'Git was not found. Install Git, open a new terminal, and try again.'
    exit 1
}
if (Test-Path -LiteralPath $folder) {
    Write-Host "This folder already exists, so nothing was changed: $folder"
    exit 1
}

New-Item -ItemType Directory -Path $folder | Out-Null
Set-Location -LiteralPath $folder

# 1. Commit the correct version.
@('def subtotal(price, quantity):', '    return price * quantity', '', '', 'def total(a, b):', '    return a + b') | Set-Content calc.py -Encoding ascii
$ErrorActionPreference = 'Continue'
git init --quiet
if ($LASTEXITCODE -ne 0) { exit 1 }
git add calc.py
if ($LASTEXITCODE -ne 0) { exit 1 }
git -c user.name=practice -c user.email=practice@example.com commit --quiet -m "Baseline"
if ($LASTEXITCODE -ne 0) { exit 1 }

# 2. Add a comment on top and change + to -.
@('# Order helpers', 'def subtotal(price, quantity):', '    return price * quantity', '', '', 'def total(a, b):', '    return a - b') | Set-Content calc.py -Encoding ascii

Write-Host "Practice repository created: $folder"
