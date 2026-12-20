# Prototyping

Greybox Games' main prototyping project: a third-person wave-survival roguelike. Built from the Unity Prototype Template.

## Requirements

- Unity 6 (6000.6.12f1)
- Universal Render Pipeline
- Packages: Input System, ProBuilder, and the Greybox Player Controller (installed from git, see below)

## Getting started

1. Clone the repo.
2. Open the folder with Unity Hub.
3. Open `Assets/_Project/Scenes/Sandbox.unity`.
4. Press Play. Click inside the Game view to lock the cursor.

The first open takes a few minutes while Unity downloads the player package and rebuilds the Library folder.

## Controls

| Input | Action |
|---|---|
| WASD / left stick | Move (relative to the camera) |
| Mouse / right stick | Orbit the camera |
| Space | Jump |
| Left Shift | Sprint |
| Esc | Release the cursor (click to lock it again) |

## Debug hotkeys

| Key | Action |
|---|---|
| R | Reload the scene |
| T | Toggle slow motion |
| K | Knockback the player |
| L | Toggle player control |
| P | Teleport the player to the origin |

The hotkeys live on the `_Debug` object in the sandbox scene.

## Project structure

```
Assets/
  _Project/
    Art/          Grid textures, materials, SG_WorldGrid shader graph
    Prefabs/      Player_Hero and CameraRig_Game (variants of the package prefabs)
    Scenes/       Sandbox.unity
    Scripts/
      Core/
      Debug/      SandboxHotkeys, FpsOverlay, MotorDebugTester
      Editor/     GridTextureGenerator, OpenDefaultScene
      Gameplay/   Game code
    Settings/
```

## Player controller package

The player and camera come from the Greybox Player Controller package:

https://github.com/RobinvanderSchaaf/greybox-playercontroller

It is pinned to a version tag in `Packages/manifest.json`. To update, change the tag and let Unity reimport.

Packages are read-only, so game-specific changes (values, model, animations, extra components) go in the prefab variants in `Assets/_Project/Prefabs`. To change the package itself, remove its line from the manifest, install it from disk (Package Manager > + > Install package from disk), edit, then tag a new version in the package repo and switch the manifest back to the git URL. Never commit a `file:` path.

## Notes

- Domain Reload is disabled for fast Play mode. Statics are not reset between Play sessions, so reset them with `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]`.
- The grid materials use world-space triplanar projection, so every square is 1 m on any surface. To change the grid look, edit `GridTextureGenerator.cs` and run Tools > Proto > Generate Grid Textures.
- Git LFS is not enabled. Enable it before adding large assets: `git lfs install` and `git lfs track "*.fbx" "*.wav" "*.mp3" "*.psd"`.