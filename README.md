# Unity Prototype Template

Reusable Unity 6 sandbox for fast gameplay prototyping. Open it, drop in your own controller, and test against ready-made reference geometry.

## Features

- **URP** project with fast Play mode (Domain Reload and Scene Reload disabled)
- **ProBuilder sandbox scene** with a 100 x 100 m floor, ramp, stairs, platforms, wall, and 1 m reference cubes
- **World-space grid materials** (Shader Graph, triplanar): every square is exactly 1 m on any surface
- **Debug tools**: scene reload, slow motion, and an FPS / time scale overlay
- **Editor tool** to regenerate the grid textures

## Requirements

- Unity 6 (6000.x) with the Universal 3D (URP) template
- Packages: Input System, ProBuilder
- Optional: VS Code with the Unity extension and C# Dev Kit

## Getting started

1. Click **Use this template** on GitHub, or clone the repo.
2. Open the folder with Unity Hub.
3. Open `Assets/_Project/Scenes/Sandbox.unity`.
4. Press Play.

## Project structure

```
Assets/
  _Project/
    Art/            Grid textures, materials, SG_WorldGrid shader graph
    Prefabs/        Reusable reference geometry
    Scenes/         Sandbox.unity
    Scripts/
      Core/
      Debug/        SandboxHotkeys, FpsOverlay
      Editor/       GridTextureGenerator
      Gameplay/     Your prototype code goes here
    Settings/
```

## Debug hotkeys

| Key | Action |
|---|---|
| R | Reload the scene |
| T | Toggle slow motion |
| Esc | Unlock the cursor |

Add `SandboxHotkeys` and `FpsOverlay` to a `_Debug` GameObject in your scene.

## Grid materials

Materials use `SG_WorldGrid` with triplanar projection, so tiling is independent of mesh size.

To change line color or thickness:

1. Edit the values in `Scripts/Editor/GridTextureGenerator.cs`.
2. Run **Tools > Proto > Generate Grid Textures**.

The materials keep their texture references; no reassignment is needed.

## Notes

- Domain Reload is disabled for fast iteration. Statics are not reset between Play sessions, so reset them with `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]`.
- Keep third-party assets outside `_Project`.
- Large binary assets are tracked with Git LFS (`png`, `psd`, `fbx`, `wav`, `mp3`, `exr`).

## Starting a new prototype

1. Use this repo as a template.
2. Put your code in `Scripts/Gameplay/`.
3. Test against the reference geometry in the Sandbox scene.
