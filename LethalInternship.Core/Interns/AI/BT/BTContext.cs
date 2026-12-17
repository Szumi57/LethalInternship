using LethalInternship.Core.Interns.AI.CoroutineControllers;
using LethalInternship.Core.Interns.AI.Dijkstra;
using LethalInternship.Core.Managers;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace LethalInternship.Core.Interns.AI.BT
{
    public class BTContext
    {
        public InternAI InternAI { get; set; } = null!;

        public PathController PathController { get; set; } = new PathController();
        public PathfindingContext PathfindingContext { get; set; } = new PathfindingContext();

        public SearchCoroutineController searchForPlayers { get; set; } = null!;

        public HashSet<EnemyAI> ClosestEnemies { get; set; } = null!;
        public EnemyAI? CurrentEnemy;

        private Transform? _destinationTransform;
        private Vector3 _destinationPosition;
        public Vector3 DestinationPos => _destinationTransform != null ? _destinationTransform.position : _destinationPosition;
        public Transform? DestinationTransform => _destinationTransform;

        // Items
        public GrabbableObject? TargetItem { get; private set; }
        public bool cancelScavenging;
        public bool ForcePickup = false;

        // No use for now, target always known
        public Vector3? TargetLastKnownPosition;

        public CoroutineController LookingAroundCoroutineController { get; set; } = null!;
        public CoroutineController searchingWanderCoroutineController { get; set; } = null!;
        public CoroutineController CalculatePathCoroutineController { get; set; } = null!;
        public CoroutineController ChillCoroutine { get; set; } = null!;

        public BTContext()
        {
            InternManager.Instance.OnShipLanding += ShipIsLanding;
        }

        private void ShipIsLanding()
        {
            Debug.Log("!!!!!!!!!!!!!!!!!!!!! ShipIsLanding()");
            ResetCheckedLists();
        }

        public void ResetCheckedLists()
        {
            ResetTriedDoors();
            ResetTriedItems();
        }

        public void SetDestination(Transform transform)
        {
            _destinationTransform = transform;
        }
        public void SetDestination(GrabbableObject item)
        {
            _destinationTransform = item.transform;
            TargetItem = item;
        }
        public void SetDestination(EnemyAI enemyAI)
        {
            _destinationTransform = enemyAI.transform;
            CurrentEnemy = enemyAI;
        }

        public void SetDestination(Vector3 position)
        {
            _destinationTransform = null;
            _destinationPosition = position;
        }

        // Entrances
        public EntranceTeleport? SelectedEntrance;
        public HashSet<EntranceTeleport> TriedEntrances = new HashSet<EntranceTeleport>();

        public void ResetTriedDoors()
        {
            SelectedEntrance = null;
            TriedEntrances.Clear();
        }

        public void MarkSelectedDoorAsFailed()
        {
            if (SelectedEntrance == null)
                return;

            TriedEntrances.Add(SelectedEntrance);
            SelectedEntrance = null;
        }

        // Tried items
        // -----------
        public void ResetTargetItem()
        {
            _destinationTransform = null;
            TargetItem = null;
        }

        private readonly List<TriedItem> triedItems = new List<TriedItem>();

        public void AddTriedItem(GrabbableObject item)
        {
            if (item == null)
                return;

            triedItems.Add(new TriedItem(
                item.itemProperties.itemName,
                item.transform.position));

            TargetItem = null;
        }

        public bool HasTriedItem(GrabbableObject item)
        {
            if (item == null)
                return false;

            string itemName = item.itemProperties.itemName;
            Vector3 position = item.transform.position;

            return triedItems.Any(x => x.ItemName == itemName && x.Position == position);
        }

        public void ResetTriedItems()
        {
            triedItems.Clear();
        }

        private struct TriedItem
        {
            public string ItemName;
            public Vector3 Position;

            public TriedItem(string itemName, Vector3 position)
            {
                ItemName = itemName;
                Position = position;
            }
        }
    }
}
