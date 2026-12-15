# lossless-scaling

Compact **C# (.NET 8)** frame-pacing calculator and preset profile collection for **Lossless Scaling**—balancing **LSFG** adaptive multipliers (`2x`, `3x`, `4x`, dynamic target Hz), **LS1** spatial upscaling, **DXGI/WGC** borderless window capture queues, and **lsfg-vk** Linux/SteamOS Vulkan layer settings.

<p align="center">
<img width="184" height="184" alt="images1" src="https://github.com/user-attachments/assets/a5a5ed7d-ff29-4f0c-9396-346e301a557e" />
<img width="565" height="353" alt="images2" src="https://github.com/user-attachments/assets/6f84f46a-106b-4396-b393-6f83ac87bad2" />


## Adaptive LSFG Pacing Calculator (C#)

- **Flow-Scale Budgeter (`src/FlowBudget.cs`)** — computes exact frame durations, display refresh divisor (`base = target_hz / mult`), and recommended optical flow-scale (`100%` at 1080p, `75%` at 1440p, `50%` at 4K).
- **Capture & Layer Config (`configs/lsfg_v3_profile.json`)** — stores DXGI duplication defaults, WGC fallback, VRR compatibility flags, and `lsfg-vk` toggles.
<img width="1093" height="660" alt="images3" src="https://github.com/user-attachments/assets/9a94eb4d-1051-4c25-a12a-2863f29e3239" />

```bash
dotnet run --project LosslessPacer.csproj -- --base 60 --target 165 --height 1440
```

<p align="center">
<img width="596" height="335" alt="images4" src="https://github.com/user-attachments/assets/22d1de9d-3b39-4a18-9910-225f69d87690" />


## VRR Target Refresh & lsfg-vk Presets

Keeping rendered base frames locked smoothly inside VRR bounds avoids pacing judder on `144 Hz`, `165 Hz`, and `240 Hz` panels while minimizing UI edge artifacts.

<p align="center">
<img width="1200" height="675" alt="images5" src="https://github.com/user-attachments/assets/9be3fbff-f2a9-4465-a478-55d9218b776d" />
