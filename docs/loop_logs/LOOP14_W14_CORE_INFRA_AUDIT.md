# Worker 14 — Core Infra Audit

Offline audit of the four requested files. Findings below are concrete runtime defects.

## P1

- `Assets/_Project/Scripts/Core/PlayerEconomy.cs:209-223` — `UserExp + amount` and the repeated level-up loop can overflow `int`; at extreme values the sum becomes negative and progression state is corrupted. The level increments are also unbounded. `NormalizeUserLevel` at lines 65-80 has the same unbounded loop/increment exposure for extreme saved values.
- `Assets/_Project/Scripts/Core/PlayerEconomy.cs:170-179, 253-257, 274-278` — resource additions are not saturating. Gold, gem, stamina, and sweep-ticket additions can overflow before the setter clamps; positive additions can therefore produce negative or unexpectedly small balances (Gold/Gem then clamp the wrapped value to zero).

## P2

- `Assets/_Project/Scripts/Core/AudioManager.cs:87-106` — when `themeName` is `ice` but `iceBattleBgm` is null, selection falls through to a grass clip or `battleBgm`, playing the wrong theme. If the selected clip is null, an existing BGM is left playing rather than being cleared, so theme changes can retain stale audio.
- `Assets/_Project/Scripts/Core/AudioManager.cs:117-127` — `ToggleSfx()` persists the preference but does not mute/stop the SFX source; an already-playing one-shot continues after SFX is disabled. `PlaySfx` only blocks subsequent calls.
- `Assets/_Project/Scripts/UI/SceneLoadingOverlay.cs:256-280` — if `LoadSceneAsync(sceneName)` returns null (invalid/unavailable scene), the loop treats loading as complete after the minimum display time, hides the overlay, and resets `_isLoading` without reporting failure. The requested transition silently does not happen.
- `Assets/_Project/Scripts/UI/LoginSceneController.cs:134-146` — offline character creation accepts any non-empty, unbounded input and stores it directly as `PlayerName`; no length or control-character validation is applied, allowing oversized or malformed names to propagate to the lobby/UI.
