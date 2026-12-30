using HarmonyLib;
using LethalInternship.Patches.Utils;
using LethalInternship.SharedAbstractions.Constants;
using LethalInternship.SharedAbstractions.Hooks.PluginLoggerHooks;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;

namespace LethalInternship.Patches.GameEnginePatches
{
    [HarmonyPatch(typeof(RoundManager))]
    public class RoundManagerPatch
    {
        /// <summary>
        /// Patch for debug spawn bush spawn point
        /// </summary>
        [HarmonyPatch("LoadNewLevel")]
        [HarmonyPrefix]
        static bool LoadNewLevel_Postfix(RoundManager __instance)
        {
            if (!DebugConst.SPAWN_BUSH_WOLVES_FOR_DEBUG)
            {
                return true;
            }

            StartOfRound.Instance.currentLevel.moldStartPosition = 5;
            __instance.currentLevel.moldSpreadIterations = 5;
            PluginLoggerHook.LogDebug?.Invoke($"StartOfRound.Instance.currentLevel.moldStartPosition {StartOfRound.Instance.currentLevel.moldStartPosition}");
            PluginLoggerHook.LogDebug?.Invoke($"__instance.currentLevel.moldSpreadIterations {__instance.currentLevel.moldSpreadIterations}");

            return true;
        }

        [HarmonyPatch("GenerateNewFloor")]
        [HarmonyPrefix]
        static void GenerateNewFloor_Postfix(RoundManager __instance)
        {
            if (!DebugConst.SPAWN_MINESHAFT_FOR_DEBUG)
            {
                return;
            }

            IntWithRarity intWithRarity;
            for (int i = 0; i < __instance.currentLevel.dungeonFlowTypes.Length; i++)
            {
                intWithRarity = __instance.currentLevel.dungeonFlowTypes[i];
                // Factory
                if (intWithRarity.id == 0)
                {
                    intWithRarity.rarity = 0;
                }
                // Manor
                if (intWithRarity.id == 1)
                {
                    intWithRarity.rarity = 0;
                }
                // Cave
                if (intWithRarity.id == 4)
                {
                    intWithRarity.rarity = 300;
                }
                PluginLoggerHook.LogDebug?.Invoke($"dungeonFlowTypes {intWithRarity.id} {intWithRarity.rarity}");
            }
        }

        [HarmonyPatch("UnloadSceneObjectsEarly")]
        [HarmonyTranspiler]
        static IEnumerable<CodeInstruction> UnloadSceneObjectsEarly_Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            var startIndex = -1;
            var codes = new List<CodeInstruction>(instructions);

            // ----------------------------------------------------------------------
            for (var i = 0; i < codes.Count - 4; i++)
            {
                if (codes[i].ToString().StartsWith("ldloc.0") // 21
                    && codes[i + 1].ToString().StartsWith("ldloc.3")
                    && codes[i + 2].ToString().StartsWith("ldelem.ref")
                    && codes[i + 3].ToString().StartsWith("ldfld Unity.Netcode.NetworkObject EnemyAI::thisNetworkObject")
                    && codes[i + 4].ToString().StartsWith("callvirt bool Unity.Netcode.NetworkObject::get_IsSpawned()"))
                {
                    startIndex = i;
                    break;
                }
            }
            if (startIndex > -1)
            {
                codes[startIndex].opcode = OpCodes.Nop;
                codes[startIndex].operand = null;

                List<CodeInstruction> codesToAdd = new List<CodeInstruction>
                {
                    new CodeInstruction(OpCodes.Ldloc_0),
                    new CodeInstruction(OpCodes.Ldloc_3),
                    new CodeInstruction(OpCodes.Ldelem_Ref),
                    new CodeInstruction(OpCodes.Call, PatchesUtil.IsEnemyAIInternMethod),
                    new CodeInstruction(OpCodes.Brtrue_S, codes[41].labels[0]), // label 4 loop add i++

                    new CodeInstruction(OpCodes.Ldloc_0) // continue code for loop get network object etc
                };
                codes.InsertRange(startIndex + 1, codesToAdd);

                startIndex = -1;
            }
            else
            {
                PluginLoggerHook.LogError?.Invoke($"LethalInternship.Patches.GameEnginePatches.RoundManagerPatch.UnloadSceneObjectsEarly_Transpiler could not ignore interns when despawning enemies.");
            }

            return codes.AsEnumerable();
        }

        [HarmonyPatch("DespawnPropsAtEndOfRound")]
        [HarmonyTranspiler]
        static IEnumerable<CodeInstruction> DespawnPropsAtEndOfRound_Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            var startIndex = -1;
            var codes = new List<CodeInstruction>(instructions);

            // ----------------------------------------------------------------------
            for (var i = 0; i < codes.Count - 8; i++)
            {
                if (codes[i].ToString().StartsWith("ldstr") // 201
                    && codes[i + 1].ToString().StartsWith("call static void UnityEngine.Debug::Log")
                    && codes[i + 8].ToString().StartsWith("callvirt void Unity.Netcode.NetworkObject::Despawn"))
                {
                    startIndex = i;
                    break;
                }
            }
            if (startIndex > -1)
            {
                List<CodeInstruction> codesToAdd = new List<CodeInstruction>
                {
                    new CodeInstruction(OpCodes.Ldloc_0),
                    new CodeInstruction(OpCodes.Ldloc_S, 9),
                    new CodeInstruction(OpCodes.Ldelem_Ref),
                    new CodeInstruction(OpCodes.Call, PatchesUtil.IsGrabbableObjectPropsOfInternMethod),
                    new CodeInstruction(OpCodes.Brtrue_S, codes[startIndex+46].labels[0]), // Label19 loop array of grabbable objects add i++
                };
                codes.InsertRange(startIndex, codesToAdd);

                startIndex = -1;
            }
            else
            {
                PluginLoggerHook.LogError?.Invoke($"LethalInternship.Patches.GameEnginePatches.RoundManagerPatch.DespawnPropsAtEndOfRound_Transpiler could not ignore grabbable bodies of interns when despawning props.");
            }

            return codes.AsEnumerable();
        }
    }
}
