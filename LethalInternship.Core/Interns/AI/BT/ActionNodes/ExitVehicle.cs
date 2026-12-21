using LethalInternship.Core.BehaviorTree;
using LethalInternship.Core.Managers;
using LethalInternship.SharedAbstractions.Constants;
using LethalInternship.SharedAbstractions.Enums;
using LethalInternship.SharedAbstractions.Hooks.PluginLoggerHooks;
using UnityEngine;
using UnityEngine.AI;

namespace LethalInternship.Core.Interns.AI.BT.ActionNodes
{
    public class ExitVehicle : IBTAction
    {
        public BehaviourTreeStatus Action(BTContext context)
        {
            InternAI ai = context.InternAI;

            if (!ai.NpcController.IsControllerInCruiser) // already exited
            {
                return BehaviourTreeStatus.Failure;
            }

            if (ai.CurrentCommand == EnumCommandTypes.GoToVehicle
                || ai.CurrentCommand == EnumCommandTypes.ScavengingToCruiser
                || ai.CurrentCommand == EnumCommandTypes.DropAllItemsInCruiser
                || (ai.CurrentCommand == EnumCommandTypes.UnloadCruiser && context.TargetItem != null)
                || (ai.CurrentCommand == EnumCommandTypes.FollowPlayer && ai.targetPlayer.inVehicleAnimation)) // need to stay in
            {
                return BehaviourTreeStatus.Failure;
            }

            if (ai.DropAllObjectsCoroutineRunning)
            {
                PluginLoggerHook.LogDebug?.Invoke("// No ExitVehicle, intern still dropping items");
                return BehaviourTreeStatus.Running;
            }

            VehicleController? vehicleController = InternManager.Instance.VehicleController;
            if (vehicleController == null)
            {
                PluginLoggerHook.LogError?.Invoke("ExitVehicle action, vehicleController is null !");
                return BehaviourTreeStatus.Failure;
            }

            Vector3 exitPointInternCruiser = vehicleController.transform.position + vehicleController.transform.rotation * GetNextRandomEntryPosCruiser();
            NavMeshHit hitEnd;
            if (NavMesh.SamplePosition(exitPointInternCruiser, out hitEnd, 2f, NavMesh.AllAreas))
            {
                PluginLoggerHook.LogDebug?.Invoke("-> ExitVehicle use SamplePosition");
                exitPointInternCruiser = hitEnd.position;
            }

            // Exit vehicle cruiser
            ai.SyncTeleportInternVehicle(exitPointInternCruiser, enteringVehicle: false, vehicleController);
            vehicleController.SetVehicleCollisionForPlayer(true, ai.NpcController.Npc);

            if (ai.NpcController.Npc.isCrouching)
            {
                ai.NpcController.OrderToToggleCrouch();
            }

            return BehaviourTreeStatus.Success;
        }

        private Vector3 GetNextRandomEntryPosCruiser()
        {
            float x = Random.Range(Const.LEFT_BACK_POS_CRUISER.x, Const.RIGHT_BACK_POS_CRUISER.x);

            return new Vector3(x, Const.LEFT_BACK_POS_CRUISER.y, Const.LEFT_BACK_POS_CRUISER.z);
        }
    }
}
