using System;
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

        private const float TeleportCost = 5f;
        public bool ShouldTeleport { get; private set; }
        public Vector3 TeleportPosition { get; private set; }

        private float[] gScore = null!;
        private int[] cameFrom = null!;
        private bool[] cameFromTeleport = null!;

        private int[] gScoreVersion = null!;
        private int[] closedVersion = null!;

        private int searchVersion;
        private int gridWidth;
        private int gridHeight;

        private readonly MinHeap open = new MinHeap();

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
            EnsurePathBuffers();

            DestinationReached = false;
            currentPath.Clear();
            open.Clear();

            // Nouvelle recherche.
            searchVersion++;

            // Protection contre le débordement de l'identifiant.
            if (searchVersion == 0)
            {
                Array.Clear(gScoreVersion, 0, gScoreVersion.Length);
                Array.Clear(closedVersion, 0, closedVersion.Length);
                searchVersion = 1;
            }

            int startIndex = ToIndex(start.x, start.y);
            int goalIndex = ToIndex(goal.x, goal.y);

            gScore[startIndex] = 0f;
            gScoreVersion[startIndex] = searchVersion;
            cameFrom[startIndex] = -1;

            float startHeuristic = Heuristic(start, goal);

            open.Push(startIndex, startHeuristic, startHeuristic);

            int bestCellIndex = startIndex;
            float bestHeuristic = startHeuristic;
            float bestCost = 0f;

            while (open.Count > 0)
            {
                int currentIndex = open.Pop(out float poppedF);

                // Une ancienne entrée peut être restée dans le tas.
                if (closedVersion[currentIndex] == searchVersion)
                    continue;

                Vector2Int current = ToCell(currentIndex);

                float currentCost = gScore[currentIndex];
                float currentHeuristic = Heuristic(current, goal);

                float expectedF = currentCost + currentHeuristic;

                // Ignore les entrées devenues obsolètes.
                if (poppedF > expectedF)
                    continue;

                if (currentIndex == goalIndex)
                {
                    ReconstructPath(
                        cameFrom,
                        cameFromTeleport,
                        startIndex,
                        goalIndex
                    );

                    return currentPath.Count > 0 || start == goal;
                }

                closedVersion[currentIndex] = searchVersion;

                // Mise à jour de la meilleure cellule accessible.
                if (currentHeuristic < bestHeuristic ||
                    (currentHeuristic == bestHeuristic && currentCost < bestCost))
                {
                    bestCellIndex = currentIndex;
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

                        // Recherche de la première cellule accessible.
                        while (!grid.IsWalkable(neighbor.x, neighbor.y))
                        {
                            neighbor += direction;

                            if (!grid.IsInside(neighbor.x, neighbor.y))
                                break;

                            teleport = true;
                        }

                        if (!grid.IsInside(neighbor.x, neighbor.y))
                            continue;

                        int neighborIndex = ToIndex(neighbor.x, neighbor.y);

                        if (closedVersion[neighborIndex] == searchVersion)
                            continue;

                        bool diagonal = dx != 0 && dz != 0;

                        // Évite de couper les coins pour un déplacement normal.
                        if (!teleport && diagonal)
                        {
                            if (!grid.IsWalkable(current.x + dx, current.y) ||
                                !grid.IsWalkable(current.x, current.y + dz))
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

                        float tentativeScore = currentCost + movementCost;

                        float previousScore =
                            gScoreVersion[neighborIndex] == searchVersion
                            ? gScore[neighborIndex]
                            : float.PositiveInfinity;

                        if (tentativeScore >= previousScore)
                            continue;

                        gScore[neighborIndex] = tentativeScore;
                        gScoreVersion[neighborIndex] = searchVersion;

                        cameFrom[neighborIndex] = currentIndex;
                        cameFromTeleport[neighborIndex] = teleport;

                        float heuristic = Heuristic(neighbor, goal);

                        open.Push(
                            neighborIndex,
                            tentativeScore + heuristic,
                            heuristic
                        );
                    }
                }
            }

            // Destination inaccessible : on utilise la meilleure cellule atteinte.
            if (bestCellIndex != startIndex)
            {
                ReconstructPath(
                    cameFrom,
                    cameFromTeleport,
                    startIndex,
                    bestCellIndex
                );

                DestinationReached = true;
                return currentPath.Count > 0;
            }

            return false;
        }

        private void ReconstructPath(
                                    int[] cameFrom,
                                    bool[] cameFromTeleport,
                                    int startIndex,
                                    int goalIndex)
        {
            currentPath.Clear();

            int current = goalIndex;

            while (current != startIndex)
            {
                Vector2Int cell = ToCell(current);

                currentPath.Add(new PathNode(
                    cell,
                    cameFromTeleport[current]
                ));

                current = cameFrom[current];

                if (current < 0)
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

        private void EnsurePathBuffers()
        {
            int width = grid.Width;
            int height = grid.Height;
            int size = width * height;

            if (gScore != null && gridWidth == width && gridHeight == height)
                return;

            gridWidth = width;
            gridHeight = height;

            gScore = new float[size];
            cameFrom = new int[size];
            cameFromTeleport = new bool[size];

            gScoreVersion = new int[size];
            closedVersion = new int[size];

            searchVersion = 0;
        }

        private int ToIndex(int x, int z)
        {
            return x * gridHeight + z;
        }

        private Vector2Int ToCell(int index)
        {
            return new Vector2Int(index / gridHeight, index % gridHeight);
        }

        public bool IsInsideGrid(Vector3 position)
        {
            return grid.TryWorldToCell(position, out _);
        }

        public bool TryGetClosestWalkableCell(Vector3 worldPosition,
                                              out Vector2Int closestCell)
        {
            return grid.TryGetClosestWalkableCell(worldPosition, out closestCell);
        }

        public Vector3 CellToWorld(Vector2Int cell)
        {
            return grid.CellToWorld(cell);
        }

        private class MinHeap
        {
            private struct Entry
            {
                public int Index;
                public float F;
                public float H;

                public Entry(int index, float f, float h)
                {
                    Index = index;
                    F = f;
                    H = h;
                }
            }

            private readonly List<Entry> items = new List<Entry>(128);

            public int Count => items.Count;

            public void Clear()
            {
                items.Clear();
            }

            private bool IsBetter(Entry a, Entry b)
            {
                if (a.F != b.F)
                    return a.F < b.F;

                return a.H < b.H;
            }

            public void Push(int index, float f, float h)
            {
                Entry entry = new Entry(index, f, h);

                items.Add(entry);

                int i = items.Count - 1;

                while (i > 0)
                {
                    int parent = (i - 1) / 2;

                    if (!IsBetter(entry, items[parent]))
                        break;

                    items[i] = items[parent];
                    i = parent;
                }

                items[i] = entry;
            }

            public int Pop(out float f)
            {
                Entry result = items[0];
                f = result.F;

                int lastIndex = items.Count - 1;
                Entry last = items[lastIndex];

                items.RemoveAt(lastIndex);

                if (items.Count == 0)
                    return result.Index;

                int i = 0;
                int count = items.Count;

                while (true)
                {
                    int left = i * 2 + 1;
                    int right = left + 1;

                    if (left >= count)
                        break;

                    int best = left;

                    if (right < count && IsBetter(items[right], items[left]))
                        best = right;

                    if (!IsBetter(items[best], last))
                        break;

                    items[i] = items[best];
                    i = best;
                }

                items[i] = last;

                return result.Index;
            }
        }
    }
}
