# Installation Guide

## Requirements
- Unity Hub
- Unity Editor `6000.3.x` (Unity 6.3 LTS line)
- Git (optional for source control)

## Steps
1. Clone repository:
   - `git clone https://github.com/eli9400/UnityProjects.git`
2. Open Unity Hub > Add project > select `MobileRunnerGame` folder.
3. Ensure Unity version is `6000.3.x`.
4. Open scene: `Assets/_Game/Scenes/GameScene.unity`.
5. Press Play and verify Main Menu appears.

## First-Run Notes
- Project auto-builds runtime systems if missing scene wiring.
- Ads/analytics use fallback implementations by default.
- Audio is safe/silent unless clips are assigned.

## If Project Does Not Compile
1. Close Unity.
2. Delete `Library/` folder.
3. Reopen project in Unity.
4. Let packages reimport.
