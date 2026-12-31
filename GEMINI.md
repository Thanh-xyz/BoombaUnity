---
description: Mandatory visual verification, APK ground-truth layout parity, offline scope, and Unity/Spine safety rules for the BoomBa Unity project.
---

# BoomBa Project Guardrails

## 1. Mandatory Visual Verification Gate (UI / Scene / Prefab)
- Never sign off on a UI, Scene, or Prefab change using only compile status, EditMode tests, or `activeSelf`/boolean probes.
- After every UI or Scene edit, enter Unity Play Mode via `unityMCP`, capture a real screenshot of the affected screen, and **visually inspect the image** (`read_file`) to verify:
  - No overlapping buttons, clipped labels, or leftover background frames.
  - No duplicate child icons (`MenuIcon`, placeholder boxes) stacked over primary sprites.
  - Correct layering/sibling order and aspect fit across the full screen.

## 2. APK Ground Truth Before Coding
- Before placing UI coordinates (`anchoredPosition`, `sizeDelta`, anchors, sibling order) or styling a screen, inspect the original APK `.unity` / `.prefab` hierarchy and `.cs` scripts on disk — never guess offsets by hand.
- Always skin UI with authentic original APK sprites (never ship flat-color placeholder boxes when original sprites exist in the APK or `Assets/BoomBaAssets/UI_Original/`).
- In Lobby, Equip, and Room screens, Hero stands on feet (riding Pet is BattleScene-only); when UFO is equipped in Room, UFO sits **under** Hero's feet with Bomb on the left, Hero center, Pet on the right, and name/rank/level bar underneath.

## 3. Offline Scope & Dev Toggles
- Keep development strictly **Offline / Local** — do not add online networking, backend, or account systems unless explicitly requested.
- Keep dev convenience flags (e.g., `EquipPanelController.UnlockAllForTesting`) **default `false`** for authentic APK parity, exposed only via dedicated Editor dev menus (`Tools/BoomBa Dev/...`).

## 4. Unity & Spine Runtime Safety
- Before calling `Initialize(true)` after swapping a `SkeletonDataAsset` on `SkeletonAnimation` or `SkeletonGraphic`, always clear `AnimationName = null` / `startingAnimation = null`, then pick an animation verified via `FindAnimation(...)`.
- Never use C# `??` on `UnityEngine.Object` (`GetComponent<T>() ?? AddComponent<T>()`); always use explicit `if (x == null)` checks.
- Verify real Unity recompilation (`refresh_unity` with `compile: "request"`) and check `read_console` + `run_tests` before committing.
