# Check That CPU and GPU Results Match in PyTorch

Multiply the same matrices on the CPU and an NVIDIA GPU, then check that the results are close enough before you time anything.

## Files

- `compare_cpu_gpu.py`: compares the two results and tests the checker with one deliberate error

## Requirements

- An NVIDIA GPU with its driver
- Python 3.11 or later
- PyTorch with CUDA, from the [install page](https://pytorch.org/get-started/locally/)

Tested on Windows with an RTX 4060 Ti, using PyTorch 2.12.0 and 2.16.0 with CUDA 13.2.

## How to Use

Run these commands in PowerShell from this folder. The second one shows the exit code.

```powershell
python compare_cpu_gpu.py
$LASTEXITCODE
```

Expected output on an RTX 4060 Ti with PyTorch 2.16.0:

```text
device: NVIDIA GeForce RTX 4060 Ti
torch: 2.16.0+cu132 cuda: 13.2
exact_match: False
max_error: 1.07e-14
normal_match: True
error_caught: True
0
```

Your `max_error` may differ. You can ignore a `Failed to initialize NumPy` warning, because this script doesn't use NumPy.

## Exit Codes

| Code | Meaning |
| --- | --- |
| 0 | The results match and the deliberate error was caught |
| 1 | A check failed |
| 2 | PyTorch can't find a GPU |

## Try Different Tolerances

Change `RTOL` and `ATOL` at the top of the script and run it again.

| Tolerance | `normal_match` | `error_caught` | Exit code |
| --- | --- | --- | --- |
| `RTOL = 1e-9`, `ATOL = 1e-10` | True | True | 0 |
| Both 0 | False | True | 1 |
| `RTOL = 1e-9`, `ATOL = 2` | True | False | 1 |

## Scope

This sample checks answers only. It does not measure speed.
