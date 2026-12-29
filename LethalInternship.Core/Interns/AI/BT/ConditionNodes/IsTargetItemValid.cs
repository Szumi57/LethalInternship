using LethalInternship.Core.Managers;

namespace LethalInternship.Core.Interns.AI.BT.ConditionNodes
{
    public class IsTargetItemValid : IBTCondition
    {
        public bool Condition(BTContext context)
        {
            if (context.TargetItem == null)
            {
                return false;
            }
            if (!InternManager.Instance.IsGrabbableObjectGrabbable(context.TargetItem, forcePickUp: context.ForcePickup))
            {
                return false;
            }

            return true;
        }
    }
}
