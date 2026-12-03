# STRIKORA online services and Premium integration boundary

This repository currently contains local gameplay and career foundations. The following are the production integration contracts and acceptance criteria; they are not a deployed backend.

## Multiplayer
- Use authoritative server simulation for match clock, score, fouls, possession and match completion.
- Clients send validated player inputs; never accept client-submitted final scores or currency rewards.
- Matchmaking needs region selection, queue cancellation, reconnect grace period, version compatibility and abuse/rate limiting.
- Use server snapshots plus interpolation for remote athletes and client-side prediction only for local movement.
- Disconnects must pause only when policy allows; otherwise apply a documented forfeit/AI takeover rule.
- Required tests: packet loss, latency, reconnect, duplicate commands, host departure, stale game version and server restart.

## Cloud career saves
- Keep the local save as an offline cache.
- Cloud records need account ID, schema version, monotonically increasing revision, server timestamp and integrity validation.
- Resolve conflicts explicitly; never silently overwrite a newer server revision with an older device save.
- Do not store authentication tokens or private keys in PlayerPrefs.

## Premium purchases
- Google Play Billing and Apple StoreKit purchases must be verified by a trusted backend.
- Entitlements are granted only after server verification; support restore, refunds, chargebacks, subscription expiry and account transfer policy.
- Never put store secrets or receipt-verification credentials in Unity client code.
- PremiumEntitlement.cs is a data contract only. No store SDK, backend endpoint, or live payment is connected yet.

## Release acceptance
A feature is complete only after its backend is deployed, integration tests pass, failure paths are handled, and platform/device QA is recorded. Vercel preview deployment is not a Unity multiplayer or native mobile release.
