using GameNetcodeStuff;
using HarmonyLib;
using LethalInternship.SharedAbstractions.ManagerProviders;

namespace LethalInternship.Patches.GameEnginePatches
{
    [HarmonyPatch(typeof(AudioReverbTrigger))]
    public class AudioReverbTriggerPatch
    {
        [HarmonyPatch("ChangeAudioReverbForPlayer")]
        [HarmonyPrefix]
        public static bool ChangeAudioReverbForPlayer_Prefix(PlayerControllerB pScript)
        {
            if (!InternManagerProvider.IsReady)
                return true;

            return !InternManagerProvider.Instance.IsPlayerIntern(pScript);
        }
    }
}
