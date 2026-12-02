using System;
using UnityEngine;

namespace LethalInternship.Core.Interns.AI.AStar
{
    public class NavigationGrid
    {
        private const float GroundOffset = 0.03f;

        private readonly RaycastHit[] floorHits = new RaycastHit[32];

        private float rayStartHeight = 5f;
        public float RayDistance = 10f;

        public Vector3 Origin { get; private set; }
        public float WorldWidth { get; private set; }
        public float WorldHeight { get; private set; }

        public int Width { get; private set; }
        public int Height { get; private set; }

        public float CellSize { get; private set; }

        public Transform? Frame { get; private set; }

        public GridCell[,] Cells { get; private set; }

        public float AgentRadius { get; private set; }
        public float AgentHeight { get; private set; }

        // Origine du coin inférieur gauche de la grille.
        private Vector3 originLocal;

        // Paramètres physiques.
        private LayerMask obstacleMask;
        private LayerMask floorMask;

        public NavigationGrid(
            Vector3 origin,
            float worldWidth,
            float worldHeight,
            float cellSize,
            float rayStartHeight,
            LayerMask obstacleMask,
            LayerMask floorMask,
            float agentRadius = 0.3f,
            float agentHeight = 1.8f,
            Transform? frame = null)
        {
            if (cellSize <= 0f)
                throw new ArgumentException("CellSize must be positive.");

            Frame = frame;

            CellSize = cellSize;
            this.rayStartHeight = rayStartHeight;

            WorldWidth = worldWidth;
            Width = Mathf.CeilToInt(worldWidth / cellSize);
            WorldHeight = worldHeight;
            Height = Mathf.CeilToInt(worldHeight / cellSize);

            this.obstacleMask = obstacleMask;
            this.floorMask = floorMask;

            this.AgentRadius = agentRadius;
            this.AgentHeight = Mathf.Max(agentHeight, agentRadius * 2f);

            Origin = origin;
            originLocal = WorldToLocal(origin);

            Cells = new GridCell[Width, Height];
        }

        // --------------------------------------------------
        // BUILD GRID
        // --------------------------------------------------

        public void BuildGrid()
        {
            float radius = AgentRadius;
            float height = Mathf.Max(AgentHeight, radius * 2f);

            for (int x = 0; x < Width; x++)
            {
                for (int z = 0; z < Height; z++)
                {
                    GridCell cell = Cells[x, z];
                    Vector3 cellPosition = LocalToWorld(GetCellCenterWorld(x, z));

                    cell.IsWalkable = false;
                    cell.MovementCost = 1f;
                    cell.LocalPosition = GetCellCenterWorld(x, z);

                    Vector3 rayOrigin = cellPosition + Vector3.up * rayStartHeight;
                    int hitCount = Physics.RaycastNonAlloc(
                        rayOrigin,
                        Vector3.down,
                        floorHits,
                        RayDistance,
                        floorMask,
                        QueryTriggerInteraction.Ignore
                    );
                    if (hitCount == 0)
                    {
                        Cells[x, z] = cell;
                        continue;
                    }

                    // Sélection du sol praticable le plus haut.
                    bool foundFloor = false;
                    RaycastHit bestHit = default;
                    float minUpDot = Mathf.Cos(45f * Mathf.Deg2Rad);
                    for (int i = 0; i < hitCount; i++)
                    {
                        RaycastHit hit = floorHits[i];

                        // Ignore les surfaces trop inclinées.
                        if (Vector3.Dot(hit.normal, Vector3.up) < minUpDot)
                            continue;

                        if (!foundFloor || hit.point.y > bestHit.point.y)
                        {
                            bestHit = hit;
                            foundFloor = true;
                        }
                    }

                    if (!foundFloor)
                    {
                        Cells[x, z] = cell;
                        continue;
                    }

                    // Vérification de l'espace disponible pour l'intern.
                    Vector3 capsuleBottom = bestHit.point + Vector3.up * (radius + GroundOffset);
                    Vector3 capsuleTop = bestHit.point + Vector3.up * (height - radius);
                    bool blocked = Physics.CheckCapsule(
                        capsuleBottom,
                        capsuleTop,
                        radius,
                        obstacleMask,
                        QueryTriggerInteraction.Ignore
                    );
                    if (blocked)
                    {
                        Cells[x, z] = cell;
                        continue;
                    }

                    cell.IsWalkable = true;
                    cell.LocalPosition = WorldToLocal(bestHit.point + Vector3.up * GroundOffset);
                    Cells[x, z] = cell;
                }
            }
        }

        public bool TryGetClosestWalkableCell(Vector3 worldPosition,
                                              out Vector2Int closestCell)
        {
            closestCell = default;

            float bestDistance = float.PositiveInfinity;
            bool found = false;

            for (int x = 0; x < Width; x++)
            {
                for (int z = 0; z < Height; z++)
                {
                    if (!IsWalkable(x, z))
                        continue;

                    Vector3 cellPosition = CellToWorld(x, z);

                    float distance = (cellPosition - worldPosition).sqrMagnitude;

                    if (distance >= bestDistance)
                        continue;

                    bestDistance = distance;
                    closestCell = new Vector2Int(x, z);
                    found = true;
                }
            }

            return found;
        }

        private Vector3 GetCellCenterWorld(int x, int z)
        {
            return originLocal + new Vector3(
                (x + 0.5f) * CellSize,
                0f,
                (z + 0.5f) * CellSize
            );
        }

        // --------------------------------------------------
        // COORDINATE CONVERSIONS
        // --------------------------------------------------

        public Vector3 CellToWorld(Vector2Int cell)
        {
            return CellToWorld(cell.x, cell.y);
        }

        public Vector3 CellToWorld(int x, int z)
        {
            if (!IsInside(x, z))
                throw new ArgumentOutOfRangeException($"CellToWorld [{x}, {z}] !IsInside");

            return LocalToWorld(Cells[x, z].LocalPosition);
        }

        public bool TryWorldToCell(
            Vector3 worldPosition,
            out Vector2Int cell)
        {
            Vector3 local = WorldToLocal(worldPosition);

            int x = Mathf.FloorToInt(
                (local.x - originLocal.x) / CellSize
            );

            int z = Mathf.FloorToInt(
                (local.z - originLocal.z) / CellSize
            );

            cell = new Vector2Int(x, z);

            return IsInside(cell);
        }

        public bool IsInside(Vector2Int cell)
        {
            return IsInside(cell.x, cell.y);
        }

        public bool IsInside(int x, int y)
        {
            return x >= 0 &&
                   y >= 0 &&
                   x < Width &&
                   y < Height;
        }

        public bool IsWalkable(Vector2Int cell)
        {
            return IsWalkable(cell.x, cell.y);
        }

        public bool IsWalkable(int x, int y)
        {
            return IsInside(x, y) &&
                   Cells[x, y].IsWalkable;
        }

        public GridCell GetCell(Vector2Int cell)
        {
            return GetCell(cell.x, cell.y);
        }

        public GridCell GetCell(int x, int y)
        {
            if (!IsInside(x, y))
                throw new ArgumentOutOfRangeException($"GetCell [{x}, {y}] !IsInside");

            return Cells[x, y];
        }

        // --------------------------------------------------
        // TRANSFORM HELPERS
        // --------------------------------------------------

        private Vector3 WorldToLocal(Vector3 position)
        {
            return Frame != null
                ? Frame.InverseTransformPoint(position)
                : position;
        }

        private Vector3 LocalToWorld(Vector3 position)
        {
            return Frame != null
                ? Frame.TransformPoint(position)
                : position;
        }

        private Vector3 GetUp()
        {
            return Frame != null
                ? Frame.up
                : Vector3.up;
        }
    }
}
