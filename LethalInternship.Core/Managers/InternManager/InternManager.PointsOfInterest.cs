using LethalInternship.Core.Interns.AI.PointsOfInterest;
using LethalInternship.Core.Interns.AI.PointsOfInterest.InterestPoints;
using LethalInternship.SharedAbstractions.Hooks.PluginLoggerHooks;
using LethalInternship.SharedAbstractions.Interns;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace LethalInternship.Core.Managers
{
    public partial class InternManager
    {
        public IPointOfInterest? GatheringPoint { get; private set; } = null;

        private List<IPointOfInterest> listPointOfInterest = new List<IPointOfInterest>();

        public void SetGatheringPoint(IPointOfInterest? point)
        {
            if (point == null
                && GatheringPoint != null)
            {
                GatheringPoint.TryRemoveInterestPointType(typeof(GatheringInterestPoint));
            }

            GatheringPoint = point;
        }

        #region Points of interest

        public bool CheckAndClearInvalidPointOfInterest(IPointOfInterest? pointOfInterest)
        {
            if (pointOfInterest != null && pointOfInterest.IsInvalid)
            {
                listPointOfInterest.Remove(pointOfInterest);
                return true;
            }

            return false;
        }

        public IPointOfInterest GetPointOfInterestOrNewPositionPoint(Vector3 pos)
        {
            return GetOrCreatePointOfInterest(keyPoint: pos, keyTransform: null, () => new PositionInterestPoint(pos));
        }

        public IPointOfInterest GetPointOfInterestOrNewVehiclePoint(VehicleController vehicleController)
        {
            return GetOrCreatePointOfInterest(keyPoint: null, keyTransform: vehicleController.transform, () => new VehicleInterestPoint(vehicleController));
        }

        public IPointOfInterest GetPointOfInterestOrNewShipPoint(Transform shipTransform)
        {
            return GetOrCreatePointOfInterest(keyPoint: null, keyTransform: shipTransform, () => new ShipInterestPoint(shipTransform));
        }

        public IPointOfInterest GetPointOfInterestOrNewGatheringPoint(Vector3 pos)
        {
            return GetOrCreatePointOfInterest(keyPoint: pos, keyTransform: null, () => new GatheringInterestPoint(pos));
        }

        private IPointOfInterest GetOrCreatePointOfInterest(Vector3? keyPoint,
                                                            Transform? keyTransform,
                                                            Func<IInterestPoint> interestPointFactory)
        {
            IPointOfInterest? pointOfInterest = null;
            foreach (var poi in listPointOfInterest)
            {
                if (poi.IsInvalid) continue;

                if (keyTransform != null
                    && poi.GetTransform() == keyTransform)
                {
                    pointOfInterest = poi;
                    break;
                }

                if (keyPoint != null
                    && poi.GetPoint() == keyPoint)
                {
                    pointOfInterest = poi;
                    break;
                }
            }

            if (pointOfInterest == null)
            {
                pointOfInterest = new PointOfInterest();
                listPointOfInterest.Add(pointOfInterest);
            }

            pointOfInterest.TryAddInterestPoint(interestPointFactory());

            PluginLoggerHook.LogDebug?.Invoke($"listPointOfInterest {listPointOfInterest.Count}");
            foreach (var point in listPointOfInterest)
            {
                PluginLoggerHook.LogDebug?.Invoke($"- POI :");
                foreach (var ip in point.GetListInterestPoints())
                    PluginLoggerHook.LogDebug?.Invoke($"       ip {ip.GetType()}");
            }
            return pointOfInterest;
        }

        #endregion
    }
}
