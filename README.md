# Eta Helix

Eta Helix is a 2D platformer game owned and published by **Eta Helix**.

## Languages & Technologies Used

- **C#** (`91` scripts) — Core game logic, UI, save system, and Unity Editor tooling
- **HLSL / Unity ShaderLab** (`.shader`) — Custom rendering shaders
- **PowerShell** (`.ps1`) — Microsoft Store MSIX packaging script (`MicrosoftStore/Build-MSIX.ps1`)
- **XML** (`.xml`) — Microsoft Store app manifest (`MicrosoftStore/AppxManifest.xml`)
- **YAML** (`.yml`) — GitHub Actions CI/CD build workflow (`.github/workflows/build-windows.yml`)
- **JSON** (`.json`) — Unity package manifests and project settings
- **Engine**: Unity **6000.2.6f2 (Unity 6)**

## Requirements

- [Unity Game Engine](https://unity3d.com) version **6000.2.6f2 (Unity 6)**
- Windows 10/11 SDK (for Microsoft Store `.msix` packaging)

## Getting Started

1. Open the project in Unity **6000.2.6f2**.
2. In the Unity top menu, run **Eta Helix > Apply Branding & Store Settings** to ensure PlayerSettings and scene metadata are set to **Eta Helix**.
3. Build for Windows (`x64`) into `Build/Windows` (or UWP for `.msixupload`).
4. Run `MicrosoftStore\Build-MSIX.ps1` to generate `EtaHelix.msix` for Microsoft Partner Center.

## License

MIT @ Eta Helix
