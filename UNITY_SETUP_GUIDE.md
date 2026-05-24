# Unity Setup Guide

## Open Project
1. Launch Unity Hub.
2. Open `MobileRunnerGame`.
3. Use Unity `6000.3.x`.

## Scene
- Main scene: `Assets/_Game/Scenes/GameScene.unity`

## Input System
- Project uses `com.unity.inputsystem`.
- Player supports keyboard + touch.

## TextMeshPro
- UI runtime uses TextMeshPro components.
- If TMP Essentials prompt appears, import essentials once.

## URP
- Project is on URP package.
- Runtime materials are generated using URP shaders:
  - `Universal Render Pipeline/Lit`
  - `Universal Render Pipeline/Unlit`

## Validate Gameplay Loop
1. Play from Main Menu.
2. Move lanes, jump, slide.
3. Collect coins.
4. Hit obstacle for Game Over.
5. Restart and verify loop stability.
