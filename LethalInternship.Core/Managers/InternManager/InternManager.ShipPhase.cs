using System;
using UnityEngine;

namespace LethalInternship.Core.Managers
{
    public partial class InternManager
    {
        public Action? OnShipInSpace { get { return onShipInSpace; } set { onShipInSpace = value!; } }
        public Action? OnShipLeaving { get { return onShipLeaving; } set { onShipLeaving = value!; } }
        public Action? OnShipLanding { get { return onShipLanding; } set { onShipLanding = value!; } }
        public Action? OnShipLanded { get { return onShipLanded; } set { onShipLanded = value!; } }

        private Action onShipInSpace = null!;
        private Action onShipLeaving = null!;
        private Action onShipLanding = null!;
        private Action onShipLanded = null!;

        public Transform? ShipTransform
        {
            get
            {
                if (shipTransform == null)
                {
                    shipTransform = GameObject.Find("HangarShip").GetComponent<Transform>();
                }
                return shipTransform;
            }
        }
        private Transform? shipTransform = null!;

        private const float ShipLeavingDuration = 3f;

        private float leavingTimer;

        private bool wasInShipPhase;
        private bool wasShipLeaving;
        private bool wasShipLanded;

        private bool isShipReachable;

        private void UpdateShipReachability()
        {
            StartOfRound sor = StartOfRound.Instance;

            // landing detection
            if (wasInShipPhase && !sor.inShipPhase)
            {
                onShipLanding?.Invoke();
            }
            // In space detection
            if (!wasInShipPhase && sor.inShipPhase)
            {
                onShipInSpace?.Invoke();
            }

            // Taking off detection
            if (!wasShipLeaving && sor.shipIsLeaving)
            {
                leavingTimer = Time.time + ShipLeavingDuration;
                onShipLeaving?.Invoke();
            }

            // Landed detection
            if (!wasShipLanded && sor.shipHasLanded)
            {
                onShipLanded?.Invoke();
            }

            wasInShipPhase = sor.inShipPhase;
            wasShipLeaving = sor.shipIsLeaving;
            wasShipLanded = sor.shipHasLanded;

            // Taking off priority
            if (sor.shipIsLeaving)
            {
                isShipReachable = Time.time < leavingTimer;
                return;
            }

            // In space or landing
            if (sor.inShipPhase
                || !sor.shipHasLanded)
            {
                isShipReachable = false;
                return;
            }

            // Landed
            isShipReachable = true;
        }

        public bool IsShipReachable()
        {
            return isShipReachable;
        }

        private void OnShipInSpaceHandler()
        {
            Debug.Log("OnShipInSpaceHandler ?????????????????????????");
            GameObject.Destroy(_debugRendererShipObject);
            _shipGrid = null!;

            GlobalCommandServerRpc(SharedAbstractions.Enums.EnumInputAction.GoToShip);
            _entrancesTeleportArray = null!;
        }

        private void OnShipLeavingHandler()
        {
            Debug.Log("OnShipLeavingHandler ?????????????????????????");
            GameObject.Destroy(_debugRendererShipObject);
            _shipGrid = null!;

            GlobalCommandServerRpc(SharedAbstractions.Enums.EnumInputAction.GoToShip);
        }

        private void OnShipLandedHandler()
        {
            Debug.Log("OnShipLandedHandler ?????????????????????????");
            //GlobalCommandServerRpc(SharedAbstractions.Enums.EnumInputAction.FollowMe);
        }
    }
}
