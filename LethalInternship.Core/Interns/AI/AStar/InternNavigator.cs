using System.Collections.Generic;
using UnityEngine;

namespace LethalInternship.Core.Interns.AI.AStar
{
    public class InternNavigator
    {
        private NavigationGrid grid = null!;

        // Le chemin contient les coordonnées des cellules, pas des positions monde.
        private readonly List<PathNode> currentPath = new List<PathNode>();

        private int currentPathIndex;

        private const float WaypointTolerance = 0.25f;
        private const float DiagonalCost = 1.41421356f;

        public bool HasPath => currentPathIndex < currentPath.Count;
        public bool DestinationReached { get; private set; }

        private Vector3 lastCalculatedDestination;
        private bool hasCalculatedDestination;
        private const float DestinationUpdateThreshold = 1f;

        private const float TeleportCost = 100f;
        public bool ShouldTeleport { get; private set; }
        public Vector3 TeleportPosition { get; private set; }

        public void Initialize(NavigationGrid navigationGrid)
        {
            grid = navigationGrid;
        }

        public bool SetDestination(Vector3 destination, Vector3 npcPos, bool forceUpdate = false)
        {
            if (!forceUpdate && hasCalculatedDestination)
            {
                float distanceSquared = (destination - lastCalculatedDestination).sqrMagnitude;
                if (distanceSquared < DestinationUpdateThreshold * DestinationUpdateThreshold)
                    return HasPath;
            }

            lastCalculatedDestination = destination;
            hasCalculatedDestination = true;

            currentPath.Clear();
            currentPathIndex = 0;

            DestinationReached = false;

            if (!grid.TryWorldToCell(npcPos, out Vector2Int start))
                return false;

            Vector2Int goal;
            if (!grid.TryWorldToCell(destination, out goal))
            {
                if (!grid.TryGetClosestWalkableCell(destination, out goal))
                    return false;
            }

            return FindPath(start, goal);
        }

        public Vector3? GetUpdatedDirection(Vector3 npcPos, Vector3 npcUp)
        {
            ShouldTeleport = false;

            if (!HasPath)
                return null;

            PathNode node = currentPath[currentPathIndex];

            Vector3 target = grid.CellToWorld(node.Cell);

            // Téléportation décidée par A*.
            if (node.IsTeleport)
            {
                ShouldTeleport = true;
                TeleportPosition = target + npcUp * 0.05f;

                currentPathIndex++;
                return null;
            }

            Vector3 toTarget = Vector3.ProjectOnPlane(
                target - npcPos,
                npcUp
            );

            if (toTarget.sqrMagnitude <= WaypointTolerance * WaypointTolerance)
            {
                currentPathIndex++;
                return null;
            }

            Vector3 desiredDirection = toTarget.normalized;

            Vector3 direction = FindBestDirection(
                desiredDirection,
                npcUp,
                npcPos
            );

            direction = Vector3.ProjectOnPlane(
                direction,
                npcUp
            ).normalized;

            if (direction.sqrMagnitude < 0.001f)
                return null;

            return direction;
        }

        private bool FindPath(Vector2Int start, Vector2Int goal)
        {
            int width = grid.Width;
            int height = grid.Height;

            DestinationReached = false;

            float[,] gScore = new float[width, height];
            Vector2Int[,] cameFrom = new Vector2Int[width, height];
            bool[,] cameFromTeleport = new bool[width, height];
            bool[,] closed = new bool[width, height];

            for (int x = 0; x < width; x++)
            {
                for (int z = 0; z < height; z++)
                {
                    gScore[x, z] = float.PositiveInfinity;
                    cameFrom[x, z] = new Vector2Int(-1, -1);
                    cameFromTeleport[x, z] = false;
                }
            }

            List<Vector2Int> open = new List<Vector2Int>();
            open.Add(start);
            gScore[start.x, start.y] = 0f;

            Vector2Int bestCell = start;
            float bestHeuristic = Heuristic(start, goal);
            float bestCost = 0f;

            while (open.Count > 0)
            {
                int bestIndex = 0;
                float bestScore = float.PositiveInfinity;

                for (int i = 0; i < open.Count; i++)
                {
                    Vector2Int cell = open[i];

                    float score =
                        gScore[cell.x, cell.y] + Heuristic(cell, goal);

                    if (score < bestScore)
                    {
                        bestScore = score;
                        bestIndex = i;
                    }
                }

                Vector2Int current = open[bestIndex];
                open.RemoveAt(bestIndex);

                if (current == goal)
                {
                    ReconstructPath(
                        cameFrom,
                        cameFromTeleport,
                        start,
                        goal
                    );

                    return true;
                }

                closed[current.x, current.y] = true;

                float currentHeuristic = Heuristic(current, goal);
                float currentCost = gScore[current.x, current.y];

                if (currentHeuristic < bestHeuristic ||
                    (currentHeuristic == bestHeuristic && currentCost < bestCost))
                {
                    bestCell = current;
                    bestHeuristic = currentHeuristic;
                    bestCost = currentCost;
                }

                for (int dx = -1; dx <= 1; dx++)
                {
                    for (int dz = -1; dz <= 1; dz++)
                    {
                        if (dx == 0 && dz == 0)
                            continue;

                        Vector2Int direction = new Vector2Int(dx, dz);
                        Vector2Int neighbor = current + direction;

                        if (!grid.IsInside(neighbor.x, neighbor.y))
                            continue;

                        bool teleport = false;
                        while (!grid.IsWalkable(neighbor.x, neighbor.y))
                        {
                            neighbor += direction;

                            if (!grid.IsInside(neighbor.x, neighbor.y))
                                break;

                            teleport = true;
                        }

                        if (!grid.IsInside(neighbor.x, neighbor.y))
                            continue;

                        if (closed[neighbor.x, neighbor.y])
                            continue;

                        bool diagonal = dx != 0 && dz != 0;

                        // Évite de couper les coins en déplacement normal.
                        if (!teleport && diagonal)
                        {
                            if (!grid.IsWalkable(current.x + dx, current.y)
                                || !grid.IsWalkable(current.x, current.y + dz))
                                continue;
                        }

                        float movementCost = diagonal ? DiagonalCost : 1f;

                        movementCost *= grid.GetCell(
                            neighbor.x,
                            neighbor.y
                        ).MovementCost;

                        if (teleport)
                        {
                            int skippedCells = Mathf.Max(
                                Mathf.Abs(neighbor.x - current.x),
                                Mathf.Abs(neighbor.y - current.y)
                            ) - 1;

                            movementCost += TeleportCost * skippedCells;
                        }

                        float tentativeScore =
                            gScore[current.x, current.y] + movementCost;

                        if (tentativeScore >= gScore[neighbor.x, neighbor.y])
                            continue;

                        cameFrom[neighbor.x, neighbor.y] = current;
                        cameFromTeleport[neighbor.x, neighbor.y] = teleport;

                        gScore[neighbor.x, neighbor.y] = tentativeScore;

                        if (!open.Contains(neighbor))
                            open.Add(neighbor);
                    }
                }
            }

            if (bestCell != start)
            {
                ReconstructPath(
                    cameFrom,
                    cameFromTeleport,
                    start,
                    bestCell
                );

                DestinationReached = true;
                return currentPath.Count > 0;
            }

            return false;
        }

        private void ReconstructPath(
                                Vector2Int[,] cameFrom,
                                bool[,] cameFromTeleport,
                                Vector2Int start,
                                Vector2Int goal)
        {
            currentPath.Clear();

            Vector2Int current = goal;

            while (current != start)
            {
                bool isTeleport = cameFromTeleport[current.x, current.y];

                currentPath.Add(new PathNode(current, isTeleport));

                current = cameFrom[current.x, current.y];

                if (current.x < 0)
                {
                    currentPath.Clear();
                    return;
                }
            }

            currentPath.Reverse();
        }

        private float Heuristic(Vector2Int a, Vector2Int b)
        {
            int dx = Mathf.Abs(a.x - b.x);
            int dz = Mathf.Abs(a.y - b.y);

            // Distance octile adaptée aux déplacements en 8 directions.
            int diagonal = Mathf.Min(dx, dz);
            int straight = Mathf.Max(dx, dz) - diagonal;

            return diagonal * DiagonalCost + straight;
        }

        private float ProbeDistance = 2f;
        private float ProbeRadius = 0.3f;
        private float ProbeHeight = 1f;

        private readonly float[] Angles = { 0f, 30f, -30f, 60f, -60f, 90f, -90f };

        private Vector3 FindBestDirection(Vector3 desired, Vector3 up, Vector3 npcPos)
        {
            Vector3 origin = npcPos + up * ProbeHeight;

            Vector3 bestDirection = desired;
            float bestScore = float.MinValue;

            foreach (float angle in Angles)
            {
                Vector3 direction = Quaternion.AngleAxis(angle, up) * desired;

                bool blocked = Physics.SphereCast(
                    origin,
                    ProbeRadius,
                    direction,
                    out RaycastHit hit,
                    ProbeDistance,
                    StartOfRound.Instance.walkableSurfacesMask,
                    QueryTriggerInteraction.Ignore
                );

                float clearance = blocked ? hit.distance / ProbeDistance : 1f;
                float alignment = Vector3.Dot(desired, direction);
                float score = alignment * 2f + clearance * 1.5f;
                if (score > bestScore)
                {
                    bestScore = score;
                    bestDirection = direction;
                }
            }

            return bestDirection;
        }
    }
}
