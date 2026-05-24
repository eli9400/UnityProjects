# MobileRunnerGame (Unity 6.3 LTS)

MobileRunnerGame is a colorful 2.5D endless runner for kids ages 6-10.

## Core Features
- Endless auto-run loop with dynamic speed ramp
- 3-lane movement (keyboard + touch)
- Jump and slide gestures
- Procedural road segments, obstacles, and coins
- Score by distance + combo bonus from coin chains
- Pause, Game Over, Revive, Restart
- XP/Level progression + skin unlocks
- Daily rewards + reward/ads fallback flow
- Full runtime UI with TextMeshPro (Main Menu, HUD, Pause, Game Over, Rewards, Settings, Skins)

## How To Run
1. Open project in Unity `6000.3.x` (Unity 6.3 LTS stream).
2. Open scene: `Assets/_Game/Scenes/GameScene.unity`.
3. Press Play.
4. Click **Play** in Main Menu.

## Controls
### Desktop
- `A` / `Left Arrow`: lane left
- `D` / `Right Arrow`: lane right
- `Space` / `W` / `Up Arrow`: jump
- `S` / `Down Arrow`: slide
- Pause button in HUD

### Mobile
- Touch left side: move to left lane
- Touch right side: move to right lane
- Swipe up: jump
- Swipe down: slide
- Swipe left/right: lane change

## Main Runtime Systems
- `GameManager`: states, score, distance, combo, run flow
- `PlayerController`: lane movement, jump, slide, touch+keyboard input
- `SpawnManager`: procedural world + difficulty coupling
- `PoolManager`: pooled segments/obstacles/coins/props
- `UIManager`: full connected UI with menu flows
- `SaveManager`: PlayerPrefs persistence
- `ProgressionManager`: XP/Level
- `SkinManager`: unlock/select/apply skins
- `DailyRewardManager`: reward streak logic
- `MissionManager`: session mission rewards
- `AdManager` (fallback): rewarded/interstitial simulation
- `AnalyticsManager` (fallback): event logging
- `AudioManager`: safe audio hooks (silent by default if no clips)

## Test Checklist
- Start game from menu
- Verify lane switch/jump/slide
- Collect coins and check console + HUD
- Hit obstacle and verify Game Over
- Use Restart and Revive
- Pause/Resume
- Claim Daily Reward
- Change Skin and verify player color

## Documentation Index
- [INSTALLATION_GUIDE.md](./INSTALLATION_GUIDE.md)
- [UNITY_SETUP_GUIDE.md](./UNITY_SETUP_GUIDE.md)
- [ADMOB_SETUP_GUIDE.md](./ADMOB_SETUP_GUIDE.md)
- [FIREBASE_SETUP_GUIDE.md](./FIREBASE_SETUP_GUIDE.md)
- [ANDROID_BUILD_GUIDE.md](./ANDROID_BUILD_GUIDE.md)
- [IOS_BUILD_GUIDE.md](./IOS_BUILD_GUIDE.md)
- [GOOGLE_PLAY_PUBLISHING_GUIDE.md](./GOOGLE_PLAY_PUBLISHING_GUIDE.md)
- [APP_STORE_PUBLISHING_GUIDE.md](./APP_STORE_PUBLISHING_GUIDE.md)
- [PROJECT_ARCHITECTURE.md](./PROJECT_ARCHITECTURE.md)
- [MONETIZATION_GUIDE.md](./MONETIZATION_GUIDE.md)
- [OPTIMIZATION_GUIDE.md](./OPTIMIZATION_GUIDE.md)
- [MARKETING_IDEAS.md](./MARKETING_IDEAS.md)
