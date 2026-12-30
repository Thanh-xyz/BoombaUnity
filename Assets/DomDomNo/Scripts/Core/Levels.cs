using UnityEngine;

namespace DomDomNo
{
    public class Level
    {
        public string Name;
        public Color Tint;
        public float BotSpeed;
        public float BotBombDelay;
        public string Crate;      // tên sprite vật cản phá được
        public string[] Layout;   // # đá, ? có thể có vật cản, . trống, P người chơi, B bot
    }

    public static class Levels
    {
        public static readonly Level[] All =
        {
            new Level
            {
                Name = "Vườn Đá", Tint = Color.white, BotSpeed = 2.7f, BotBombDelay = 2.4f, Crate = "crate_mushroom",
                Layout = new[]
                {
                    "#############",
                    "#..???????.B#",
                    "#.#?#?#?#?#.#",
                    "#???????????#",
                    "#?#?#?#?#?#?#",
                    "#???????????#",
                    "#?#?#?#?#?#?#",
                    "#???????????#",
                    "#.#?#?#?#?#.#",
                    "#P.???????..#",
                    "#############",
                }
            },
            new Level
            {
                Name = "Ao Sen", Tint = new Color(0.72f, 0.88f, 1f), BotSpeed = 3.1f, BotBombDelay = 1.5f, Crate = "crate_pot",
                Layout = new[]
                {
                    "#############",
                    "#..??...??.B#",
                    "#.##?#?#?##.#",
                    "#???.....???#",
                    "#?#?##.##?#?#",
                    "#...??.??...#",
                    "#?#?##.##?#?#",
                    "#???.....???#",
                    "#.##?#?#?##.#",
                    "#P.??...??..#",
                    "#############",
                }
            },
            new Level
            {
                Name = "Rừng Nấm", Tint = new Color(1f, 0.86f, 0.94f), BotSpeed = 3.5f, BotBombDelay = 0.8f, Crate = "crate_mushroom",
                Layout = new[]
                {
                    "#############",
                    "#..?????#..B#",
                    "#.#?###?#?#.#",
                    "#??????????##",
                    "#?##?#?#?##?#",
                    "#????...????#",
                    "#?##?#?#?##?#",
                    "##??????????#",
                    "#.#?#?###?#.#",
                    "#P..#?????..#",
                    "#############",
                }
            },
        };
    }
}
