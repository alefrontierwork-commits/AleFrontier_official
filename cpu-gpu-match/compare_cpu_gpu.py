import torch

SIZE = 64
RTOL = 1e-9
ATOL = 1e-10

if not torch.cuda.is_available():
    print("GPU_NOT_AVAILABLE")
    raise SystemExit(2)

torch.manual_seed(42)
a = torch.randn(SIZE, SIZE, dtype=torch.float64)
b = torch.randn(SIZE, SIZE, dtype=torch.float64)

cpu = a @ b
gpu = (a.to("cuda") @ b.to("cuda")).cpu()

broken = gpu.clone()
broken[0, 0] += 1.0

exact = torch.equal(gpu, cpu)
match = torch.allclose(gpu, cpu, rtol=RTOL, atol=ATOL)
caught = not torch.allclose(broken, cpu, rtol=RTOL, atol=ATOL)

print("device:", torch.cuda.get_device_name(0))
print("torch:", torch.__version__, "cuda:", torch.version.cuda)
print("exact_match:", exact)
print(f"max_error: {(gpu - cpu).abs().max().item():.2e}")
print("normal_match:", match)
print("error_caught:", caught)

raise SystemExit(0 if match and caught else 1)
