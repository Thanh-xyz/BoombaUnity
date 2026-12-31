# PACK_11 (M1-04) — Bình cứu hỏa

- Added a direct, inventory-backed self-rescue path for item `18`, requiring a burning player, gameplay enabled, non-Zombie mode, and an unused match rescue.
- Successful rescue consumes one item from inventory, calls `UnitStats.Rescue()`, plays the fire-extinguisher VFX, shows floating text, and pushes the kill-feed message.
- The HUD bomb button switches to a teal `CỨU HỎA` action while rescue is available, invokes rescue instead of placing a bomb, and restores its captured original label/colors afterward.
- Verification: `git diff --check` passed. Unity compilation was not run (offline; no unityMCP used).
