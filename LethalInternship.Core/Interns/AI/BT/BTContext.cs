using LethalInternship.Core.Interns.AI.CoroutineControllers;
using LethalInternship.Core.Managers;
using LethalInternship.SharedAbstractions.Interns;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace LethalInternship.Core.Interns.AI.BT
{
    public class BTContext
    {
        public InternAI InternAI { get; set; } = null!;

        public SearchCoroutineController searchForPlayers { get; set; } = null!;

        public HashSet<EnemyAI> ClosestEnemies { get; set; } = null!;
        public EnemyAI? CurrentEnemy;
        public Turret? TurretWithLOS { get; private set; }

        private Transform? _destinationTransform;
        private Vector3 _destinationPosition;
        private Vector3? _offset;
        public Vector3 DestinationPos => (_destinationTransform != null ? _destinationTransform.position : _destinationPosition) + (_offset != null ? _offset.Value : Vector3.zero);
        public Transform? DestinationTransform => _destinationTransform;

        // Items
        public GrabbableObject? TargetItem { get; private set; }
        public bool ForcePickup = false;
        public bool NewScavenging { get; set; }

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

        public void SetTurretDanger(Turret? turret)
        {
            TurretWithLOS = turret;
        }

        private void ShipIsLanding()
        {
            ResetScavengingContext();
        }

        public void ResetScavengingContext()
        {
            ResetTriedDoors();
            ResetTriedItems();
            NewScavenging = true;
        }

        public void SetDestination(Transform transform, Vector3? offset = null)
        {
            _destinationTransform = transform;
            _offset = offset;
        }
        public void SetDestination(GrabbableObject item, Vector3? offset = null)
        {
            _destinationTransform = item.transform;
            _offset = offset;
            TargetItem = item;
        }
        public void SetDestination(EnemyAI enemyAI, Vector3? offset = null)
        {
            _destinationTransform = enemyAI.transform;
            _offset = offset;
            CurrentEnemy = enemyAI;
        }

        public void SetDestination(Vector3 position, Vector3? offset = null)
        {
            _destinationTransform = null;
            _offset = offset;
            _destinationPosition = position;
        }

        public void SetDestination(IPointOfInterest poi)
        {
            Transform? poiWithTransform = poi.GetTransform();
            if (poiWithTransform == null)
                SetDestination(position: poi.GetPoint(), offset: poi.GetOffset());
            else
                SetDestination(transform: poiWithTransform, offset: poi.GetOffset());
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
