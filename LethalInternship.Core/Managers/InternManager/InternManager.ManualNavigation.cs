using LethalInternship.Core.Interns.AI.AStar;
using UnityEngine;

namespace LethalInternship.Core.Managers
{
    public partial class InternManager
    {
        private NavigationGrid _shipGrid = null!;
        private NavigationGrid _companyMoonGrid = null!;

        public NavigationGrid RequestShipGrid(Transform shipTransform,
                                              float cellSize,
                                              float agentRadius,
                                              float agentHeight)
        {
            if (_shipGrid == null)
            {
                _shipGrid = new NavigationGrid(
                    origin: shipTransform.position + new Vector3(-10, 0, -11),
                    worldWidth: 25f,
                    worldHeight: 10f,
                    cellSize: cellSize,
                    rayStartHeight: 1f,
                    obstacleMask: StartOfRound.Instance.collidersAndRoomMaskAndDefault,
                    floorMask: StartOfRound.Instance.walkableSurfacesMask,
                    agentRadius: agentRadius,
                    agentHeight: agentHeight,
                    frame: shipTransform
                );
                Debug.Log("Building shipGrid A* graph");
                _shipGrid.BuildGrid();

                GameObject debugObject = new GameObject("NavigationShipGridDebug");
                NavigationGridRenderer renderer = debugObject.AddComponent<NavigationGridRenderer>();
                renderer.Initialize(_shipGrid);
            }

            return _shipGrid;
        }

        public NavigationGrid RequestCompanyMoonGrid(float cellSize,
                                                     float agentRadius,
                                                     float agentHeight)
        {
            if (_companyMoonGrid == null)
            {
                _companyMoonGrid = new NavigationGrid(
                    origin: new Vector3(-27.80f, -2.63f, -36.92f),
                    worldWidth: 40f,
                    worldHeight: 50f,
                    cellSize: cellSize,
                    rayStartHeight: 3f,
                    obstacleMask: StartOfRound.Instance.collidersAndRoomMaskAndDefault,
                    floorMask: StartOfRound.Instance.walkableSurfacesMask,
                    agentRadius: agentRadius,
                    agentHeight: agentHeight,
                    frame: null
                );
                Debug.Log("Building companyMoonGrid A* graph");
                _companyMoonGrid.BuildGrid();

                GameObject debugObject = new GameObject("NavigationCompanyMoonGridDebug");
                NavigationGridRenderer renderer = debugObject.AddComponent<NavigationGridRenderer>();
                renderer.Initialize(_companyMoonGrid);
            }

            return _companyMoonGrid;
        }
    }
}
