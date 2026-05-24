# Android Build Guide

## Prerequisites
- Unity Android Build Support module
- Android SDK + NDK + OpenJDK via Unity Hub

## Player Settings
1. `Edit > Project Settings > Player > Android`
2. Set:
   - Package Name: `com.yourcompany.mobilerunnergame`
   - Version + Bundle Version Code
   - Scripting Backend: IL2CPP
   - Target Architectures: ARM64 (and ARMv7 if needed)
3. `Other Settings`:
   - API level per store requirement

## Build Steps
1. `File > Build Settings`
2. Platform: Android > Switch Platform
3. Add `Assets/_Game/Scenes/GameScene.unity`
4. Choose:
   - Build APK (internal test)
   - Build App Bundle (Google Play)
5. Build and run on physical device.

## Performance Sanity
- Verify stable ~60 FPS on target mid devices.
- Check no GC spikes during run loop.
- Verify pause/resume/restart behaviors.
