using UnityEngine;

namespace LethalInternship.Core.Interns.AI.AStar
{
    public struct GridCell
    {
        public bool IsWalkable;
        public float MovementCost;
        public Vector3 LocalPosition;

        public override string ToString()
        {
            return $"IsWalkable {IsWalkable}, MovementCost {MovementCost}, LocalPosition {LocalPosition}";
        }
    }
}
