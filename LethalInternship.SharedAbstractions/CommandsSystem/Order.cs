using LethalInternship.SharedAbstractions.Interns;
using System.Collections.Generic;

namespace LethalInternship.SharedAbstractions.CommandsSystem
{
    public abstract class Order
    {
        public IReadOnlyList<IInternIdentity> IdentitiesToOrder { get; }
        public bool UseIdentities { get; }

        protected Order(IReadOnlyList<IInternIdentity> identities, bool useIdentities = true)
        {
            IdentitiesToOrder = identities;
            UseIdentities = useIdentities;
        }

        public abstract void ApplyTo(IInternAI intern);
    }
}
