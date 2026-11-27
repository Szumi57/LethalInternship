using LethalInternship.Core.CommandsSystem.Orders;
using LethalInternship.Core.Managers;
using LethalInternship.SharedAbstractions.CommandsSystem;
using LethalInternship.SharedAbstractions.Enums;
using LethalInternship.SharedAbstractions.Interns;
using System.Collections.Generic;

namespace LethalInternship.Core.CommandsSystem.Abilities
{
    public class SellItemsFromLocationAbility : Ability
    {
        private readonly EnumCommandTypes fromLocation;

        public override bool RequiresTargeting => false;

        public SellItemsFromLocationAbility(EnumCommandTypes dropLocation, IEnumerable<IInternIdentity> identities) : base(identities)
        {
            this.fromLocation = dropLocation;
        }

        public override void Activate()
        {
            switch (fromLocation)
            {
                case EnumCommandTypes.None:
                    break;
                case EnumCommandTypes.SellItemsInCruiser:
                    InternManager.Instance.ExecuteOrder(new SellItemsInCruiserOrder(IdentitiesToOrder));
                    break;
                case EnumCommandTypes.SellItemsInShip:
                    InternManager.Instance.ExecuteOrder(new SellItemsInShipOrder(IdentitiesToOrder));
                    break;
                //case EnumCommandTypes.SellItemsOnGatheringPoint:
                //    InternManager.Instance.ExecuteOrder(new SellItemsOnGatheringPointOrder(IdentitiesToOrder));
                //    break;
                case EnumCommandTypes.SellItemsOnMap:
                    InternManager.Instance.ExecuteOrder(new SellItemsOnMapOrder(IdentitiesToOrder));
                    break;
                case EnumCommandTypes.SellItemsInHands:
                    InternManager.Instance.ExecuteOrder(new SellItemsInHandsOrder(IdentitiesToOrder));
                    break;
            }
        }
    }
}
