using LethalInternship.SharedAbstractions.Constants;
using LethalInternship.SharedAbstractions.Enums;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace LethalInternship.Core.Interns.AI.PointsOfInterest.InterestPoints
{
    public class VehicleInterestPoint : InterestPointBase
    {
        public VehicleController VehicleController => vehicleController;
        private VehicleController vehicleController;

        public override Transform? Transform => vehicleController.transform;
        public override Vector3 Point => GetVehiclePoint(vehicleController);
        public override Vector3? Offset => null;

        protected override IEnumerable<Type> IncompatibleTypes => new[] { typeof(PositionInterestPoint), typeof(ShipInterestPoint), typeof(GatheringInterestPoint) };
        public override EnumCommandTypes? CommandType => EnumCommandTypes.GoToVehicle;
        public override bool IsInvalid => vehicleController == null || vehicleController.carDestroyed;

        public VehicleInterestPoint(VehicleController vehicle)
        {
            this.vehicleController = vehicle;
        }

        public static Vector3 GetVehiclePoint(VehicleController vehicleController)
        {
            if (vehicleController == null)
            {
                return default(Vector3);
            }

            return vehicleController.transform.position;
        }

        public static Vector3 GetReachableAgentPoint(Vector3 agentPosition, VehicleController vehicleController)
        {
            Vector3 left = Const.LEFT_BACK_POS_CRUISER;
            Vector3 right = Const.RIGHT_BACK_POS_CRUISER;

            Vector3 vehiclePosition = vehicleController.transform.position;
            Quaternion vehicleRotation = vehicleController.transform.rotation;

            Vector3 leftWorld = vehiclePosition + vehicleRotation * left;
            Vector3 rightWorld = vehiclePosition + vehicleRotation * right;

            Vector3 closestPoint = Vector3.Distance(agentPosition, leftWorld) < Vector3.Distance(agentPosition, rightWorld)
                                    ? leftWorld
                                    : rightWorld;

            if (NavMesh.SamplePosition(closestPoint, out NavMeshHit hit, 2f, NavMesh.AllAreas))
                return hit.position;

            return closestPoint;
        }
    }
}
