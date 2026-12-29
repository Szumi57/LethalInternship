using LethalInternship.Core.BehaviorTree;
using LethalInternship.Core.Managers;
using LethalInternship.Core.Utils;
using LethalInternship.SharedAbstractions.Constants;
using LethalInternship.SharedAbstractions.Enums;
using LethalInternship.SharedAbstractions.Parameters;
using LethalInternship.SharedAbstractions.PluginRuntimeProvider;
using System.Collections.Generic;
using UnityEngine;

namespace LethalInternship.Core.Interns.AI.BT.ActionNodes
{
    public class CheckForItemsInRange : IBTAction
    {
        private int itemIndex = 0;
        private List<GrabbableObject> itemsToCheck = new List<GrabbableObject>();
        private GrabbableObject? itemToGrabInRange = null;

        public BehaviourTreeStatus Action(BTContext context)
        {
            if (InternManager.Instance.CanSellInCurrentMoon())
            {
                return BehaviourTreeStatus.Failure;
            }

            InternAI ai = context.InternAI;
            context.ForcePickup = false;

            if (itemToGrabInRange != context.TargetItem)
            {
                itemToGrabInRange = null;
            }

            if (itemToGrabInRange != null)
            {
                if (InternManager.Instance.IsGrabbableObjectGrabbable(itemToGrabInRange, context.ForcePickup))
                    return BehaviourTreeStatus.Success;

                Debug.Log($"--------- {ai.Npc.playerUsername} CheckForItemsInRange itemToGrabInRange {itemToGrabInRange} not grabbable !!!! itemsToCheck.Count {itemsToCheck.Count}");
                itemsToCheck.Clear();
            }

            if (itemsToCheck.Count == 0)
            {
                itemToGrabInRange = null;
                itemIndex = 0;

                LookingForItemsToGrabInRange(ai, context.ForcePickup);
                Vector3 aiPos = ai.transform.position;
                itemsToCheck.Sort((a, b) => // Sort without linq
                {
                    float da = (a.transform.position - aiPos).sqrMagnitude;
                    float db = (b.transform.position - aiPos).sqrMagnitude;
                    return da.CompareTo(db);
                });

                if (itemsToCheck.Count == 0)
                {
                    return BehaviourTreeStatus.Failure;
                }
            }

            // We checked everything in range
            if (itemIndex >= itemsToCheck.Count)
            {
                itemIndex = 0;
                itemsToCheck.Clear();
                return BehaviourTreeStatus.Failure;
            }

            // Check item
            GrabbableObject itemToGrab = itemsToCheck[itemIndex++];
            if (context.HasTriedItem(itemToGrab))
            {
                Debug.Log($"-- {ai.Npc.playerUsername} CheckForItemsInRange HasTriedItem {itemToGrab.itemProperties.itemName}");
                return BehaviourTreeStatus.Running;
            }
            else
            {
                context.SetDestination(item: itemToGrab);
                itemToGrabInRange = itemToGrab;
                itemsToCheck.Clear();
                Debug.Log($"++R {ai.Npc.playerUsername} CheckForItemsInRange target item {context.TargetItem}");
                TryPlayFoundLootVoiceAudio(ai);
                return BehaviourTreeStatus.Success;
            }
        }

        /// <summary>
        /// Check all object array
        /// if intern is close and can see an item to grab.
        /// </summary>
        /// <returns><c>GrabbableObject</c>GrabbableObject to try to grab</returns>
        private void LookingForItemsToGrabInRange(InternAI ai, bool forcePickup = false)
        {
            itemsToCheck.Clear();
            var grabbableObjectsList = InternManager.Instance.GetGrabbableObjectsList();
            for (int i = 0; i < grabbableObjectsList.Count; i++)
            {
                GameObject gameObject = grabbableObjectsList[i];
                if (gameObject == null)
                {
                    continue;
                }

                // Object not outside when ai inside and vice versa
                Vector3 gameObjectPosition = gameObject.transform.position;
                if (ai.isOutside && gameObjectPosition.y < -100f)
                {
                    continue;
                }
                else if (!ai.isOutside && gameObjectPosition.y > -80f)
                {
                    continue;
                }

                // Object in range ?
                float sqrDistanceEyeGameObject = (gameObjectPosition - ai.eye.position).sqrMagnitude;
                if (sqrDistanceEyeGameObject > Const.INTERN_OBJECT_RANGE * Const.INTERN_OBJECT_RANGE)
                {
                    continue;
                }

                // Black listed ? 
                if (InternManager.Instance.IsGrabbableObjectBlackListed(gameObject))
                {
                    continue;
                }

                // Get grabbable object infos
                GrabbableObject? grabbableObject = gameObject.GetComponent<GrabbableObject>();
                if (grabbableObject == null)
                {
                    continue;
                }

                // Grabbable object ?
                if (!InternManager.Instance.IsGrabbableObjectGrabbable(grabbableObject, forcePickup))
                {
                    continue;
                }

                // Object close to awareness distance ?
                DrawUtil.DrawLine(ai.LineRendererUtil.GetLineRenderer(), ai.eye.position, gameObjectPosition, Color.green);
                if (sqrDistanceEyeGameObject < Const.INTERN_OBJECT_AWARNESS * Const.INTERN_OBJECT_AWARNESS)
                {
                    //PluginLoggerHook.LogDebug?.Invoke($"awareness {grabbableObject.name}");
                }
                // Object visible ?
                else if (!Physics.Linecast(ai.eye.position, gameObjectPosition, 134217984))
                {
                    Vector3 to = gameObjectPosition - ai.eye.position;
                    if (Vector3.Angle(ai.eye.forward, to) < Const.INTERN_FOV)
                    {
                        // Object in FOV
                        //PluginLoggerHook.LogDebug?.Invoke($"LOS {grabbableObject.name}");
                    }
                    else
                    {
                        // Object not in FOV
                        continue;
                    }
                }
                else
                {
                    // Object not in line of sight
                    continue;
                }

                itemsToCheck.Add(grabbableObject);
            }
        }

        private void TryPlayFoundLootVoiceAudio(InternAI ai)
        {
            // Default states, wait for cooldown and if no one is talking close
            ai.InternIdentity.Voice.TryPlayVoiceAudio(new PlayVoiceParameters()
            {
                VoiceState = EnumVoicesState.FoundLoot,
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
