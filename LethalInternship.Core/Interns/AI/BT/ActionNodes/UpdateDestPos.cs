using LethalInternship.Core.BehaviorTree;
using LethalInternship.Core.Interns.AI.Dijkstra.DJKPoints;
using LethalInternship.Core.Interns.AI.PointsOfInterest.InterestPoints;
using LethalInternship.Core.Managers;
using LethalInternship.SharedAbstractions.Enums;
using LethalInternship.SharedAbstractions.Hooks.PluginLoggerHooks;
using LethalInternship.SharedAbstractions.Interns;
using LethalInternship.SharedAbstractions.PluginRuntimeProvider;
using UnityEngine;

namespace LethalInternship.Core.Interns.AI.BT.ActionNodes
{
    public class UpdateDestPos : IBTAction
    {
        private DJKStaticPoint _shipStaticPoint = new DJKStaticPoint("Ship drop location");
        private DJKStaticPoint _gatheringPointStaticPoint = new DJKStaticPoint("GatheringPoint");
        private DJKItemPoint _itemPoint = new DJKItemPoint();
        private DJKStaticPoint _depositDeskStaticPoint = new DJKStaticPoint("DepositDeskPoint");

        private DepositItemsDesk? currentDesk = null;
        private Vector3 pointOnDesk;

        public BehaviourTreeStatus Action(BTContext context)
        {
            InternAI ai = context.InternAI;
            IPointOfInterest? gatheringPoint = InternManager.Instance.GatheringPoint;

            Transform? shipTransform = InternManager.Instance.ShipTransform;
            if (shipTransform == null)
            {
                PluginLoggerHook.LogError?.Invoke("UpdateDestPos shipTransform not found !");
                return BehaviourTreeStatus.Failure;
            }

            switch (ai.CurrentCommand)
            {
                case EnumCommandTypes.ScavengingToShip:
                case EnumCommandTypes.UnloadCruiser:

                    context.SetDestination(ShipInterestPoint.GetShipPoint(shipTransform));
                    break;
                case EnumCommandTypes.ScavengingToGatheringPoint:
                case EnumCommandTypes.UnloadGatheringPoint:

                    if (ai.CurrentCommand == EnumCommandTypes.UnloadGatheringPoint
                        && (context.TargetItem == null || !ai.AreFreeSlotsAvailable()))
                    {
                        context.SetDestination(ShipInterestPoint.GetShipPoint(shipTransform));
                        break;
                    }

                    var gatheringIP = gatheringPoint?.GetInterestPoint();
                    if (gatheringIP == null)
                    {
                        context.SetDestination(ShipInterestPoint.GetShipPoint(shipTransform));
                        break;
                    }

                    context.SetDestination(gatheringIP.Point);
                    break;
                case EnumCommandTypes.SellItemsInShip:
                //case EnumCommandTypes.SellItemsOnGatheringPoint:
                case EnumCommandTypes.SellItemsOnMap:
                case EnumCommandTypes.SellItemsInHands:
                    if (context.TargetItem != null && ai.AreFreeSlotsAvailable())
                    {
                        // Go to object
                        _itemPoint.Transform = context.TargetItem.transform;
                        _itemPoint.GrabDistance = ai.Npc.grabDistance * PluginRuntimeProvider.Context.Config.InternSizeScale;
                        _itemPoint.SetName(context.TargetItem);
                        context.PathfindingContext.SetDestination(_itemPoint.Clone(InternManager.Instance.Pools));
                        //context.SetDestination(gatheringIP.Point);
                    }
                    else if (!ai.AreHandsFree())
                    {
                        // Where to put items ?
                        DepositItemsDesk? desk = InternManager.Instance.GetDepositItemsDesk();
                        if (desk != null)
                        {
                            if (desk != currentDesk)
                                pointOnDesk = desk.triggerCollider.bounds.ClosestPoint(ai.Npc.transform.position);

                            currentDesk = desk;
                            context.SetDestination(pointOnDesk);
                        }
                    }

                    break;
            }

            return BehaviourTreeStatus.Success;
        }
    }
}
