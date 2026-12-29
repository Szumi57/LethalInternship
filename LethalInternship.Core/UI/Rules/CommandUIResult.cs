namespace LethalInternship.Core.UI.Rules
{
    public struct CommandUIResult
    {
        public bool Visible;
        public bool Interactable;
        public string? Tooltip;

        public CommandUIResult(
            bool visible,
            bool interactable,
            string? tooltip = null)
        {
            Visible = visible;
            Interactable = interactable;
            Tooltip = tooltip;
        }
    }
}
