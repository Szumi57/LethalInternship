using UnityEngine;

namespace LethalInternship.Core.Interns.AI.AStar
{
    public struct PathNode
    {
        public Vector2Int Cell;
        public bool IsTeleport;

        public PathNode(Vector2Int cell, bool isTeleport)
        {
            Cell = cell;
            IsTeleport = isTeleport;
        }
    }
}
