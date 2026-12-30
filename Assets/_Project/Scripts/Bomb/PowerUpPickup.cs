using BoomBa.Data;
using BoomBa.Grid;
using BoomBa.Player;
using UnityEngine;

namespace BoomBa.Bomb
{
    public class PowerUpPickup : MonoBehaviour
    {
        private PowerUpData _data;
        private Vector2Int _cell;
        private Vector3 _basePos;
        private bool _collected;
        private float _spawnTime;

        public Vector2Int Cell => _cell;
        public bool IsProtectedFromBlast => (Time.time - _spawnTime) < 0.6f;

        public void Initialize(PowerUpData data, Vector2Int cell)
        {
            _data = data;
            _cell = cell;
            _basePos = transform.position;
            _spawnTime = Time.time;

            var sr = GetComponent<SpriteRenderer>();
            if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();
            if (data != null && data.iconSprite != null)
            {
                sr.sprite = data.iconSprite;
            }
            sr.sortingLayerName = "Items";
            sr.sortingOrder = 20;
        }

        public void BurnByExplosion()
        {
            if (_collected) return;
            _collected = true;
            GridManager.Instance?.UnregisterPickup(this);
            Destroy(gameObject);
        }

        private void Update()
        {
            if (_collected) return;

            // Gentle float bobbing
            float bob = Mathf.Sin(Time.time * 4.5f) * 0.08f;
            transform.position = _basePos + new Vector3(0f, bob, 0f);

            // Check pickup collision with any living grounded unit
            for (int i = 0; i < UnitStats.AllUnits.Count; i++)
            {
                UnitStats unit = UnitStats.AllUnits[i];
                if (unit == null || !unit.IsAlive || unit.IsJumping) continue;

                float dist = Vector2.Distance(unit.transform.position, _basePos);
                if (dist <= 0.55f)
                {
                    _collected = true;
                    unit.ApplyPowerUp(_data);
                    GridManager.Instance?.UnregisterPickup(this);
                    Destroy(gameObject);
                    return;
                }
            }
        }
    }
}
