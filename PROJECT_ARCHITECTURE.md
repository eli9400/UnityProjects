# Project Architecture

## Runtime Overview
The game is assembled from resilient managers + runtime bootstrap so scene wiring errors are minimized.

## Main Layers
1. Core Gameplay
- `GameManager`
- `PlayerController`
- `SpawnManager`
- `PoolManager`

2. Economy + Progression
- `SaveManager`
- `ProgressionManager`
- `SkinManager`
- `DailyRewardManager`
- `MissionManager`

3. Monetization + Telemetry (Fallback-safe)
- `AdManager`
- `AnalyticsManager`

4. Presentation
- `UIManager`
- `AudioManager`
- `CameraFollow`
- `CameraShake`

## State Machine
`GameManager.RunnerState`
- `MainMenu`
- `Playing`
- `Paused`
- `GameOver`

## Data Persistence
`PlayerPrefs` keys via `SaveManager`:
- High Score
- Soft Coins
- Last run summary
- XP / Level
- Selected skin / unlocked skins
- Daily reward timestamps and streak

## Procedural World
- `SpawnManager` creates pooled road segments, obstacles, coins, side props.
- Objects move backward by speed from `GameManager`.
- Difficulty increases as run speed ramps up.

## Input
- Keyboard: lane/jump/slide
- Touch: side-touch lane switch + swipe gestures
- Implemented in `PlayerController` via Input System.

## UI
`UIManager` builds all UI at runtime using Canvas + TextMeshPro:
- Main Menu
- HUD
- Pause
- Game Over
- Rewards
- Settings
- Skins
- Daily Reward
