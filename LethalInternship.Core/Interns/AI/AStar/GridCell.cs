using UnityEngine;

namespace LethalInternship.Core.Interns.AI.AStar
{
    public struct GridCell
    {
        public bool IsWalkable;
        public float MovementCost;
        public Vector3 LocalPosition;

        public GridCell(
            bool isWalkable,
            float movementCost,
            Vector3 localPosition)
        {
            IsWalkable = isWalkable;
            MovementCost = movementCost;
            LocalPosition = localPosition;
        }
    }
}
