using System.Collections.Generic;
using UnityEngine;

namespace DomDomNo
{
    // AI: biết trước lúc nào ô nào sẽ cháy (kể cả nổ dây chuyền) và chỉ đặt lọ khi còn đường thoát.
    public class Bot
    {
        private const float Safe = float.PositiveInfinity;
        private const float Margin = 0.2f;

        private readonly int _me;
        private readonly float _bombDelay;
        private float _cooldown = 1.5f;
        private Vector2Int? _next;
        private float _rest;      // đứng yên thì không cần tính lại kế hoạch mỗi khung hình

        public Bot(int unitIndex, float bombDelay)
        {
            _me = unitIndex;
            _bombDelay = bombDelay;
        }

        public UnitInput Think(Match m, float dt)
        {
            var input = new UnitInput();
            var u = m.Units[_me];
            _cooldown -= dt;
            _rest -= dt;
            if (!u.Alive || u.Hopping) return input;

            // Đang đi giữa hai ô thì đi nốt, trừ khi ô đích vừa bị chặn.
            if (_next.HasValue)
            {
                var to = _next.Value;
                bool arrived = Vector2.Distance(u.Pos, to) <= Mathf.Max(0.02f, u.Speed * dt * 0.6f);
                if (!arrived && m.CanEnter(to, u)) return Toward(u, to, dt);
                _next = null;
            }

            var here = u.Cell;
            var danger = DangerMap(m, null);

            if (danger[here.x, here.y] < Safe)
            {
                var escape = Search(m, u, here, danger, c => danger[c.x, c.y] == Safe, true);
                if (!escape.HasValue) escape = LatestDanger(m, u, danger);
                return Go(u, escape, dt);
            }

            if (_rest > 0f) return input;
            var foe = m.Units[1 - _me].Cell;
            bool hasJar = m.BombsOwned(_me) < u.Jars;
            bool goodHere = hasJar && m.BombAt(here) == null && CanBombFrom(m, u, here, foe);
            if (goodHere && _cooldown <= 0f)
            {
                _cooldown = _bombDelay;
                input.Bomb = true;
                return input;
            }

            var goal = Search(m, u, here, danger, c => m.Items[c.x, c.y] != ItemKind.None, false);
            if (!goal.HasValue)
            {
                if (goodHere) { _rest = Mathf.Min(0.15f, _cooldown); return input; } // chỗ tốt rồi, đứng chờ hồi
                goal = (hasJar ? Search(m, u, here, danger, c => c != here && CanBombFrom(m, u, c, foe), false) : null)
                       ?? Closest(m, u, danger, foe);
            }
            var move = Go(u, goal, dt);
            if (move.Move == Vector2Int.zero) _rest = 0.15f;
            return move;
        }

        // Đặt ở ô c có đáng không, và đặt xong còn đường chạy không.
        private bool CanBombFrom(Match m, Unit u, Vector2Int c, Vector2Int foe)
        {
            if (m.OnFire(c) || !WorthBombing(m, c, u.Range, foe)) return false;
            var planned = new Bomb { Cell = c, Fuse = Match.FuseTime, Range = u.Range, Owner = _me };
            var after = DangerMap(m, planned);
            return Search(m, u, c, after, n => after[n.x, n.y] == Safe, true).HasValue;
        }

        private UnitInput Go(Unit u, Vector2Int? step, float dt)
        {
            if (!step.HasValue || step.Value == u.Cell && Vector2.Distance(u.Pos, u.Cell) < 0.02f) return default;
            _next = step;
            return Toward(u, step.Value, dt);
        }

        private static UnitInput Toward(Unit u, Vector2Int to, float dt)
        {
            Vector2 d = (Vector2)to - u.Pos;
            var move = Mathf.Abs(d.x) > Mathf.Abs(d.y)
                ? new Vector2Int(d.x > 0 ? 1 : -1, 0)
                : new Vector2Int(0, d.y > 0 ? 1 : -1);
            return new UnitInput { Move = move };
        }

        private static bool WorthBombing(Match m, Vector2Int at, int range, Vector2Int foe)
        {
            foreach (var dir in Match.Dirs)
            {
                for (int step = 1; step <= range; step++)
                {
                    var c = at + dir * step;
                    var cell = m.At(c);
                    if (cell == Cell.Rock) break;
                    if (cell == Cell.Crate) return true;
                    if (c == foe) return true;
                    if (m.BombAt(c) != null) break;
                }
            }
            return at == foe;
        }

        // Với mỗi ô: còn bao nhiêu giây nữa thì có lửa (Safe = không lọ nào chạm tới).
        public static float[,] DangerMap(Match m, Bomb extra)
        {
            var bombs = new List<Bomb>(m.Bombs);
            if (extra != null) bombs.Add(extra);
            var fuse = new float[bombs.Count];
            var cells = new List<Vector2Int>[bombs.Count];
            for (int i = 0; i < bombs.Count; i++)
            {
                fuse[i] = bombs[i].Fuse;
                cells[i] = BlastCells(m, bombs, bombs[i]);
            }

            bool changed = true;
            while (changed)
            {
                changed = false;
                for (int i = 0; i < bombs.Count; i++)
                    for (int j = 0; j < bombs.Count; j++)
                        if (fuse[j] > fuse[i] && cells[i].Contains(bombs[j].Cell))
                        {
                            fuse[j] = fuse[i];
                            changed = true;
                        }
            }

            var map = new float[Match.Width, Match.Height];
            for (int x = 0; x < Match.Width; x++)
                for (int y = 0; y < Match.Height; y++)
                    map[x, y] = Safe;
            for (int i = 0; i < bombs.Count; i++)
                foreach (var c in cells[i])
                    map[c.x, c.y] = Mathf.Min(map[c.x, c.y], fuse[i]);
            foreach (var f in m.Fires)
                map[f.Cell.x, f.Cell.y] = 0f;
            return map;
        }

        private static List<Vector2Int> BlastCells(Match m, List<Bomb> bombs, Bomb bomb)
        {
            var result = new List<Vector2Int> { bomb.Cell };
            foreach (var dir in Match.Dirs)
            {
                for (int step = 1; step <= bomb.Range; step++)
                {
                    var c = bomb.Cell + dir * step;
                    var cell = m.At(c);
                    if (cell == Cell.Rock) break;
                    result.Add(c);
                    if (cell == Cell.Crate || bombs.Exists(b => b.Cell == c)) break;
                }
            }
            return result;
        }

        // BFS; trả về ô kế tiếp trên đường ngắn nhất tới ô thoả goal.
        // escaping = được đi qua ô sắp cháy nếu kịp ra trước khi nổ.
        private static Vector2Int? Search(Match m, Unit u, Vector2Int start, float[,] danger,
            System.Predicate<Vector2Int> goal, bool escaping)
        {
            var first = new Dictionary<Vector2Int, Vector2Int> { { start, start } };
            var queue = new Queue<(Vector2Int cell, int depth)>();
            queue.Enqueue((start, 0));
            float perCell = 1f / u.Speed;

            while (queue.Count > 0)
            {
                var (cell, depth) = queue.Dequeue();
                if (goal(cell) && (cell != start || !escaping)) return first[cell];

                foreach (var dir in Match.Dirs)
                {
                    var n = cell + dir;
                    if (first.ContainsKey(n) || m.At(n) != Cell.Floor || m.BombAt(n) != null) continue;
                    float at = danger[n.x, n.y];
                    if (at < Safe)
                    {
                        float leaveBy = (depth + 1) * perCell + perCell * 0.5f + Margin;
                        if (!escaping || at <= leaveBy) continue;
                    }
                    first[n] = cell == start ? n : first[cell];
                    queue.Enqueue((n, depth + 1));
                }
            }
            return null;
        }

        private static Vector2Int? Closest(Match m, Unit u, float[,] danger, Vector2Int foe)
        {
            int best = int.MaxValue;
            var target = u.Cell;
            Search(m, u, u.Cell, danger, c =>
            {
                int d = Mathf.Abs(c.x - foe.x) + Mathf.Abs(c.y - foe.y);
                if (d < best) { best = d; target = c; }
                return false;
            }, false);
            return target == u.Cell ? (Vector2Int?)u.Cell : Search(m, u, u.Cell, danger, c => c == target, false);
        }

        // Hết đường an toàn: lùi về ô cháy muộn nhất quanh mình.
        private static Vector2Int? LatestDanger(Match m, Unit u, float[,] danger)
        {
            var best = u.Cell;
            foreach (var dir in Match.Dirs)
            {
                var n = u.Cell + dir;
                if (m.CanEnter(n, u) && danger[n.x, n.y] > danger[best.x, best.y]) best = n;
            }
            return best;
        }
    }
}
