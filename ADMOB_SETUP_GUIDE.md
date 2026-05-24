# AdMob Setup Guide (Safe Fallback Ready)

Current project includes `AdManager` fallback (no external SDK required).

## Current Behavior

- Rewarded ads: simulated async success callback.
- Interstitial ads: simulated cooldown flow.
- No external dependency => no compile break.

## Integrate Real Google Mobile Ads Later

1. Import official Google Mobile Ads Unity plugin.
2. Create `AdMobAdapter` class implementing the same public methods used by `AdManager`:
   - `ShowRewarded(string placement, Action<bool> callback)`
   - `TryShowInterstitial(string placement)`
   - `CanShowInterstitial()`
3. Keep `AdManager` as facade:
   - In development: fallback adapter
   - In production: AdMob adapter
4. Put Ad Unit IDs in a config ScriptableObject or secure build config.
5. Test on real devices (Android/iOS) only.

## Recommended Placements

- Interstitial:
  - after Game Over (respect cooldown)
- Rewarded:
  - Revive
  - Double Reward

## Safety Rules

- Never block gameplay waiting for ad load.
- Always provide fallback path when ad unavailable.
- Do not reward user unless rewarded callback confirms completion.
