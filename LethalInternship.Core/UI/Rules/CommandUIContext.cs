namespace LethalInternship.Core.UI.Rules
{
    public struct CommandUIContext
    {
        public CommandUIMode Mode;
        public CommandUILayout Layout;

        public bool ManagingInterns;
        public bool VehicleAvailable;
        public bool GatheringPointSet;
        public bool RestrictedLocation;

        public CommandUIContext(CommandUIMode mode, CommandUILayout layout, bool managingInterns, bool vehicleAvailable, bool gatheringPointSet, bool restrictedLocation)
        {
            Mode = mode;
            Layout = layout;
            ManagingInterns = managingInterns;
            VehicleAvailable = vehicleAvailable;
            GatheringPointSet = gatheringPointSet;
            RestrictedLocation = restrictedLocation;
        }

        public bool Equals(CommandUIContext other)
        {
            return Mode == other.Mode
                && Layout == other.Layout
                && ManagingInterns == other.ManagingInterns
                && VehicleAvailable == other.VehicleAvailable
                && GatheringPointSet == other.GatheringPointSet
                && RestrictedLocation == other.RestrictedLocation;
        }
    }
}
