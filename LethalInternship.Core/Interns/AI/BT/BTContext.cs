using LethalInternship.Core.Interns.AI.CoroutineControllers;
using LethalInternship.Core.Interns.AI.Dijkstra;
using System.Collections.Generic;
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

        // Items
        public GrabbableObject? TargetItem;
        public int NbItemsToCheck { get; private set; }
        public void UpdateNbItemsToCheck(int nbItemsToCheck)
        {
            //Debug.Log($"UpdateNbItemsToCheck {NbItemsToCheck} => {nbItemsToCheck} {Environment.StackTrace}");
            NbItemsToCheck = nbItemsToCheck;
        }
        public bool cancelScavenging;
        public bool ForcePickup = false;

        // No use for now, target always known
        public Vector3? TargetLastKnownPosition;

        public CoroutineController LookingAroundCoroutineController { get; set; } = null!;
        public CoroutineController searchingWanderCoroutineController { get; set; } = null!;
        public CoroutineController CalculatePathCoroutineController { get; set; } = null!;
        public CoroutineController ChillCoroutine { get; set; } = null!;
    }
}
