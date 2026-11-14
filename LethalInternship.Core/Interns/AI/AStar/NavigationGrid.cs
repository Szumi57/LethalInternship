using System;
using UnityEngine;

namespace LethalInternship.Core.Interns.AI.AStar
{
    public class NavigationGrid
    {
        public int Width { get; private set; }
        public int Height { get; private set; }

        public float CellSize { get; private set; }

        public Transform? Frame { get; private set; }

        public GridCell[,] Cells { get; private set; }

        // Origine du coin inférieur gauche de la grille.
        private Vector3 originLocal;

        // Paramètres physiques.
        private LayerMask obstacleMask;
        private LayerMask floorMask;

        private float agentRadius;
        private float agentHeight;
        private float floorRaycastHeight;
        private float floorRaycastDistance;

        private float clearancePadding;

        public NavigationGrid(
            Vector3 origin,
            float worldWidth,
            float worldHeight,
            float cellSize,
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

            Width = Mathf.CeilToInt(worldWidth / cellSize);
            Height = Mathf.CeilToInt(worldHeight / cellSize);

            this.obstacleMask = obstacleMask;
            this.floorMask = floorMask;

            this.agentRadius = agentRadius;
            this.agentHeight = Mathf.Max(agentHeight, agentRadius * 2f);

            floorRaycastHeight = 2f;
            floorRaycastDistance = 4f;

            clearancePadding = 0.05f;

            originLocal = WorldToLocal(origin);

            Cells = new GridCell[Width, Height];
        }

        // --------------------------------------------------
        // BUILD GRID
        // --------------------------------------------------

        public void BuildGrid()
        {
            Vector3 up = GetUp();

            for (int x = 0; x < Width; x++)
            {
                for (int z = 0; z < Height; z++)
                {
                    Vector3 localPosition = new Vector3(
                        originLocal.x + (x + 0.5f) * CellSize,
                        originLocal.y,
                        originLocal.z + (z + 0.5f) * CellSize
                    );

                    Vector3 worldPosition = LocalToWorld(localPosition);

                    // 1. Vérifier qu'il existe un sol.
                    Vector3 rayOrigin = worldPosition + up * floorRaycastHeight;

                    bool hasFloor = Physics.Raycast(
                        rayOrigin,
                        -up,
                        out RaycastHit floorHit,
                        floorRaycastDistance,
                        floorMask,
                        QueryTriggerInteraction.Ignore
                    );

                    if (!hasFloor)
                    {
                        Cells[x, z] = new GridCell(false, 1f, localPosition);
                        continue;
                    }

                    // 2. Positionner la cellule au niveau du sol.
                    Vector3 floorPosition = floorHit.point;

                    Vector3 localFloorPosition = WorldToLocal(floorPosition);

                    // 3. Vérifier que l'intern peut occuper cet espace.
                    float radius = agentRadius + clearancePadding;

                    Vector3 capsuleBottom = floorPosition + up * (radius + 0.02f);

                    Vector3 capsuleTop = floorPosition + up * (agentHeight - radius);

                    bool blocked = Physics.CheckCapsule(
                        capsuleBottom,
                        capsuleTop,
                        radius,
                        obstacleMask,
                        QueryTriggerInteraction.Ignore
                    );

                    bool walkable = !blocked;

                    Cells[x, z] = new GridCell(
                        walkable,
                        1f,
                        localFloorPosition
                    );
                }
            }
        }

        // --------------------------------------------------
        // COORDINATE CONVERSIONS
        // --------------------------------------------------

        public Vector3 CellToWorld(Vector2Int cell)
        {
            if (!IsInside(cell))
                throw new ArgumentOutOfRangeException(nameof(cell));

            return LocalToWorld(Cells[cell.x, cell.y].LocalPosition
            );
        }

        public Vector3 CellToWorld(int x, int z)
        {
            return CellToWorld(new Vector2Int(x, z));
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
