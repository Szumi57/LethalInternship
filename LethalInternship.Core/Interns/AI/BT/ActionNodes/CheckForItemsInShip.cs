using LethalInternship.Core.BehaviorTree;
using LethalInternship.Core.Managers;
using UnityEngine;

namespace LethalInternship.Core.Interns.AI.BT.ActionNodes
{
    public class CheckForItemsInShip : IBTAction
    {
        public BehaviourTreeStatus Action(BTContext context)
        {
            GrabbableObject? item = FirstItemInShip(context);
            if (item == null)
            {
                context.InternAI.SetCommandFeedback(SharedAbstractions.Enums.EnumTempCommandFeedback.NoItemFound);
                return BehaviourTreeStatus.Failure;
            }
            context.SetDestination(item: item);

            return BehaviourTreeStatus.Success;
        }

        private GrabbableObject? FirstItemInShip(BTContext context)
        {
            var grabbableObjectsList = InternManager.Instance.GetGrabbableObjectsList();
            for (int i = 0; i < grabbableObjectsList.Count; i++)
            {
                GameObject gameObject = grabbableObjectsList[i];
                if (gameObject == null)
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

                // Object not isInShipRoom
                if (!grabbableObject.isInShipRoom)
                {
                    continue; // not in ship
                }

                // Grabbable object ?
                context.ForcePickup = true;
                if (!InternManager.Instance.IsGrabbableObjectGrabbable(grabbableObject, forcePickUp: context.ForcePickup))
                {
                    continue;
                }

                return grabbableObject;
            }

            return null;
        }
    }
}
