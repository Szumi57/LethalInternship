using System.Collections.Generic;
using UnityEngine;

namespace LethalInternship.Core.Interns.AI.AStar
{
    public class NavigationGridRenderer : MonoBehaviour
    {
        private NavigationGrid grid = null!;

        private MeshFilter meshFilter = null!;
        private MeshRenderer meshRenderer = null!;

        private Mesh gridMesh = null!;

        public void Initialize(NavigationGrid navigationGrid)
        {
            grid = navigationGrid;

            GameObject visual = new GameObject("GridVisual");
            visual.transform.SetParent(transform, false);

            meshFilter = visual.AddComponent<MeshFilter>();
            meshRenderer = visual.AddComponent<MeshRenderer>();

            gridMesh = new Mesh
            {
                name = "NavigationGridMesh"
            };

            gridMesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;

            meshFilter.sharedMesh = gridMesh;

            // Matériau de debug.
            Material material = new Material(Shader.Find("Sprites/Default"));

            material.color = Color.white;

            meshRenderer.sharedMaterial = material;

            Refresh();
        }

        public void Refresh(NavigationGrid? newGrid = null)
        {
            if (newGrid != null)
                grid = newGrid;

            if (grid == null)
                return;

            List<Vector3> vertices = new List<Vector3>();
            List<Color> colors = new List<Color>();

            List<int> indices = new List<int>();

            for (int x = 0; x < grid.Width; x++)
            {
                for (int z = 0; z < grid.Height; z++)
                {
                    Vector3 center = grid.CellToWorld(x, z);

                    Color color = grid.IsWalkable(x, z)
                        ? Color.green
                        : Color.red;

                    AddCell(
                        center,
                        grid.CellSize,
                        color,
                        vertices,
                        colors,
                        indices
                    );
                }
            }

            gridMesh.Clear();

            gridMesh.SetVertices(vertices);
            gridMesh.SetColors(colors);
            gridMesh.SetIndices(
                indices,
                MeshTopology.Lines,
                0
            );

            gridMesh.RecalculateBounds();
        }

        private void AddCell(
            Vector3 center,
            float size,
            Color color,
            List<Vector3> vertices,
            List<Color> colors,
            List<int> indices)
        {
            float half = size * 0.5f;

            Vector3 a = meshFilter.transform.InverseTransformPoint(center + new Vector3(-half, 0.04f, -half));
            Vector3 b = meshFilter.transform.InverseTransformPoint(center + new Vector3(-half, 0.04f, half));
            Vector3 c = meshFilter.transform.InverseTransformPoint(center + new Vector3(half, 0.04f, half));
            Vector3 d = meshFilter.transform.InverseTransformPoint(center + new Vector3(half, 0.04f, -half));

            int start = vertices.Count;

            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);
            vertices.Add(d);

            for (int i = 0; i < 4; i++)
                colors.Add(color);

            // Quatre côtés indépendants.
            indices.Add(start);
            indices.Add(start + 1);

            indices.Add(start + 1);
            indices.Add(start + 2);

            indices.Add(start + 2);
            indices.Add(start + 3);

            indices.Add(start + 3);
            indices.Add(start);
        }

        private void OnDestroy()
        {
            if (gridMesh != null)
                Destroy(gridMesh);

            if (meshRenderer != null &&
                meshRenderer.sharedMaterial != null)
            {
                Destroy(meshRenderer.sharedMaterial);
            }
        }
    }
}
