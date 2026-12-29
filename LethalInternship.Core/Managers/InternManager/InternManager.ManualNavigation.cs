using LethalInternship.Core.Interns.AI.AStar;
using LethalInternship.SharedAbstractions.Constants;
using UnityEngine;

namespace LethalInternship.Core.Managers
{
    public partial class InternManager
    {
        private NavigationGrid _shipGrid = null!;
        private NavigationGrid _companyMoonGrid = null!;

        private GameObject _debugRendererShipObject = null!;
        private GameObject _debugRendererCompanyMoonGridObject = null!;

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

                if (DebugConst.DRAW_LINES)
                {
                    _debugRendererShipObject = new GameObject("NavigationShipGridDebug");
                    NavigationGridRenderer renderer = _debugRendererShipObject.AddComponent<NavigationGridRenderer>();
                    renderer.Initialize(_shipGrid);
                }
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
                    origin: new Vector3(-28.10f, -2.63f, -67.22f),
                    worldWidth: 43.5f,
                    worldHeight: 71.6f,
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

                if (DebugConst.DRAW_LINES)
                {
                    _debugRendererCompanyMoonGridObject = new GameObject("NavigationCompanyMoonGridDebug");
                    NavigationGridRenderer renderer = _debugRendererCompanyMoonGridObject.AddComponent<NavigationGridRenderer>();
                    renderer.Initialize(_companyMoonGrid);
                }
            }

            return _companyMoonGrid;
        }

        private void DebugShiftNewGrid(float x,
                                  float y = 0f,
                                  float z = 0f,
                                  float width = 0f,
                                  float height = 0f)
        {
            if (_companyMoonGrid == null)
                return;

            Vector3 newOrigin = _companyMoonGrid.Origin + new Vector3(x, y, z);
            float newWidth = _companyMoonGrid.WorldWidth + width;
            float newHeight = _companyMoonGrid.WorldHeight + height;
            Debug.Log($"DebugShiftNewGrid companyMoonGrid -> newOrigin {newOrigin}, newWidth {newWidth}, newHeight {newHeight}");

            _companyMoonGrid = new NavigationGrid(
                    origin: newOrigin,
                    worldWidth: newWidth,
                    worldHeight: newHeight,
                    cellSize: _companyMoonGrid.CellSize,
                    rayStartHeight: 3f,
                    obstacleMask: StartOfRound.Instance.collidersAndRoomMaskAndDefault,
                    floorMask: StartOfRound.Instance.walkableSurfacesMask,
                    agentRadius: _companyMoonGrid.AgentRadius,
                    agentHeight: _companyMoonGrid.AgentHeight,
                    frame: null
                );
            _companyMoonGrid.BuildGrid();
            _debugRendererCompanyMoonGridObject.GetComponent<NavigationGridRenderer>().Refresh(_companyMoonGrid);
        }
    }
}
