using LethalInternship.SharedAbstractions.Hooks.PluginLoggerHooks;

namespace LethalInternship.Core.Interns.AI.BT.ConditionNodes
{
    public class IsAutoDefense : IBTCondition
    {
        public bool Condition(BTContext context)
        {
            InternAI ai = context.InternAI;

            if (context.CurrentEnemy == null)
            {
                if (context.TurretWithLOS == null)
                    PluginLoggerHook.LogError?.Invoke("CanAttackEnemy Condition, CurrentEnemy is null");

                return false;
            }

            return true;
        }
    }
}
