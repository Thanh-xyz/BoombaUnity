# LOOP13 W13 — Battle Core Bug Report

## P2 — Zombie mode incorrectly enters PvP sudden death
- **File:** `Assets/_Project/Scripts/Core/GameManager.cs:286-304`
- **Issue:** The gate is `curCampStage == 0 && curMode != 1`, so `SelectedMode == 3` (Zombie) also starts sudden death at 30 seconds and repeatedly drops sudden-death blocks. This conflicts with the code comment identifying the feature as PvP-only and applies PvP map hazards to Zombie Survival.
- **Impact:** Zombie matches can be altered by unintended falling-block hazards during their final 30 seconds.
