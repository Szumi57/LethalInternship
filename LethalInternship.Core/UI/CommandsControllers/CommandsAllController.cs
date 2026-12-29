using LethalInternship.Core.CommandsSystem;
using LethalInternship.Core.Managers;
using LethalInternship.Core.UI.CommandsControllers.Suits;
using LethalInternship.Core.UI.Others;
using LethalInternship.Core.UI.Rules;
using LethalInternship.SharedAbstractions.Constants;
using LethalInternship.SharedAbstractions.Hooks.PluginLoggerHooks;
using LethalInternship.SharedAbstractions.PluginRuntimeProvider;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace LethalInternship.Core.UI.CommandsControllers
{
    public class CommandsAllController : MonoBehaviour
    {
        // Panels
        [SerializeField] private List<UIPanelVisibility> panels = new List<UIPanelVisibility>();

        public GameObject ControllerFirstElement = null!;

        public TextMeshProUGUI TitleUI = null!;
        public TextMeshProUGUI UIInputDescription = null!;
        public TextMeshProUGUI ModNamePanelDescription = null!;

        public ButtonSelectSuit ButtonSelectSuit = null!;

        private Coroutine CoroutineUpdateCommandsUI = null!;

        private IVisibilityUI[] visibilityUIs = null!;
        private CommandUIContext currentUIcontext;
        private CommandUILayout currentLayout = CommandUILayout.Full;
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
            TMP_FontAsset fontToUse = UIManager.Instance.FontToUse;

            SetTitleUIFont(fontToUse);
            SetTitleUIText(UIConst.UI_TITLE_COMMANDS_ALL);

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

            currentLayout = CommandUILayout.Full;
            initialized = false;
            CoroutineUpdateCommandsUI = StartCoroutine(UpdateCommandsUI());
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
        private void SetUIInputDescriptionFont(TMP_FontAsset font)
        {
            if (UIInputDescription != null)
            {
                UIInputDescription.font = font;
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

        private IEnumerator UpdateCommandsUI()
        {
            if (StartOfRound.Instance == null)
                yield break;

            yield return null;

            StartOfRound sor = StartOfRound.Instance;

            bool? previousController = null;

            GameObject? previousSelected = null;
            bool wasOnSuitMenu = false;

            while (enabled)
            {
                // Managing at least one intern ?
                bool managingInterns = IdentitySelectionService.Instance.HasSelectedInternValidToCommand();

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
                    currentLayout,
                    managingInterns,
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

                // Show/hide panels when on suit panel
                if (usingController)
                {
                    GameObject? selected = EventSystem.current.currentSelectedGameObject;
                    if (selected != previousSelected)
                    {
                        previousSelected = selected;

                        if (selected != null)
                        {
                            IControllerUINavigationUI? navigationUI = selected.GetComponent<IControllerUINavigationUI>();
                            EnumControllerUINavigationGroup group = navigationUI?.NavigationGroup ?? EnumControllerUINavigationGroup.None;

                            bool isOnSuitMenu = group == EnumControllerUINavigationGroup.SuitMenu
                                                || group == EnumControllerUINavigationGroup.InternsList;

                            if (isOnSuitMenu != wasOnSuitMenu)
                            {
                                wasOnSuitMenu = isOnSuitMenu;
                                if (isOnSuitMenu)
                                {
                                    SetLayout(CommandUILayout.InternsAndSuit);
                                }
                                else
                                {
                                    SetLayout(CommandUILayout.Full);
                                    if (group != EnumControllerUINavigationGroup.AutoDefenseButton // Moving to AutoDefenseButton ok
                                        && ControllerFirstElement != null)
                                    {
                                        EventSystem.current.SetSelectedGameObject(ControllerFirstElement);
                                    }

                                    previousSelected = EventSystem.current.currentSelectedGameObject;
                                }
                            }
                        }
                    }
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

            ApplyPanelVisibility(context.Layout);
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

        public void SetLayout(CommandUILayout layout)
        {
            if (currentLayout == layout)
                return;

            currentLayout = layout;
            currentUIcontext.Layout = layout;
            ApplyUIState(currentUIcontext);
        }

        private void ApplyPanelVisibility(CommandUILayout layout)
        {
            foreach (var panel in panels)
            {
                if (panel.Panel == null)
                    continue;

                bool visible;
                switch (layout)
                {
                    case CommandUILayout.Full:
                        visible = panel.VisibleInFull;
                        break;
                    case CommandUILayout.InternsAndSuit:
                        visible = panel.VisibleInInternsAndSuit;
                        break;
                    default:
                        visible = false;
                        break;
                }

                panel.SetVisible(visible);
            }
        }
    }
}
