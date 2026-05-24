# Firebase Setup Guide (Safe Fallback Ready)

Current project includes `AnalyticsManager` fallback logger.

## Current Behavior
- Analytics events are logged to console.
- No Firebase SDK dependency => no compile risk.

## Integrate Real Firebase Later
1. Import Firebase Unity SDK packages:
   - Firebase Analytics
   - (Optional) Crashlytics, Remote Config
2. Add `google-services.json` (Android) and `GoogleService-Info.plist` (iOS).
3. Create `FirebaseAnalyticsAdapter` with same event surface as `AnalyticsManager`.
4. Keep existing `AnalyticsManager` facade and route to adapter.
5. Add startup init check and fallback to local logger if init fails.

## Suggested Events
- `run_start`
- `game_over` with reason/score
- `coin_collect` with combo
- `revive_used`
- `daily_claim`
- `mission_complete`
- `skin_selected`

## Validation
- Use Firebase DebugView on device.
- Verify event volume and parameters.
- Ensure no PII in events.
