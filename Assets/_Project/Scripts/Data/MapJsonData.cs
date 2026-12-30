using System;

namespace BoomBa.Data
{
    [Serializable]
    public class MapJsonData
    {
        public int mapId;
        public int lastId;
        public string background;
        public int row;
        public int col;
        public float time;
        public MapBoxJson[] box;
        public MapObjItemJson[] obj_item;
        public MapPosJson[] player_pos;
        public MapMonsterJson[] monsters;
        public MapItemJson[] items;
    }

    [Serializable]
    public class MapBoxJson
    {
        public int id;
        public int posX;
        public int posY;
        public int type;
        public int imgId;
    }

    [Serializable]
    public class MapObjItemJson
    {
        public float posX;
        public float posY;
        public int imgId;
    }

    [Serializable]
    public class MapPosJson
    {
        public int x;
        public int y;
    }

    [Serializable]
    public class MapMonsterJson
    {
        public int id;
        public int posX;
        public int posY;
        public int monsterId;
    }

    [Serializable]
    public class MapItemJson
    {
        public int id;
        public int posX;
        public int posY;
        public int itemId;
    }
}
