using LethalInternship.Core.BehaviorTree;
using LethalInternship.Core.Interns.AI.Items;
using LethalInternship.Core.Interns.AI.PointsOfInterest.InterestPoints;
using LethalInternship.Core.Managers;
using LethalInternship.Core.Utils;
using LethalInternship.SharedAbstractions.Constants;
using LethalInternship.SharedAbstractions.Enums;
using LethalInternship.SharedAbstractions.Parameters;
using LethalInternship.SharedAbstractions.PluginRuntimeProvider;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace LethalInternship.Core.Interns.AI.BT.ActionNodes
{
    public class GoToPosition : IBTAction
    {
        private EntranceTeleport[] _entrancesTeleportArray = null!;

        public bool CanRun = true; // const for now

        public BehaviourTreeStatus Action(BTContext context)
        {
            InternAI ai = context.InternAI;

            // Is target on same level ?
            bool targetIsLowerLevel = context.DestinationPos.y < -80f;
            bool internIsLowerLevel = ai.Npc.isInsideFactory;
            if (targetIsLowerLevel == internIsLowerLevel)
            {
                context.SelectedEntrance = null;
            }
            else
            {
                // Not on same level
                // Different levels: select a door.
                context.SelectedEntrance ??= GetClosestEntrance(ai.Npc.transform.position, context.TriedEntrances);
                if (context.SelectedEntrance == null)
                {
                    ai.SetCommandFeedback(EnumTempCommandFeedback.NoEntrances);
                    return BehaviourTreeStatus.Failure;
                }
            }

            // Check if we should take entrance
            if (context.SelectedEntrance != null)
            {
                EntranceResult result = TakeEntrance(ai, context.SelectedEntrance);
                switch (result)
                {
                    case EntranceResult.NotReached:
                        break;

                    case EntranceResult.Success:
                        context.SelectedEntrance = null;
                        return BehaviourTreeStatus.Running;

                    case EntranceResult.Failed:
                        Debug.Log($"Failed to take entrance ! {context.SelectedEntrance.entrancePoint.position}");
                        context.MarkSelectedDoorAsFailed();
                        return BehaviourTreeStatus.Running;
                }
            }

            // Debug
            if (DebugConst.DRAW_LINES)
                DrawAgentPath(ai);

            // What type of destination ?
            bool isEnemy = context.SelectedEntrance == null
                            && context.CurrentEnemy != null
                            && context.CurrentEnemy.transform == context.DestinationTransform;
            bool isItem = context.SelectedEntrance == null
                            && context.TargetItem != null
                            && context.TargetItem.transform == context.DestinationTransform;
            bool isCruiser = context.SelectedEntrance == null
                            && InternManager.Instance.VehicleController != null
                            && IsTransformCruiser(
                                context.DestinationTransform,
                                InternManager.Instance.VehicleController);

            Debug.Log($"{ai.Npc.playerUsername} isPos={!isEnemy && !isItem && !isCruiser}, DestTransform ({context.DestinationTransform?.name}), s={ai.NpcController.Speed:F1}");
            bool reached;
            if (context.SelectedEntrance != null)
            {
                reached = false;
            }
            else
            {
                if (isEnemy)
                {
                    reached = IsEnemyReached(ai, context.DestinationTransform!);
                }
                else if (isItem)
                {
                    reached = IsItemReached(ai, context.DestinationTransform!);
                }
                else if (isCruiser)
                {
                    reached = IsCruiserReached(ai, InternManager.Instance.VehicleController!);
                    if (reached && !ai.NpcController.IsControllerInCruiser)
                    {
                        ai.EnterCruiser(InternManager.Instance.VehicleController!);
                    }
                }
                else
                {
                    reached = IsPositionReached(ai, context.DestinationPos);
                }
            }

            // Reached ?
            if (reached)
            {
                lowSpeedStartTime = -1f;
                return BehaviourTreeStatus.Success;
            }

            // Move
            if (isEnemy)
            {
                // Move to enemy
                MoveAgressivelyToEnemy(ai, context.DestinationTransform!);
            }
            else if (isCruiser)
            {
                // Move to cruiser
                MoveToPosition(ai, VehicleInterestPoint.GetReachableAgentPoint(ai.agent.transform.position, InternManager.Instance.VehicleController!));
            }
            else
            {
                // Move simple
                MoveToPosition(ai, context.SelectedEntrance == null ? context.DestinationPos : context.SelectedEntrance.entrancePoint.position);
            }

            // Stuck ?
            if (IsMovingTooSlowly(ai))
            {
                if (context.SelectedEntrance != null)
                {
                    context.MarkSelectedDoorAsFailed();
                    return BehaviourTreeStatus.Running;
                }
                else if (isItem)
                {
                    context.AddTriedItem(context.TargetItem!);
                    ai.SetCommandFeedback(EnumTempCommandFeedback.NoPath);
                    return BehaviourTreeStatus.Failure;
                }

                // Not trying to get to entrance = failure
                ai.SetCommandFeedback(EnumTempCommandFeedback.NoPath);
                return BehaviourTreeStatus.Failure;
            }

            // Not stuck
            return BehaviourTreeStatus.Running;
        }

        private bool IsTransformCruiser(Transform? transform, VehicleController vehicle)
        {
            return vehicle.transform == transform;
        }

        private bool IsPositionReached(InternAI ai, Vector3 currentPoint)
        {
            float sqrHorizontalDistance = Vector3.Scale(currentPoint - ai.Npc.transform.position, new Vector3(1, 0, 1)).sqrMagnitude;
            float sqrVerticalDistance = Vector3.Scale(currentPoint - ai.Npc.transform.position, new Vector3(0, 1, 0)).sqrMagnitude;
            if (sqrHorizontalDistance < Const.DISTANCE_CLOSE_ENOUGH_HOR * Const.DISTANCE_CLOSE_ENOUGH_HOR
                && sqrVerticalDistance < Const.DISTANCE_CLOSE_ENOUGH_VER * Const.DISTANCE_CLOSE_ENOUGH_VER)
            {
                // Close enough from position
                //Debug.Log($"{ai.Npc.playerUsername} TooFarFromPos 'Close enough' currentPoint {currentPoint} HorizontalDistance {Mathf.Sqrt(sqrHorizontalDistance)} destination {context.PathfindingContext.Destination}");
                return true;
            }

            //if (sqrHorizontalDistance > Const.DISTANCE_CLOSE_ENOUGH_HOR * Const.DISTANCE_CLOSE_ENOUGH_HOR)
            //    Debug.Log($"{ai.Npc.playerUsername} currentPoint {currentPoint}, intern pos {ai.Npc.transform.position}, HorizontalDistance {Mathf.Sqrt(sqrHorizontalDistance)} > {Const.DISTANCE_CLOSE_ENOUGH_HOR}");
            //if (sqrVerticalDistance > Const.DISTANCE_CLOSE_ENOUGH_VER * Const.DISTANCE_CLOSE_ENOUGH_VER)
            //    Debug.Log($"{ai.Npc.playerUsername} currentPoint {currentPoint}, intern pos {ai.Npc.transform.position}, VertDistance {Mathf.Sqrt(sqrVerticalDistance)} > {Const.DISTANCE_CLOSE_ENOUGH_VER}");

            // Too far from position
            return false;
        }

        private bool IsEnemyReached(InternAI ai, Transform enemyTransform)
        {
            float grabDist = ai.NpcController.Npc.grabDistance * PluginRuntimeProvider.Context.Config.InternSizeScale * 1.5f;
            float sqrHorizontalDistance = Vector3.Scale(enemyTransform.position - ai.Npc.transform.position, new Vector3(1f, 0, 1f)).sqrMagnitude;
            float sqrVerticalDistance = Vector3.Scale(enemyTransform.position - (ai.Npc.transform.position + new Vector3(0, 1.7f, 0)), new Vector3(0, 1f, 0)).sqrMagnitude;
            if (sqrHorizontalDistance < grabDist * grabDist
                && sqrVerticalDistance < grabDist * grabDist)
            {
                return true;
            }

            return false;
        }

        private bool IsItemReached(InternAI ai, Transform itemTransform)
        {
            float grabHelper = 0f;
            if (lowSpeedStartTime > 0f)
            {
                grabHelper = Time.time - lowSpeedStartTime;
                Debug.Log($"{ai.Npc.playerUsername} +stuckMultiplier:{grabHelper:F1} lowSpeedStartTime:{lowSpeedStartTime:F1}>0");
            }
            float grabDist = (ai.NpcController.Npc.grabDistance * PluginRuntimeProvider.Context.Config.InternSizeScale * 1.5f) + grabHelper;
            float sqrHorizontalDistance = Vector3.Scale(itemTransform.position - ai.Npc.transform.position, new Vector3(1f, 0, 1f)).sqrMagnitude;
            float sqrVerticalDistance = Vector3.Scale(itemTransform.position - (ai.Npc.transform.position + new Vector3(0, 1.7f, 0)), new Vector3(0, 1f, 0)).sqrMagnitude;
            // Close enough to item for grabbing
            if (sqrHorizontalDistance < grabDist * grabDist
                && sqrVerticalDistance < grabDist * grabDist)
            {
                Debug.Log($"{ai.Npc.playerUsername} grabDist:{grabDist:F1} grabHelper:{grabHelper:F1} sqrHorizontalDistance:{sqrHorizontalDistance:F1} lowSpeedStartTime:{lowSpeedStartTime:F1}");
                // Close enough from object
                return true;
            }

            //if (sqrHorizontalDistance > grabDist * grabDist)
            //    Debug.Log($"{ai.Npc.playerUsername} {context.TargetItem.itemProperties.itemName} {context.TargetItem.transform.position}, intern pos {ai.Npc.transform.position}, HorizontalDistance {Mathf.Sqrt(sqrHorizontalDistance)} > {grabDist} + {stuckCounter}");
            //if (sqrVerticalDistance > grabDist * grabDist)
            //    Debug.Log($"{ai.Npc.playerUsername} {context.TargetItem.itemProperties.itemName} {context.TargetItem.transform.position}, intern pos {ai.Npc.transform.position}, VertDistance {Mathf.Sqrt(sqrVerticalDistance)} > {grabDist} + {stuckCounter}");

            // Too far from object
            return false;
        }

        private bool IsCruiserReached(InternAI ai, VehicleController vehicle)
        {
            // Distance with cruiser (not with DJKPoint of cuiser)
            Vector3 internPos = new Vector3(ai.Npc.transform.position.x, 0f, ai.Npc.transform.position.z);
            Vector3 VehiclePos = new Vector3(vehicle.transform.position.x, 0f, vehicle.transform.position.z);
            float sqrHorizontalDistance = (internPos - VehiclePos).sqrMagnitude;
            if (sqrHorizontalDistance < Const.DISTANCE_TO_CRUISER * Const.DISTANCE_TO_CRUISER)
            {
                // Close enough
                return true;
            }

            if (sqrHorizontalDistance > Const.DISTANCE_CLOSE_ENOUGH_HOR * Const.DISTANCE_CLOSE_ENOUGH_HOR)
                Debug.Log($"{ai.Npc.playerUsername} currentPoint {VehiclePos}, intern pos {ai.Npc.transform.position}, HorizontalDistance {Mathf.Sqrt(sqrHorizontalDistance)} > {Const.DISTANCE_TO_CRUISER}");
            // Too far
            return false;
        }

        private void MoveToPosition(InternAI ai, Vector3 currentPoint)
        {
            if (CanRun)
            {
                float sqrHorizontalDistance = Vector3.Scale(currentPoint - ai.Npc.transform.position, new Vector3(1, 0, 1)).sqrMagnitude;
                float sqrVerticalDistance = Vector3.Scale(currentPoint - ai.Npc.transform.position, new Vector3(0, 1, 0)).sqrMagnitude;
                if (sqrHorizontalDistance > Const.DISTANCE_START_RUNNING * Const.DISTANCE_START_RUNNING
                     || sqrVerticalDistance > 0.3f * 0.3f)
                {
                    ai.NpcController.OrderToSprint();
                }
                else
                {
                    ai.NpcController.OrderToStopSprint();
                }
            }

            // Move to
            ai.NpcController.OrderToLookForward();

            ai.SetDestinationToPositionInternAI(currentPoint);
            if (DebugConst.DRAW_LINES)
            {
                DrawUtil.DrawLine(
                    ai.LineRendererUtil.GetLineRenderer(),
                    currentPoint,
                    currentPoint + new Vector3(0, 1.7f, 0),
                    Color.yellow);
            }

            ai.OrderAgentAndBodyMoveToDestination();

            if (ai.CurrentCommand == EnumCommandTypes.FollowPlayer)
            {
                ai.FollowCrouchIfCanDo();
                TryPlayCurrentStateVoiceAudio(ai);
            }
        }

        private void MoveAgressivelyToEnemy(InternAI ai, Transform enemyTransform)
        {
            ai.NpcController.OrderToSprint();
            ai.NpcController.OrderToLookForward();

            ai.SetDestinationToPositionInternAI(enemyTransform.position);
            ai.OrderAgentAndBodyMoveToDestination();

            // Voice
            HeldItem? weapon = ai.HeldItems.GetHeldWeaponAsHeldItem();
            if (weapon != null
                && weapon.IsWeapon)
            {
                if (weapon.IsMeleeWeapon)
                {
                    TryPlayAttackingStateVoiceAudio(ai, EnumVoicesState.AttackingWithMelee);
                }
                else if (weapon.IsRangedWeapon)
                {
                    TryPlayAttackingStateVoiceAudio(ai, EnumVoicesState.AttackingWithGun);
                }
            }
        }

        private EntranceTeleport? GetClosestEntrance(Vector3 internPos,
                                                     HashSet<EntranceTeleport> triedEntrances)
        {
            if (_entrancesTeleportArray == null)
            {
                if (StartOfRound.Instance == null
                    || StartOfRound.Instance.inShipPhase)
                {
                    return null;
                }

                Debug.Log($"GetClosestDoor trying to get doors array !");
                _entrancesTeleportArray = Object.FindObjectsByType<EntranceTeleport>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            }

            EntranceTeleport? closestEntrance = null;
            float closestDist = float.MaxValue;
            foreach (EntranceTeleport entrance in _entrancesTeleportArray)
            {
                if (entrance == null || triedEntrances.Contains(entrance))
                    continue;

                float dist = (entrance.entrancePoint.position - internPos).sqrMagnitude;
                if (dist < closestDist)
                {
                    closestDist = dist;
                    closestEntrance = entrance;
                }
            }
            if (closestEntrance != null)
                Debug.Log($"closest entrance = {closestEntrance.entrancePoint.transform.position}");

            return closestEntrance;
        }

        private EntranceResult TakeEntrance(InternAI ai, EntranceTeleport entrance)
        {
            if ((ai.Npc.transform.position - entrance.entrancePoint.position).sqrMagnitude >= Const.DISTANCE_TO_ENTRANCE * Const.DISTANCE_TO_ENTRANCE)
            {
                return EntranceResult.NotReached;
            }

            if (!entrance.FindExitPoint())
            {
                Debug.Log($"No exit point ! entrance {entrance.entrancePoint.position}");
                return EntranceResult.Failed;
            }

            ai.SyncTeleportIntern(entrance.exitScript.entrancePoint.position, !ai.isOutside, true);

            return EntranceResult.Success;
        }

        private void TryPlayCurrentStateVoiceAudio(InternAI ai)
        {
            // Priority state
            // Stop talking and voice new state
            ai.InternIdentity.Voice.TryPlayVoiceAudio(new PlayVoiceParameters()
            {
                VoiceState = EnumVoicesState.FollowingPlayer,
                CanTalkIfOtherInternTalk = false,
                WaitForCooldown = true,
                CutCurrentVoiceStateToTalk = false,
                CanRepeatVoiceState = true,

                ShouldSync = true,
                IsInternInside = ai.NpcController.Npc.isInsideFactory,
                AllowSwearing = PluginRuntimeProvider.Context.Config.AllowSwearing
            });
        }

        private void TryPlayAttackingStateVoiceAudio(InternAI ai, EnumVoicesState enumVoicesState)
        {
            ai.InternIdentity.Voice.TryPlayVoiceAudio(new PlayVoiceParameters()
            {
                VoiceState = enumVoicesState,
                CanTalkIfOtherInternTalk = true,
                WaitForCooldown = false,
                CutCurrentVoiceStateToTalk = true,
                CanRepeatVoiceState = true,

                ShouldSync = true,
                IsInternInside = ai.NpcController.Npc.isInsideFactory,
                AllowSwearing = PluginRuntimeProvider.Context.Config.AllowSwearing
            });
        }

        private float lowSpeedStartTime = -1f;
        private const float LowSpeedThreshold = 0.1f;
        private const float LowSpeedDuration = 2f;
        private bool IsMovingTooSlowly(InternAI ai)
        {
            if (!ai.agent.enabled || ai.agent.hasPath)
            {
                if (ai.NpcController.Speed >= LowSpeedThreshold)
                {
                    lowSpeedStartTime = -1f;
                    return false;
                }
            }

            //Debug.Log($"{(ai.agent.hasPath ? ai.agent.pathStatus.ToString() : "no path")}");
            if (lowSpeedStartTime < 0f)
                lowSpeedStartTime = Time.time;

            float elapsed = Time.time - lowSpeedStartTime;

            if (elapsed >= LowSpeedDuration)
            {
                Debug.Log($"{ai.Npc.playerUsername} Stuck for {elapsed:F1}s !");
                lowSpeedStartTime = -1f;
                return true;
            }

            Debug.Log($"{ai.Npc.playerUsername} Low speed for {elapsed:F1}s < {LowSpeedDuration}");
            return false;
        }

        private void DrawAgentPath(InternAI ai)
        {
            NavMeshAgent agent = ai.agent;

            if (!agent.hasPath)
                return;

            Vector3[] corners = agent.path.corners;
            for (int i = 0; i < corners.Length; i++)
            {
                Vector3 currentPoint = corners[i];

                DrawUtil.DrawLine(
                    ai.LineRendererUtil.GetLineRenderer(),
                    currentPoint,
                    currentPoint + new Vector3(0, 1f, 0),
                    Color.magenta);

                if (i < corners.Length - 1)
                {
                    DrawUtil.DrawLine(
                        ai.LineRendererUtil.GetLineRenderer(),
                        corners[i],
                        corners[i + 1],
                        Color.magenta);
                }
            }
        }

        private enum EntranceResult
        {
            NotReached,
            Success,
            Failed
        }
    }
}
