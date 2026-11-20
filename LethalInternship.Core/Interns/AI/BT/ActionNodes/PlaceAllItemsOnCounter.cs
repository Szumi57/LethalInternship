using LethalInternship.Core.BehaviorTree;
using LethalInternship.Core.Managers;
using LethalInternship.SharedAbstractions.Enums;
using LethalInternship.SharedAbstractions.Hooks.PluginLoggerHooks;

namespace LethalInternship.Core.Interns.AI.BT.ActionNodes
{
    public class PlaceAllItemsOnCounter : IBTAction
    {
        public BehaviourTreeStatus Action(BTContext context)
        {
            InternAI ai = context.InternAI;

            if (ai.AreHandsFree())
            {
                PluginLoggerHook.LogDebug?.Invoke($"{ai.Npc.playerUsername} PlaceAllItemsOnCounter action ended, no item held -> SetCommandToFollowPlayer");
                ai.SetCommandToFollowPlayer(playVoice: false);
                return BehaviourTreeStatus.Success;
            }

            EnumOptionsGetItems options = EnumOptionsGetItems.IgnoreWeapon;
            DepositItemsDesk? desk = InternManager.Instance.GetDepositItemsDesk();
            if (desk != null)
            {
                ai.DropAllItemsOnCounter(options,
                                         desk,
                                         waitBetweenItems: true);
            }

            return BehaviourTreeStatus.Success;
        }
    }
}
