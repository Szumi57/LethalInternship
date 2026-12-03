using HarmonyLib;
using LethalInternship.SharedAbstractions.ManagerProviders;

namespace LethalInternship.Patches.GameEnginePatches
{
    [HarmonyPatch(typeof(QuickMenuManager))]
    public class QuickMenuManagerPatch
    {
        [HarmonyPatch("AddUserToPlayerList")]
        [HarmonyPrefix]
        static bool AddUserToPlayerList_Prefix(int playerObjectId)
        {
            if (playerObjectId >= InternManagerProvider.Instance.IndexBeginOfInterns)
            {
                return false;
            }
            return true;
        }
    }
}
