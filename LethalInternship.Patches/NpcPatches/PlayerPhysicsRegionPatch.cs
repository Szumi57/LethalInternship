using GameNetcodeStuff;
using HarmonyLib;
using LethalInternship.SharedAbstractions.Interns;
using LethalInternship.SharedAbstractions.ManagerProviders;
using System.Collections.Generic;
using UnityEngine;

namespace LethalInternship.Patches.NpcPatches
{
    [HarmonyPatch(typeof(PlayerPhysicsRegion))]
    public class PlayerPhysicsRegionPatch
    {
        private static Dictionary<PlayerPhysicsRegion, Dictionary<IInternAI, float>> internTimers = new Dictionary<PlayerPhysicsRegion, Dictionary<IInternAI, float>>();
        private static List<IInternAI> toRemove = new List<IInternAI>();

        [HarmonyPatch("OnTriggerStay")]
        [HarmonyPrefix]
        static bool OnTriggerStay_PreFix(PlayerPhysicsRegion __instance, Collider other)
        {
            if (!InternManagerProvider.IsReady)
                return true;

            // Ragdoll ?
            if (other.gameObject.layer == 20
                && other.gameObject.name == "spine.002")
            {
                DeadBodyInfo deadBody = other.gameObject.GetComponent<DeadBodyInfo>();
                if (deadBody == null)
                {
                    Debug.Log($"- PlayerPhysicsRegionPatch OnTriggerStay_PreFix dead body null ? other {other.transform.name}");
                }
                else if (!deadBody.isParentedToPhysicsRegion)
                {
                    deadBody.SetPhysicsParent(__instance.physicsTransform, __instance.physicsCollider);
                    Debug.Log($"+ PlayerPhysicsRegionPatch OnTriggerStay_PreFix dead body SetPhysicsParent {__instance.physicsTransform.name}");
                }
                return false;
            }

            if (!other.gameObject.CompareTag("Player"))
                return true;

            PlayerControllerB playerControllerB = other.gameObject.GetComponent<PlayerControllerB>();
            if (playerControllerB == null)
                return true;

            IInternAI? internAI = InternManagerProvider.Instance.GetInternAI((int)playerControllerB.playerClientId);
            if (internAI == null)
                return true;

            if (!internTimers.TryGetValue(__instance, out var interns))
            {
                interns = new Dictionary<IInternAI, float>();
                internTimers[__instance] = interns;
            }
            interns[internAI] = Time.time;

            if (internAI.NpcController.CurrentInternPhysicsRegions.Contains(__instance))
            {
                internAI.NpcController.CurrentInternPhysicsRegions.Add(__instance);
                Debug.Log($"+ PlayerPhysicsRegionPatch OnTriggerStay_PreFix add physics region {__instance.physicsTransform.name} for {internAI.Npc.playerUsername}");
            }

            return false;
        }

        [HarmonyPatch("Update")]
        [HarmonyPrefix]
        static bool Update_PreFix(PlayerPhysicsRegion __instance)
        {
            if (!InternManagerProvider.IsReady)
                return true;

            if (!internTimers.TryGetValue(__instance, out var interns))
                return true;

            float now = Time.time;

            toRemove.Clear();
            foreach (var entry in interns)
            {
                if (now - entry.Value > 0.15f)
                    toRemove.Add(entry.Key);
            }
            foreach (var intern in toRemove)
            {
                interns.Remove(intern);
                intern.NpcController.CurrentInternPhysicsRegions.Remove(__instance);
                Debug.Log($"- PlayerPhysicsRegionPatch Update_PreFix remove physics region {__instance.physicsTransform.name} for {intern.Npc.playerUsername}");
            }

            if (interns.Count == 0)
                internTimers.Remove(__instance);

            return true;
        }

        [HarmonyPatch("OnDestroy")]
        [HarmonyPostfix]
        static void OnDestroy_PostFix(PlayerPhysicsRegion __instance)
        {
            if (!InternManagerProvider.IsReady)
                return;

            foreach (IInternAI internAI in InternManagerProvider.Instance.AllInternAIs)
            {
                if (internAI == null
                    || internAI.NpcController == null
                    || internAI.Npc == null)
                    continue;

                if (internAI.NpcController.CurrentInternPhysicsRegions.Contains(__instance))
                {
                    Debug.Log($"PlayerPhysicsRegionPatch OnDestroy_PostFix removing PlayerPhysicsRegion {__instance.physicsTransform.name} on {internAI.Npc.playerUsername}");
                    internAI.NpcController.CurrentInternPhysicsRegions.Remove(__instance);
                }
            }
        }
    }
}
