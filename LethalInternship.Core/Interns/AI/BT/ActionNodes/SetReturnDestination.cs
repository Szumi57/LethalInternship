using LethalInternship.Core.BehaviorTree;
using LethalInternship.Core.Interns.AI.PointsOfInterest.InterestPoints;
using LethalInternship.Core.Managers;
using LethalInternship.SharedAbstractions.Enums;
using LethalInternship.SharedAbstractions.Hooks.PluginLoggerHooks;
using UnityEngine;

namespace LethalInternship.Core.Interns.AI.BT.ActionNodes
{
    public class SetReturnDestination : IBTAction
    {
        private DepositItemsDesk? currentDesk = null;
        private Vector3 pointOnDesk;

        public BehaviourTreeStatus Action(BTContext context)
        {
            InternAI ai = context.InternAI;
            Transform? shipTransform = InternManager.Instance.ShipTransform;

            switch (ai.CurrentCommand)
            {
                case EnumCommandTypes.ScavengingToShip:
                case EnumCommandTypes.DropAllItemsToShip:
                case EnumCommandTypes.UnloadCruiser:
                case EnumCommandTypes.UnloadGatheringPoint:
                    // To ship
                    if (shipTransform == null)
                    {
                        PluginLoggerHook.LogError?.Invoke($"SetReturnDestination: ai.CurrentCommand: {ai.CurrentCommand} -x> shipTransform not found !");
                        ai.SetCommandFeedback(EnumTempCommandFeedback.NoShip);
                        return BehaviourTreeStatus.Failure;
                    }
                    context.SetDestination(transform: shipTransform, ShipInterestPoint.GetShipOffset());
                    ai.SetCommandFeedback(EnumTempCommandFeedback.None);

                    break;

                case EnumCommandTypes.GoToVehicle:
                case EnumCommandTypes.ScavengingToCruiser:
                case EnumCommandTypes.DropAllItemsInCruiser:
                    // To Cruiser
                    if (InternManager.Instance.VehicleController == null)
                    {
                        ai.SetCommandFeedback(EnumTempCommandFeedback.NoVehicle);
                        return BehaviourTreeStatus.Failure;
                    }
                    context.SetDestination(transform: InternManager.Instance.VehicleController.transform);
                    ai.SetCommandFeedback(EnumTempCommandFeedback.None);

                    break;

                case EnumCommandTypes.DropAllItemsOnGatheringPoint:
                case EnumCommandTypes.ScavengingToGatheringPoint:
                    // To GatheringPoint
                    var gatheringIP = InternManager.Instance.GatheringPoint?.GetInterestPoint();
                    if (gatheringIP == null)
                    {
                        if (shipTransform == null)
                        {
                            PluginLoggerHook.LogError?.Invoke($"SetReturnDestination: ai.CurrentCommand: {ai.CurrentCommand} -x> shipTransform not found !");
                            ai.SetCommandFeedback(EnumTempCommandFeedback.NoShip);
                            return BehaviourTreeStatus.Failure;
                        }
                        context.SetDestination(transform: shipTransform, ShipInterestPoint.GetShipOffset());

                        break;
                    }
                    context.SetDestination(gatheringIP.Point);
                    ai.SetCommandFeedback(EnumTempCommandFeedback.None);

                    break;

                case EnumCommandTypes.SellItemsInCruiser:
                case EnumCommandTypes.SellItemsInShip:
                case EnumCommandTypes.SellItemsOnMap:
                case EnumCommandTypes.SellItemsInHands:
                    // To deposit desk
                    DepositItemsDesk? desk = InternManager.Instance.GetDepositItemsDesk();
                    if (desk == null)
                    {
                        ai.SetCommandFeedback(EnumTempCommandFeedback.NoShip);
                        return BehaviourTreeStatus.Failure;
                    }
                    else
                    {
                        if (desk != currentDesk)
                            pointOnDesk = desk.triggerCollider.bounds.ClosestPoint(ai.Npc.transform.position);

                        currentDesk = desk;
                        context.SetDestination(pointOnDesk);
                        ai.SetCommandFeedback(EnumTempCommandFeedback.None);
                    }

                    break;

                case EnumCommandTypes.None:
                case EnumCommandTypes.FollowPlayer:
                case EnumCommandTypes.GoToPosition:
                case EnumCommandTypes.GoFetchItem:
                case EnumCommandTypes.Kill:
                case EnumCommandTypes.WaitForCommand:
                    break;
            }

            return BehaviourTreeStatus.Success;
        }
    }
}
