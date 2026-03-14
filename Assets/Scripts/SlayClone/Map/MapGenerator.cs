using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using SlayClone.Data;

namespace SlayClone
{
    public static class MapGenerator
    {
        private const int Floors = 10;
        private const int Cols   = 3;

        public static MapData Generate(int seed)
        {
            var rng  = new System.Random(seed);
            var data = new MapData { TotalFloors = Floors };
            var floorNodes = new List<List<MapNode>>();

            for (int f = 0; f < Floors; f++)
            {
                var nodes = new List<MapNode>();
                if (f == Floors - 1)
                {
                    nodes.Add(Make(f, 1, MapNodeType.Boss));
                }
                else
                {
                    int count = f == 0 ? 3 : (rng.Next(2) == 0 ? 2 : 3);
                    foreach (int col in Enumerable.Range(0, Cols)
                                                  .OrderBy(_ => rng.Next())
                                                  .Take(count)
                                                  .OrderBy(c => c))
                        nodes.Add(Make(f, col, PickType(f, rng)));
                }
                floorNodes.Add(nodes);
                data.Nodes.AddRange(nodes);
            }

            // 连线：每个节点连到下一层相邻列的节点
            for (int f = 0; f < Floors - 1; f++)
            {
                var cur  = floorNodes[f];
                var next = floorNodes[f + 1];

                foreach (var node in cur)
                {
                    var candidates = next.Where(n => Mathf.Abs(n.Column - node.Column) <= 1).ToList();
                    if (candidates.Count == 0) candidates = next;
                    int take = (candidates.Count > 1 && rng.Next(3) > 0) ? 1 : candidates.Count;
                    foreach (var t in candidates.Take(take))
                        if (!node.NextIds.Contains(t.Id)) node.NextIds.Add(t.Id);
                }

                // 保证下一层每个节点至少被一条路径到达
                foreach (var n in next.Where(n => !cur.Any(c => c.NextIds.Contains(n.Id))))
                {
                    var closest = cur.OrderBy(c => Mathf.Abs(c.Column - n.Column)).First();
                    if (!closest.NextIds.Contains(n.Id)) closest.NextIds.Add(n.Id);
                }
            }

            return data;
        }

        private static MapNode Make(int floor, int col, MapNodeType type) => new()
        {
            Id     = $"n_{floor}_{col}",
            Floor  = floor,
            Column = col,
            Type   = type,
        };

        private static MapNodeType PickType(int floor, System.Random rng)
        {
            if (floor == 4 || floor == 7) return MapNodeType.Rest;
            if (floor == 5) return MapNodeType.Shop;
            if (floor < 3)  return rng.Next(5) < 4 ? MapNodeType.Combat : MapNodeType.Event;

            return rng.Next(10) switch
            {
                < 5 => MapNodeType.Combat,
                < 7 => MapNodeType.Elite,
                < 8 => MapNodeType.Event,
                < 9 => MapNodeType.Rest,
                _   => MapNodeType.Shop,
            };
        }
    }
}
