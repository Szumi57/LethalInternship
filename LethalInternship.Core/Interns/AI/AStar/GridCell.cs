using UnityEngine;

namespace LethalInternship.Core.Interns.AI.AStar
{
    public struct GridCell
    {
        public bool IsWalkable;
        public float MovementCost;
        public Vector3 WorldPosition;

        public override string ToString()
        {
            return $"IsWalkable {IsWalkable}, MovementCost {MovementCost}, WorldPosition {WorldPosition}";
        }
    }
}
