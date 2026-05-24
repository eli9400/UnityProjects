# Google Play Publishing Guide

## Pre-Release
1. Build Android App Bundle (`.aab`).
2. Prepare store assets:
   - App icon
   - Feature graphic
   - Screenshots
   - Privacy policy URL
3. Fill content rating questionnaire.
4. Configure Data Safety form.

## Play Console Flow
1. Create app in Play Console.
2. Upload `.aab` to Internal Testing.
3. Add testers and validate:
   - install
   - session stability
   - ads/reward fallback behavior
4. Promote to Closed/Open test.
5. Launch Production when KPIs are acceptable.

## Suggested Metrics Before Production
- Crash-free users > 99%
- D1 retention baseline
- Ad flow completion and no dead-end UX
