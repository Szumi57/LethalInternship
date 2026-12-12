using GameNetcodeStuff;

namespace LethalInternship.SharedAbstractions.Interns
{
    /// <summary>
    /// Pilot class of the body <c>PlayerControllerB</c> of the intern.
    /// </summary>
    public interface IRagdollInternBody
    {
        void Init(RagdollGrabbableObject ragdollGrabbableObject);
        void SetGrabbedBy(PlayerControllerB playerGrabberController,
                          DeadBodyInfo deadBodyInfo,
                          int idPlayerHolder);
        void Hide();
        void SetFreeRagdoll(DeadBodyInfo deadBodyInfo);
        float GetWeight();
        DeadBodyInfo? GetDeadBodyInfo();
        bool IsRagdollValid();
        bool IsRagdollBodyHeld();
        bool IsRagdollBodyHeldByPlayer(int idPlayer);
        PlayerControllerB GetPlayerHolder();
        bool IsRagdollEnabled();
    }
}
