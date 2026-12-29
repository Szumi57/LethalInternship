using LethalInternship.Core.BehaviorTree;

namespace LethalInternship.Core.Interns.AI.BT.ActionNodes
{
    public class SetFallbackCommand : IBTAction
    {
        public BehaviourTreeStatus Action(BTContext context)
        {
            context.InternAI.SetFallbackCommand();
            return BehaviourTreeStatus.Success;
        }
    }
}
