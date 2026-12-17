using LethalInternship.Core.BehaviorTree;
using LethalInternship.Core.Managers;
using LethalInternship.SharedAbstractions.Constants;
using UnityEngine;

namespace LethalInternship.Core.Interns.AI.BT.ActionNodes
{
    public class CheckForItemsNearGatheringPoint : IBTAction
    {
        public BehaviourTreeStatus Action(BTContext context)
        {
            GrabbableObject? item = FirstItemNearGatheringPoint(context);
            if (item == null)
            {
                context.InternAI.SetCommandFeedback(SharedAbstractions.Enums.EnumTempCommandFeedback.NoItemFound);
                return BehaviourTreeStatus.Failure;
            }
            context.SetDestination(item: item);

            return BehaviourTreeStatus.Success;
        }

        private GrabbableObject? FirstItemNearGatheringPoint(BTContext context)
        {
            if (InternManager.Instance.GatheringPoint == null)
                return null;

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

                // Object not near gathering point
                Vector3 gatheringPointPos = InternManager.Instance.GatheringPoint.GetPoint();
                if ((gatheringPointPos - grabbableObject.transform.position).sqrMagnitude >= Const.GATHERING_POINT_RANGE * Const.GATHERING_POINT_RANGE)
                {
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
