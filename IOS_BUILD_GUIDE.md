# iOS Build Guide

## Prerequisites
- macOS with Xcode
- Apple Developer account
- Unity iOS Build Support module

## Player Settings
1. `Edit > Project Settings > Player > iOS`
2. Set:
   - Bundle Identifier
   - Version + Build Number
   - Target minimum iOS version
3. Scripting Backend: IL2CPP

## Build Steps
1. Switch platform to iOS in Build Settings.
2. Add `GameScene.unity` in scenes list.
3. Build Xcode project.
4. Open `.xcodeproj` / `.xcworkspace`.
5. Configure signing/capabilities.
6. Run on device and validate gameplay.

## Test Checklist
- Touch lane switch
- Swipe jump/slide
- Pause/Resume
- Game Over / Revive flow
- Daily reward popup and claim
