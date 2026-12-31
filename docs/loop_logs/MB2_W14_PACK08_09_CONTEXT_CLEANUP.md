# Worker 14 — PACK_08 + PACK_09 Context Cleanup

- `BattleHUD.ReturnToLobby` now clears the War Clan gate, activity, Arena-match, and campaign-stage context before returning to the Lobby. The existing `ReturnToArenaOnLobbyLoad` value is left intact.
- `RoomBossExplorationController` refreshes its local Super/Normal mode from `GameSessionConfig.IsSuperBossMode` when enabled and before applying mode visuals.
- `CampaignPanelController` synchronizes its local mode on enable and refresh; when the mode changes, the selected stage is remapped to the matching Super/Normal campaign range while retaining its slot.
- Validation: `git diff --check` passed. Unity compilation was not run (offline; no Unity MCP).
