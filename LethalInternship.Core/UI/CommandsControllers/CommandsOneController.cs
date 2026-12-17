using LethalInternship.Core.CommandsSystem;
using LethalInternship.Core.Managers;
using LethalInternship.Core.UI.CommandsControllers.Suits;
using LethalInternship.Core.UI.Others;
using LethalInternship.Core.UI.Rules;
using LethalInternship.SharedAbstractions.Constants;
using LethalInternship.SharedAbstractions.Hooks.PluginLoggerHooks;
using LethalInternship.SharedAbstractions.Interns;
using LethalInternship.SharedAbstractions.PluginRuntimeProvider;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace LethalInternship.Core.UI.CommandsControllers
{
    public class CommandsOneController : MonoBehaviour
    {
        public TextMeshProUGUI TitleUI = null!;
        public TextMeshProUGUI UIInputDescription = null!;
        public TextMeshProUGUI ModNamePanelDescription = null!;

        public GameObject ControllerFirstElement = null!;

        public ButtonSelectSuit ButtonSelectSuit = null!;

        private Coroutine CoroutineUpdateCommandsUI = null!;

        private IInternIdentity currentIdentity = null!;

        private IRefreshableUI[] refreshables = null!;
        private IVisibilityUI[] visibilityUIs = null!;
        private CommandUIContext currentUIcontext;
        private bool initialized;

        private InputAction inputActionInteract = null!;
        private InputAction inputActionDiscard = null!;
        private InputAction inputActionInspectItem = null!;
        private InputAction inputActionPingScan = null!;

        void Awake()
        {
            if (TitleUI == null)
            {
                PluginLoggerHook.LogWarning?.Invoke("No TextMeshProUGUI TitleUI found while loading CommandsAllController !");
            }

            if (ModNamePanelDescription == null)
            {
                PluginLoggerHook.LogWarning?.Invoke("No TextMeshProUGUI ModNamePanelDescription found while loading CommandsAllController !");
            }

            refreshables = GetComponentsInChildren<IRefreshableUI>(includeInactive: true);
            visibilityUIs = GetComponentsInChildren<IVisibilityUI>(includeInactive: true);

            // Get interact inputAction
            InputActionAsset inputActionAsset = IngamePlayerSettings.Instance.playerInput.actions;
            foreach (var map in inputActionAsset.actionMaps)
            {
                foreach (InputAction? action in map.actions)
                {
                    switch (action.name)
                    {
                        case "Interact":
                            inputActionInteract = action;
                            break;
                        case "Discard":
                            inputActionDiscard = action;
                            break;
                        case "InspectItem":
                            inputActionInspectItem = action;
                            break;
                        case "PingScan":
                            inputActionPingScan = action;
                            break;
                    }
                }
            }
        }

        void OnEnable()
        {
            Refresh();
        }

        public void Refresh()
        {
            IInternIdentity? identity = IdentitySelectionService.Instance.GetCurrent();
            if (identity == null)
            {
                UIManager.Instance.HideCommandsOne();
                return;
            }
            this.currentIdentity = identity;

            // Camera focus
            if (currentIdentity.InternAI != null
                && currentIdentity.InternAI.Npc != null)
            {
                CameraFocusUI.Instance.FocusOnIntern(currentIdentity.InternAI.Npc.transform);
            }

            // Update UI
            TMP_FontAsset fontToUse = UIManager.Instance.FontToUse;

            SetTitleUIFont(fontToUse);
            SetTitleUIText(currentIdentity.Name);

            SetUIInputDescriptionFont(fontToUse);

            SetModNamePanelDescriptionFont(fontToUse);
            SetModDescriptionText($"{PluginRuntimeProvider.Context.Plugin_Name} v{PluginRuntimeProvider.Context.Plugin_Version}");

            // Update commands UI while displaying
            if (CoroutineUpdateCommandsUI != null)
            {
                StopCoroutine(CoroutineUpdateCommandsUI);
            }
            UIManager.Instance.UpdateLastSelectedUI(null);
            EventSystem.current.SetSelectedGameObject(null);

            initialized = false;
            CoroutineUpdateCommandsUI = StartCoroutine(UpdateCommandsUI());

            // Refresh UI
            foreach (var refreshable in refreshables)
                refreshable.Refresh();
        }

        private IEnumerator UpdateCommandsUI()
        {
            if (StartOfRound.Instance == null)
                yield break;

            yield return null;

            StartOfRound sor = StartOfRound.Instance;

            bool? previousController = null;

            while (enabled)
            {
                bool managingIntern = IdentityManager.Instance.IsIdentityValidToCommand(currentIdentity);

                bool vehicleAvailable = InternManager.Instance.VehicleController != null;
                bool gatheringPointSet = InternManager.Instance.GatheringPoint != null;

                bool restrictedLocation = !sor.inShipPhase && (sor.shipIsLeaving || !sor.shipHasLanded);

                bool inShipPhase = sor.inShipPhase;
                bool sellingLocation = InternManager.Instance.CanSellInCurrentMoon();
                CommandUIMode mode;
                if (inShipPhase)
                    mode = CommandUIMode.InSpace;
                else if (sellingLocation)
                    mode = CommandUIMode.OnSellingMoon;
                else
                    mode = CommandUIMode.OnMoon;

                CommandUIContext newUIcontext = new CommandUIContext(
                    mode,
                    CommandUILayout.Full,
                    managingIntern,
                    vehicleAvailable,
                    gatheringPointSet,
                    restrictedLocation);

                bool usingController = InputManager.Instance.IsUsingController;
                CheckActiveSelectedUI(usingController);

                bool stateChanged = !initialized
                                    || !currentUIcontext.Equals(newUIcontext)
                                    || usingController != previousController
                                    || (usingController && EventSystem.current.currentSelectedGameObject == null);

                if (stateChanged)
                {
                    currentUIcontext = newUIcontext;
                    previousController = usingController;
                    initialized = true;

                    ApplyUIState(currentUIcontext);

                    UpdateUIMessage(usingController);
                    UpdateActiveSelectedUI(usingController);
                }

                yield return null;
            }
        }

        private void ApplyUIState(CommandUIContext context)
        {
            foreach (IVisibilityUI ui in visibilityUIs)
            {
                CommandUIResult result = CommandUIRules.Evaluate(ui, context);
                ui.ApplyState(result);
            }
        }

        private void UpdateUIMessage(bool usingController)
        {
            if (UIInputDescription == null)
                return;

            UIInputDescription.text = usingController ? string.Format(UIConst.UI_INPUT_MESSAGE_CONTROLLER,
                                                                      InputManager.Instance.GetKeyAction(inputActionInteract),
                                                                      InputManager.Instance.GetKeyAction(inputActionInspectItem),
                                                                      InputManager.Instance.GetKeyAction(inputActionPingScan),
                                                                      InputManager.Instance.GetKeyAction(inputActionDiscard))
                                                      : UIConst.UI_INPUT_MESSAGE_KEYBOARD;
        }

        private void CheckActiveSelectedUI(bool usingController)
        {
            if (usingController)
            {
                GameObject selected = EventSystem.current.currentSelectedGameObject;
                if (selected == null)
                    return;

                if (!selected.transform.IsChildOf(this.gameObject.transform))
                {
                    // If we go out of the panel to the base game panel
                    // return to ScavengeToCruiser button
                    foreach (var commandButtonController in GetComponentsInChildren<CommandButtonController>())
                    {
                        if (commandButtonController != null
                            && commandButtonController.TypeInputAction == SharedAbstractions.Enums.EnumInputAction.ScavengeToCruiser)
                        {
                            EventSystem.current.SetSelectedGameObject(commandButtonController.gameObject);
                        }
                    }
                }
            }
        }

        private void UpdateActiveSelectedUI(bool usingController)
        {
            if (usingController)
            {
                if (UIManager.Instance.LastSelectedUI != null
                    && UIManager.Instance.LastSelectedUI.activeInHierarchy
                    && UIManager.Instance.LastSelectedUI.transform.IsChildOf(this.gameObject.transform))
                    EventSystem.current.SetSelectedGameObject(UIManager.Instance.LastSelectedUI);
                else if (ControllerFirstElement != null)
                    EventSystem.current.SetSelectedGameObject(ControllerFirstElement);
            }
        }

        private void SetModNamePanelDescriptionFont(TMP_FontAsset font)
        {
            if (ModNamePanelDescription != null)
            {
                ModNamePanelDescription.font = font;
            }
        }
        private void SetTitleUIFont(TMP_FontAsset font)
        {
            if (TitleUI != null)
            {
                TitleUI.font = font;
            }
        }
        private void SetTitleUIText(string text)
        {
            if (TitleUI != null)
            {
                TitleUI.text = text;
            }
        }
        private void SetModDescriptionText(string text)
        {
            if (ModNamePanelDescription != null)
            {
                ModNamePanelDescription.text = text;
            }
        }
        private void SetUIInputDescriptionFont(TMP_FontAsset font)
        {
            if (UIInputDescription != null)
            {
                UIInputDescription.font = font;
            }
        }
    }
}
