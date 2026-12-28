using LethalInternship.SharedAbstractions.Enums;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace LethalInternship.Core.Interns.AI.PointsOfInterest.InterestPoints
{
    public class ShipInterestPoint : InterestPointBase
    {
        private static Vector3 _localOffset = new Vector3(0f, 0f, -7f);

        public override Transform? Transform => HangarShipTransform;
        public override Vector3 Point => hangarShipTransform.position + hangarShipTransform.rotation * _localOffset;
        public override Vector3? Offset => _localOffset;

        public Transform HangarShipTransform => hangarShipTransform;
        private Transform hangarShipTransform;
        protected override IEnumerable<Type> IncompatibleTypes => new[] { typeof(PositionInterestPoint), typeof(VehicleInterestPoint), typeof(GatheringInterestPoint) };
        public override EnumCommandTypes? CommandType => EnumCommandTypes.GoToPosition;
        public override bool IsInvalid => hangarShipTransform == null;

        public ShipInterestPoint(Transform hangarShipTransform)
        {
            this.hangarShipTransform = hangarShipTransform;
        }

        public static Vector3 GetShipOffset()
        {
            return _localOffset;
        }
    }
}
