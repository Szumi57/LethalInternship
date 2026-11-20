using LethalInternship.Core.BehaviorTree;
using LethalInternship.Core.Managers;
using UnityEngine;

namespace LethalInternship.Core.Interns.AI.BT.ActionNodes
{
    public class CheckForItemsInMapSimple : IBTAction
    {
        public BehaviourTreeStatus Action(BTContext context)
        {
            context.TargetItem = FirstItemInMap(context);
            return BehaviourTreeStatus.Success;
        }

        private GrabbableObject? FirstItemInMap(BTContext context)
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

                if (grabbableObject.itemProperties.itemName.StartsWith("clipboard"))
                {
                    // black listed for unloading from cruiser
                    continue;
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
