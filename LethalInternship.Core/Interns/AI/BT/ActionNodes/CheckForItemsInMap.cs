using LethalInternship.Core.BehaviorTree;
using LethalInternship.Core.Managers;
using LethalInternship.SharedAbstractions.Enums;
using LethalInternship.SharedAbstractions.Parameters;
using LethalInternship.SharedAbstractions.PluginRuntimeProvider;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = System.Random;

namespace LethalInternship.Core.Interns.AI.BT.ActionNodes
{
    public class CheckForItemsInMap : IBTAction
    {
        private List<int> randomIndices = new List<int>();
        private List<GrabbableObject> itemsToCheck = new List<GrabbableObject>();

        private int itemIndex = 0;

        public BehaviourTreeStatus Action(BTContext context)
        {
            InternAI ai = context.InternAI;
            context.ForcePickup = false;

            if (context.TargetItem != null)
            {
                if (InternManager.Instance.IsGrabbableObjectGrabbable(context.TargetItem, context.ForcePickup))
                    return BehaviourTreeStatus.Success;

                //itemsToCheck.Clear();
            }

            if (context.NewScavenging)
            {
                itemsToCheck.Clear();
                context.NewScavenging = false;
            }

            if (itemsToCheck.Count == 0)
            {
                itemIndex = 0;
                InternManager.Instance.LookingForItemsToGrabInMap(itemsToCheck, context.ForcePickup);
                // for (int i = 0; i < itemsToCheck.Count; i++) { Debug.Log($"{ai.Npc.playerUsername} itemsToCheck[{i}] ? {itemsToCheck[i].itemProperties.itemName}"); }

                if (itemsToCheck.Count == 0)
                {
                    ai.TryPlayCantDoCommandVoiceAudio();
                    ai.SetCommandFeedback(EnumTempCommandFeedback.NoItemsLeftToGrab);
                    return BehaviourTreeStatus.Failure;
                }
                else
                {
                    // Use random indexes
                    randomIndices = Enumerable.Range(0, itemsToCheck.Count).ToList();

                    // Randomize indexes
                    Random rng = new Random();
                    for (int i = itemsToCheck.Count - 1; i > 0; i--)
                    {
                        int j = rng.Next(i + 1);
                        (randomIndices[i], randomIndices[j]) = (randomIndices[j], randomIndices[i]);
                    }
                }
            }

            // We checked everything
            if (itemIndex >= itemsToCheck.Count)
            {
                Debug.Log($"??M {ai.Npc.playerUsername} CheckForItemsInMap Failure NOTHING more grabbable on map");
                ai.TryPlayCantDoCommandVoiceAudio();
                ai.SetCommandFeedback(EnumTempCommandFeedback.NoItemsLeftToGrab);
                return BehaviourTreeStatus.Failure;
            }

            // Check item
            GrabbableObject itemToGrab = itemsToCheck[randomIndices[itemIndex++]];
            if (context.HasTriedItem(itemToGrab))
            {
                Debug.Log($"-- {ai.Npc.playerUsername} CheckForItemsInMap HasTriedItem {itemToGrab.itemProperties.itemName} {itemToGrab.transform.position}");
                return BehaviourTreeStatus.Running;
            }
            else
            {
                context.SetDestination(item: itemToGrab);
                Debug.Log($"-- {ai.Npc.playerUsername} CheckForItemsInMap new target item : {context.TargetItem!.itemProperties.itemName}");
                return BehaviourTreeStatus.Success;
            }
        }

        private void TryPlayNowScavengingVoiceAudio(InternAI ai)
        {
            // Default states, wait for cooldown and if no one is talking close
            ai.InternIdentity.Voice.TryPlayVoiceAudio(new PlayVoiceParameters()
            {
                VoiceState = EnumVoicesState.NowScavenging,
                CanTalkIfOtherInternTalk = false,
                WaitForCooldown = false,
                CutCurrentVoiceStateToTalk = true,
                CanRepeatVoiceState = false,

                ShouldSync = true,
                IsInternInside = ai.NpcController.Npc.isInsideFactory,
                AllowSwearing = PluginRuntimeProvider.Context.Config.AllowSwearing
            });
        }
    }
}
