using LethalInternship.Core.UI.Others;
using LethalInternship.SharedAbstractions.Constants;

namespace LethalInternship.Core.UI.Rules
{
    public static class CommandUIRules
    {
        public static CommandUIResult Evaluate(
            IVisibilityUI ui,
            CommandUIContext context)
        {
            if (ui.AlwaysActive)
                return new CommandUIResult(visible: true, interactable: true);

            CommandUIState uiState = ui.GetState(context.Mode, context.Layout);

            if (!uiState.Visible)
                return new CommandUIResult(visible: false, interactable: false);

            if (DebugConst.ALLOW_COMMANDS_ALWAYS)
                return new CommandUIResult(visible: true, interactable: true);

            if (!context.ManagingInterns)
            {
                return new CommandUIResult(
                    visible: true,
                    interactable: false,
                    UIConst.TOOLTIPBAR_NO_INTERNS_TO_MANAGE);
            }

            if (ui.RequiresVehicle
                && !context.VehicleAvailable)
            {
                return new CommandUIResult(
                    visible: true,
                    interactable: false,
                    UIConst.TOOLTIPBAR_NO_CRUISER);
            }

            if (ui.RequiresGatheringPoint
                && !context.GatheringPointSet)
            {
                return new CommandUIResult(
                    visible: true,
                    interactable: false,
                    UIConst.TOOLTIPBAR_NO_GATHERINGPOINT);
            }

            if (context.RestrictedLocation
                && !ui.AllowedInRestrictedLocation)
            {
                return new CommandUIResult(
                    visible: true,
                    interactable: false,
                    UIConst.TOOLTIPBAR_NOT_AVAILABLE);
            }

            return new CommandUIResult(visible: true,
                                       interactable: uiState.Interactable,
                                       tooltip: UIConst.TOOLTIPBAR_NOT_AVAILABLE);
        }
    }
}
