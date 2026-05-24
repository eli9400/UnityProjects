# Monetization Guide

## Current Implementation
Monetization is integrated via safe fallback logic (no third-party SDK required to run).

### Rewarded Flow
- Revive after Game Over
- Double reward option
- Callback-based success/failure

### Interstitial Flow
- Trigger point: Game Over
- Cooldown enforced in `AdManager`

## Economy Hooks
- Coin economy via `SaveManager`
- Mission rewards
- Daily reward streak

## Upgrade Path to Production SDKs
1. Keep `AdManager` public API stable.
2. Plug real ad adapters behind it.
3. Keep fallback adapter available for development and QA.

## UX Rules
- Never block player progression when ad fails.
- Reward only after confirmed rewarded completion.
- Keep interstitial frequency child-safe and non-intrusive.
