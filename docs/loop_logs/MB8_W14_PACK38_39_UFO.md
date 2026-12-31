# MB8 W14 — PACK_38 + PACK_39 (M3-02, M3-03)

- Added per-UFO HP/ATK bonus point storage using `BoomBa_UfoHpPts_{ufoId}` and `BoomBa_UfoAtkPts_{ufoId}`, bounded by `MaxUfoStatPoints = 200000` with positive-only saturating increments.
- Included the selected, owned UFO's bonus points in total HP/ATK while retaining its existing level-based bonuses.
- Separated purchase from equip: buying now only marks ownership; selecting an owned UFO remains the explicit equip action.
- Updated UFO cards and the UFO popup to display base/level stats plus per-UFO bonus points.
- Validation: source reviewed offline; Unity/MCP was not used.
