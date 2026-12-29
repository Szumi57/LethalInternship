namespace LethalInternship.Core.UI.Rules
{
    [System.Serializable]
    public class CommandUIModeConfig
    {
        public CommandUIMode Mode;
        public CommandUILayout Layout;

        public CommandUIState State = new CommandUIState();
    }
}
