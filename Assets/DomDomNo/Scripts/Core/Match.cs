using System.Collections.Generic;
using UnityEngine;

// Luật chơi thuần logic: không GameObject, không physics, nên chạy giả lập được.
// Toạ độ tính theo ô; số nguyên là tâm ô.
namespace DomDomNo
{
    public enum Cell { Floor, Rock, Crate }
    public enum ItemKind { None, Jar, Spark, Boots, Dew }
    public enum Outcome { None, Win, Lose, Draw }
    public enum EventKind { Place, Boom, CrateBroken, Pickup, Hop, Hurt }

    public struct GameEvent
    {
        public EventKind Kind;
        public Vector2Int Cell;
        public int Unit;
    }

    public struct UnitInput
    {
        public Vector2Int Move;
        public bool Bomb;
        public bool Hop;
    }

    public class Unit
    {
        public int Index;
        public Vector2 Pos;
        public Vector2Int Facing = Vector2Int.down;
        public int Hearts = Match.MaxHearts;
        public int Jars = 1;
        public int Range = 2;
        public float Speed = 3.4f;
        public float Invuln;
        public float HopCooldown;
        public float HopLeft;
        public Vector2 HopFrom, HopTo;
        public bool Moving;

        public bool Alive => Hearts > 0;
        public bool Hopping => HopLeft > 0f;
        public Vector2Int Cell => new Vector2Int(Mathf.RoundToInt(Pos.x), Mathf.RoundToInt(Pos.y));
    }

    public class Bomb
    {
        public Vector2Int Cell;
        public float Fuse;
        public int Range;
        public int Owner;
    }

    public class Fire
    {
        public Vector2Int Cell;
        public Vector2Int Dir;   // zero = tâm nổ
        public bool Tip;
        public float Left;
    }

    public class Match
    {
        public const int Width = 13, Height = 11;
        public const int MaxHearts = 3, MaxJars = 6, MaxRange = 6;
        public const float FuseTime = 2.4f, FireTime = 0.45f, HopTime = 0.35f, HopRecharge = 6f;
        public const float InvulnTime = 1.5f, Duration = 150f, MaxSpeed = 5.6f, DropChance = 0.4f;

        public static readonly Vector2Int[] Dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        public readonly Cell[,] Cells = new Cell[Width, Height];
        public readonly ItemKind[,] Items = new ItemKind[Width, Height];
        public readonly List<Bomb> Bombs = new List<Bomb>();
        public readonly List<Fire> Fires = new List<Fire>();
        public readonly List<GameEvent> Events = new List<GameEvent>();
        public readonly Unit[] Units = new Unit[2];
        public float TimeLeft = Duration;
        public Outcome Result = Outcome.None;

        private readonly System.Random _rng;

        public Match(string[] layout, int seed)
        {
            _rng = new System.Random(seed);
            for (int y = 0; y < Height; y++)
            {
                // Dòng đầu của layout là hàng trên cùng.
                string row = layout[Height - 1 - y];
                for (int x = 0; x < Width; x++)
                {
                    char c = row[x];
                    if (c == '#') Cells[x, y] = Cell.Rock;
                    else if (c == '?' && _rng.NextDouble() < 0.82) Cells[x, y] = Cell.Crate;
                    else if (c == 'P') Units[0] = new Unit { Index = 0, Pos = new Vector2(x, y) };
                    else if (c == 'B') Units[1] = new Unit { Index = 1, Pos = new Vector2(x, y), Facing = Vector2Int.down };
                }
            }
        }

        public static bool InBounds(Vector2Int c) => c.x >= 0 && c.x < Width && c.y >= 0 && c.y < Height;
        public Cell At(Vector2Int c) => InBounds(c) ? Cells[c.x, c.y] : Cell.Rock;

        public Bomb BombAt(Vector2Int c)
        {
            foreach (var b in Bombs)
                if (b.Cell == c) return b;
            return null;
        }

        public bool OnFire(Vector2Int c)
        {
            foreach (var f in Fires)
                if (f.Cell == c) return true;
            return false;
        }

        // Ô đang đứng luôn đi được, để còn bước ra khỏi lọ vừa đặt.
        public bool CanEnter(Vector2Int c, Unit u) => At(c) == Cell.Floor && (c == u.Cell || BombAt(c) == null);

        public int BombsOwned(int owner)
        {
            int n = 0;
            foreach (var b in Bombs)
                if (b.Owner == owner) n++;
            return n;
        }

        public void Tick(float dt, UnitInput player, UnitInput bot)
        {
            Events.Clear();
            if (Result != Outcome.None) return;

            TimeLeft = Mathf.Max(0f, TimeLeft - dt);
            Act(Units[0], player, dt);
            Act(Units[1], bot, dt);
            TickBombs(dt);

            for (int i = Fires.Count - 1; i >= 0; i--)
            {
                Fires[i].Left -= dt;
                if (Fires[i].Left <= 0f) Fires.RemoveAt(i);
            }

            foreach (var u in Units)
            {
                if (!u.Alive || u.Hopping) continue;
                var c = u.Cell;
                if (u.Invuln <= 0f && OnFire(c))
                {
                    u.Hearts--;
                    u.Invuln = InvulnTime;
                    Emit(EventKind.Hurt, c, u.Index);
                }
                if (u.Alive && Items[c.x, c.y] != ItemKind.None)
                {
                    Apply(u, Items[c.x, c.y]);
                    Items[c.x, c.y] = ItemKind.None;
                    Emit(EventKind.Pickup, c, u.Index);
                }
            }

            Judge();
        }

        private void Judge()
        {
            bool p = Units[0].Alive, b = Units[1].Alive;
            if (!p && !b) Result = Outcome.Draw;
            else if (!p) Result = Outcome.Lose;
            else if (!b) Result = Outcome.Win;
            else if (TimeLeft <= 0f)
            {
                int diff = Units[0].Hearts - Units[1].Hearts;
                Result = diff > 0 ? Outcome.Win : diff < 0 ? Outcome.Lose : Outcome.Draw;
            }
        }

        private void Act(Unit u, UnitInput input, float dt)
        {
            u.Invuln = Mathf.Max(0f, u.Invuln - dt);
            u.HopCooldown = Mathf.Max(0f, u.HopCooldown - dt);
            u.Moving = false;
            if (!u.Alive) return;

            if (u.Hopping)
            {
                u.HopLeft = Mathf.Max(0f, u.HopLeft - dt);
                u.Pos = Vector2.Lerp(u.HopFrom, u.HopTo, 1f - u.HopLeft / HopTime);
                return;
            }

            if (input.Move != Vector2Int.zero) u.Facing = input.Move;
            if (input.Bomb) PlaceBomb(u);
            if (input.Hop && Hop(u)) return;
            if (input.Move != Vector2Int.zero) Move(u, input.Move, u.Speed * dt);
        }

        public bool PlaceBomb(Unit u)
        {
            var c = u.Cell;
            if (!u.Alive || u.Hopping || At(c) != Cell.Floor || BombAt(c) != null) return false;
            if (BombsOwned(u.Index) >= u.Jars) return false;
            Bombs.Add(new Bomb { Cell = c, Fuse = FuseTime, Range = u.Range, Owner = u.Index });
            Emit(EventKind.Place, c, u.Index);
            return true;
        }

        private bool Hop(Unit u)
        {
            if (u.HopCooldown > 0f) return false;
            var from = u.Cell;
            for (int d = 2; d >= 1; d--)
            {
                var to = from + u.Facing * d;
                if (At(to) != Cell.Floor || BombAt(to) != null) continue;
                u.HopFrom = u.Pos;
                u.HopTo = to;
                u.HopLeft = HopTime;
                u.HopCooldown = HopRecharge;
                Emit(EventKind.Hop, from, u.Index);
                return true;
            }
            return false;
        }

        // Đi theo một trục. Trước hết canh cho thẳng làn, rồi mới tiến (tự "trượt góc").
        private void Move(Unit u, Vector2Int dir, float step)
        {
            int axis = dir.x != 0 ? 0 : 1;
            int perp = 1 - axis;
            int sign = dir[axis];
            var pos = u.Pos;
            int along = Mathf.RoundToInt(pos[axis]);
            int lane = Mathf.RoundToInt(pos[perp]);
            float off = pos[perp] - lane;

            Vector2Int Make(int a, int p) => axis == 0 ? new Vector2Int(a, p) : new Vector2Int(p, a);

            // Bị chặn nhưng đang lệch sang làn bên, và làn bên đi được thì lách sang đó.
            if (!CanEnter(Make(along + sign, lane), u) && Mathf.Abs(off) > 0.15f)
            {
                int other = lane + (off > 0 ? 1 : -1);
                if (CanEnter(Make(along, other), u) && CanEnter(Make(along + sign, other), u)) lane = other;
            }

            float gap = Mathf.Abs(pos[perp] - lane);
            if (gap > 0.0001f)
            {
                float used = Mathf.Min(step, gap);
                pos[perp] = Mathf.MoveTowards(pos[perp], lane, used);
                step -= used;
                u.Moving = true;
                u.Pos = pos;
                if (step <= 0.0001f) return;
            }

            float target = pos[axis] + sign * step;
            if (!CanEnter(Make(along + sign, lane), u))
                target = sign > 0 ? Mathf.Max(pos[axis], Mathf.Min(target, along))
                                  : Mathf.Min(pos[axis], Mathf.Max(target, along));
            if (Mathf.Abs(target - pos[axis]) > 0.0001f) u.Moving = true;
            pos[axis] = target;
            u.Pos = pos;
        }

        private void TickBombs(float dt)
        {
            foreach (var b in Bombs)
            {
                b.Fuse -= dt;
                if (OnFire(b.Cell)) b.Fuse = 0f;
            }

            // Nổ dây chuyền: lửa đặt ngòi lọ khác về 0, vòng lặp sẽ xử lý tiếp.
            for (int i = 0; i < Bombs.Count; i++)
            {
                if (Bombs[i].Fuse > 0f) continue;
                var bomb = Bombs[i];
                Bombs.RemoveAt(i);
                Explode(bomb);
                i = -1;
            }
        }

        private void Explode(Bomb bomb)
        {
            Emit(EventKind.Boom, bomb.Cell, bomb.Owner);
            Ignite(bomb.Cell, Vector2Int.zero, false);
            foreach (var dir in Dirs)
            {
                for (int step = 1; step <= bomb.Range; step++)
                {
                    var c = bomb.Cell + dir * step;
                    var cell = At(c);
                    if (cell == Cell.Rock) break;
                    if (cell == Cell.Crate)
                    {
                        BreakCrate(c);
                        Ignite(c, dir, true);
                        break;
                    }
                    var other = BombAt(c);
                    if (other != null)
                    {
                        other.Fuse = 0f;
                        break;
                    }
                    Ignite(c, dir, step == bomb.Range);
                }
            }
        }

        private void Ignite(Vector2Int c, Vector2Int dir, bool tip)
        {
            Fires.Add(new Fire { Cell = c, Dir = dir, Tip = tip, Left = FireTime });
        }

        private void BreakCrate(Vector2Int c)
        {
            Cells[c.x, c.y] = Cell.Floor;
            if (_rng.NextDouble() < DropChance)
                Items[c.x, c.y] = (ItemKind)_rng.Next(1, 5);
            Emit(EventKind.CrateBroken, c, -1);
        }

        private static void Apply(Unit u, ItemKind item)
        {
            switch (item)
            {
                case ItemKind.Jar: u.Jars = Mathf.Min(MaxJars, u.Jars + 1); break;
                case ItemKind.Spark: u.Range = Mathf.Min(MaxRange, u.Range + 1); break;
                case ItemKind.Boots: u.Speed = Mathf.Min(MaxSpeed, u.Speed + 0.45f); break;
                case ItemKind.Dew: u.Hearts = Mathf.Min(MaxHearts, u.Hearts + 1); break;
            }
        }

        private void Emit(EventKind kind, Vector2Int cell, int unit)
        {
            Events.Add(new GameEvent { Kind = kind, Cell = cell, Unit = unit });
        }
    }
}
