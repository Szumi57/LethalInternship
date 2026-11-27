namespace LethalInternship.SharedAbstractions.Enums
{
    public enum EnumCommandTypes
    {
        None = 0,
        FollowPlayer,
        GoToVehicle,
        GoToPosition,
        WaitForCommand,
        ScavengingToShip,
        ScavengingToCruiser,
        ScavengingToGatheringPoint,
        GoFetchItem,
        Kill,
        DropAllItemsToShip,
        DropAllItemsOnGatheringPoint,
        DropAllItemsInCruiser,
        UnloadCruiser,
        UnloadGatheringPoint,
        SellItemsInCruiser,
        SellItemsInShip,
        //SellItemsOnGatheringPoint,
        SellItemsOnMap,
        SellItemsInHands,
    }
}
