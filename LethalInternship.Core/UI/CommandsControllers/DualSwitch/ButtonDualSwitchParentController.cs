using LethalInternship.Core.CommandsSystem;
using LethalInternship.Core.UI.Others;
using LethalInternship.Core.UI.Rules;
using LethalInternship.SharedAbstractions.Enums;
using LethalInternship.SharedAbstractions.Interns;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LethalInternship.Core.UI.CommandsControllers.DualSwitch
{
    public class ButtonDualSwitchParentController : MonoBehaviour, IVisibilityUI, IControllerUINavigationUI
    {
        private enum StateAutoDefenseUI
        {
            AutoDefense,
            Flee
        }

        public static System.Action<EnumInputAction> OnDualSwitchSelected = null!;

        public ButtonDualSwitchChildController left = null!;
        public ButtonDualSwitchChildController right = null!;

        public bool IsStatusImageEnabled = false;
        public Image StatusImage = null!;
        public Sprite[] StatusSprites = null!;

        public EnumControllerUINavigationGroup NavigationGroup => EnumControllerUINavigationGroup.AutoDefenseButton;

        // IVisibilityUI
        // Set in Unity
        [SerializeField] private bool alwaysActive;
        [SerializeField] private bool requiresVehicle;
        [SerializeField] private bool requiresGatheringPoint;
        [SerializeField] private bool allowedInRestrictedLocation;
        public bool AlwaysActive => alwaysActive;
        public bool RequiresVehicle => requiresVehicle;
        public bool RequiresGatheringPoint => requiresGatheringPoint;
        public bool AllowedInRestrictedLocation => allowedInRestrictedLocation;

        [SerializeField] private List<CommandUIModeConfig> modeConfigs = new List<CommandUIModeConfig>();
        private readonly CommandUIState _defaultUIState = new CommandUIState() { Interactable = true, Visible = true };

        void Awake()
        {
            left.OnSideSelected += HandleSide;
            right.OnSideSelected += HandleSide;

            StatusImage.enabled = IsStatusImageEnabled;

            IInternIdentity? identity = IdentitySelectionService.Instance.GetCurrent();
            if (identity != null)
            {
                identity.OnAutoDefenseChanged += Refresh;
            }
        }

        public CommandUIState GetState(CommandUIMode mode,
                                       CommandUILayout layout)
        {
            foreach (CommandUIModeConfig config in modeConfigs)
            {
                if (config.Mode == mode
                    && config.Layout == layout)
                    return config.State;
            }

            _defaultUIState.Interactable = true; _defaultUIState.Visible = true;
            return _defaultUIState;
        }

        public void ApplyState(CommandUIResult result)
        {
            if (this.gameObject != null && this.gameObject.activeSelf != result.Visible)
                this.gameObject.SetActive(result.Visible);

            left.SetInteractable(result.Interactable, result.Tooltip ?? string.Empty);
            right.SetInteractable(result.Interactable, result.Tooltip ?? string.Empty);
        }

        void HandleSide(EnumClickSide side)
        {
            switch (side)
            {
                case EnumClickSide.Left:
                    OnDualSwitchSelected?.Invoke(EnumInputAction.SetToAutoFlee);
                    if (IsStatusImageEnabled)
                        StatusImage.sprite = StatusSprites[(int)StateAutoDefenseUI.Flee];
                    break;
                case EnumClickSide.Right:
                    OnDualSwitchSelected?.Invoke(EnumInputAction.SetToAutoDefense);
                    if (IsStatusImageEnabled)
                        StatusImage.sprite = StatusSprites[(int)StateAutoDefenseUI.AutoDefense];
                    break;
            }
        }

        private void Refresh(IInternIdentity identity)
        {
            if (IsStatusImageEnabled)
                StatusImage.sprite = identity.AutoDefense ? StatusSprites[(int)StateAutoDefenseUI.AutoDefense] : StatusSprites[(int)StateAutoDefenseUI.Flee];
        }
    }
}
