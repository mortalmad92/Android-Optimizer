# Changelog

## 3.0.0

- Added a dashboard with battery, storage, memory, thermal and connection checks.
- Added per-device package version tracking and retained the 2.3 parser for ART output without a primary-abi marker.
- Added USB and wireless connection tools, verified ADB downloads, local history, charts, and manual GitHub release checks.
- Added optional game mode, private DNS and limited app-state controls with confirmation and saved settings.
- Added Ukrainian and English interfaces, light and dark themes, and a portable build.

### Limits

- Successful compilation commands can leave the ART mode unchanged. No speed or FPS increase is guaranteed.
- Some devices expose only part of their battery and game data. UI frame counts may exclude game rendering.
- Restoring saved settings requires the same device and firmware build. Snapshots cannot restore app data or compiled code.
- Read-only diagnostics were exercised on a Redmi Note 14 Pro 4G. Settings changes and recovery were tested against simulated device responses.
