namespace LethalInternship.Core.Interns.AI.BT.ConditionNodes
{
    public class HasItem : IBTCondition
    {
        public bool Condition(BTContext context)
        {
            return !context.InternAI.AreHandsFree();
        }
    }
}
