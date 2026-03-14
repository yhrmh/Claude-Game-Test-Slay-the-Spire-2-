using System;
using System.Collections.Generic;

namespace SlayClone.Data
{
    public enum MapNodeType { Combat, Elite, Rest, Shop, Event, Boss }

    [Serializable]
    public class MapNode
    {
        public string Id;
        public int Floor;
        public int Column;
        public MapNodeType Type;
        public List<string> NextIds = new();
        public bool Completed;
    }

    [Serializable]
    public class MapData
    {
        public int TotalFloors;
        public List<MapNode> Nodes = new();
        public int CurrentFloor = -1;
        public string CurrentNodeId;
    }
}
