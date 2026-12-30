using BoomBa.Core;
using BoomBa.Grid;
using BoomBa.Player;
using BoomBa.UI;
using UnityEngine;

namespace BoomBa.Bomb
{
    public class BearTrap : MonoBehaviour
    {
        private UnitStats _owner;
        private Vector2Int _cell;
        private int _baseAtk;
        private SpriteRenderer _sr;
        private bool _triggered;

        public static BearTrap Spawn(UnitStats owner, Vector2Int cell, Sprite trapSprite)
        {
            var grid = GridManager.Instance;
            if (grid == null) return null;

            var go = new GameObject($"BearTrap_{cell.x}_{cell.y}");
            go.transform.position = grid.GridToWorld(cell);

            var trap = go.AddComponent<BearTrap>();
            trap.Initialize(owner, cell, trapSprite);
            return trap;
        }

        private void Initialize(UnitStats owner, Vector2Int cell, Sprite trapSprite)
        {
            _owner = owner;
            _cell = cell;
            _baseAtk = owner != null ? owner.AttackPower : 60;

            _sr = gameObject.AddComponent<SpriteRenderer>();
            _sr.sprite = trapSprite;
            _sr.sortingLayerName = "Items";
            _sr.sortingOrder = 15;
            transform.localScale = new Vector3(0.85f, 0.85f, 1f);

            UpdateVisibility();
        }

        private void Update()
        {
            if (_triggered) return;
            UpdateVisibility();

            var grid = GridManager.Instance;
            if (grid == null) return;

            for (int i = UnitStats.AllUnits.Count - 1; i >= 0; i--)
            {
                UnitStats unit = UnitStats.AllUnits[i];
                if (unit == null || !unit.IsAlive || unit.IsJumping || unit == _owner) continue;
                if (_owner != null && unit.teamId == _owner.teamId) continue;

                Vector2Int unitCell = grid.WorldToGrid(unit.transform.position);
                if (unitCell == _cell)
                {
                    _triggered = true;
                    int rawDmg = Mathf.RoundToInt(_baseAtk * 0.30f);
                    int capDmg = Mathf.Max(1, Mathf.RoundToInt(unit.MaxHp * 0.30f));
                    int finalDmg = Mathf.Clamp(rawDmg, 1, capDmg);

                    AudioManager.Instance?.PlayBearTrap();
                    FloatingText.Spawn(transform.position, "BẪY GẤU!", new Color(1f, 0.45f, 0.1f, 1f));
                    unit.TakeDamage(finalDmg);
                    Destroy(gameObject);
                    return;
                }
            }

            // ORIG_03: BearTrap also triggers on Monsters
            for (int i = BoomBa.Monster.MonsterController.AllMonsters.Count - 1; i >= 0; i--)
            {
                var m = BoomBa.Monster.MonsterController.AllMonsters[i];
                if (m == null || !m.IsAlive) continue;
                Vector2Int mCell = grid.WorldToGrid(m.transform.position);
                if (mCell == _cell)
                {
                    _triggered = true;
                    int rawDmg = Mathf.RoundToInt(_baseAtk * 0.30f);
                    int capDmg = Mathf.Max(1, Mathf.RoundToInt(m.maxHp * 0.30f));
                    int finalDmg = Mathf.Clamp(rawDmg, 1, capDmg);

                    AudioManager.Instance?.PlayBearTrap();
                    FloatingText.Spawn(transform.position, "BẪY GẤU!", new Color(1f, 0.45f, 0.1f, 1f));
                    m.TakeDamage(finalDmg);
                    Destroy(gameObject);
                    return;
                }
            }
        }

        private void UpdateVisibility()
        {
            if (_sr == null) return;
            // Visible to owner's team (team 0 = Player team), or if player has Radar
            bool visible = (_owner != null && _owner.teamId == 0);
            if (!visible)
            {
                for (int i = 0; i < UnitStats.AllUnits.Count; i++)
                {
                    if (UnitStats.AllUnits[i] != null && UnitStats.AllUnits[i].isPlayer && UnitStats.AllUnits[i].HasRadar)
                    {
                        visible = true;
                        break;
                    }
                }
            }
            _sr.enabled = visible;
            _sr.color = new Color(1f, 1f, 1f, _owner != null && _owner.teamId == 0 ? 0.85f : 1f);
        }
    }
}
