using LethalInternship.Core.UI.Rules;

namespace LethalInternship.Core.UI.Others
{
    public interface IVisibilityUI
    {
        bool AlwaysActive { get; }

        bool RequiresVehicle { get; }
        bool RequiresGatheringPoint { get; }
        bool AllowedInRestrictedLocation { get; }

        CommandUIState GetState(CommandUIMode mode, CommandUILayout layout);
        void ApplyState(CommandUIResult result);
    }
}
