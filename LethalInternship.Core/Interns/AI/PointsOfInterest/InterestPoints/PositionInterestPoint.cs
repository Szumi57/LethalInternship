using LethalInternship.SharedAbstractions.Enums;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace LethalInternship.Core.Interns.AI.PointsOfInterest.InterestPoints
{
    public class PositionInterestPoint : InterestPointBase
    {
        public override Transform? Transform => null;
        public override Vector3 Point => position;
        public override Vector3? Offset => null;


        private Vector3 position;
        protected override IEnumerable<Type> IncompatibleTypes => new[] { typeof(VehicleInterestPoint), typeof(ShipInterestPoint) };
        public override EnumCommandTypes? CommandType => EnumCommandTypes.GoToPosition;

        public override bool IsInvalid => false;

        public PositionInterestPoint(Vector3 position)
        {
            this.position = position;
        }
    }
}
