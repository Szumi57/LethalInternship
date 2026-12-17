using LethalInternship.Core.Managers;
using LethalInternship.Core.UI.Others;
using LethalInternship.Core.UI.Rules;
using LethalInternship.SharedAbstractions.Constants;
using LethalInternship.SharedAbstractions.Enums;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace LethalInternship.Core.UI.CommandsControllers
{
    public class CommandButtonController : MonoBehaviour,
        IVisibilityUI,
        IPointerEnterHandler,
        IPointerExitHandler,
        IPointerClickHandler,
        IPointerDownHandler,
        IPointerUpHandler,
        ISelectHandler,
        IDeselectHandler,
        IHoldHandler,
        ISubmitHandler
    {
        public static System.Action<EnumInputAction> OnSelected = null!;

        // Hold ?
        [SerializeField] private float holdTime = 0.3f;
        [SerializeField] private bool HoldToAction = false;

        // Visibility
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

        public EnumInputAction TypeInputAction;
        public Image BgImage = null!;
        public Image IconImage = null!;
        public TextMeshProUGUI TMPDescription = null!;

        private float transparencyFull = 1f;
        private float transparencyNotInteractable = 0.2f;

        private bool isHovered;
        private bool isPointerOver;
        private bool isSelected;

        // Typing animation
        private string fullText = string.Empty;
        private string cursorChar = "$";
        private float cursorBlink = 0.2f;
        private Coroutine typingCoroutine = null!;
        private Coroutine cursorCoroutine = null!;
        private bool showCursor = true;
        private string currentText = string.Empty;

        private bool isNotInteractable;
        private string tooltipMessageNotInteractable = string.Empty;
        private string tooltipMessage => isNotInteractable ? tooltipMessageNotInteractable : SetTooltipMessage();

        void Awake()
        {
            if ((int)TypeInputAction < UIConst.COMMANDS_BUTTON_STRING.Length)
            {
                fullText = UIConst.COMMANDS_BUTTON_STRING[(int)TypeInputAction];
            }
        }

        void OnEnable()
        {
            isPointerOver = false;
            isSelected = false;
            isHovered = false;
            StopHover();
            SetTMPDescriptionFont(UIManager.Instance.FontToUse);
        }

        public CommandUIState GetState(CommandUIMode mode,
                                       CommandUILayout layout)
        {
            foreach (CommandUIModeConfig config in modeConfigs)
            {
                if (config.Mode == mode
                    && config.Layout == layout)
                {
                    return config.State;
                }
            }

            // Config not found
            // Set the most common behaviours
            switch (mode)
            {
                case CommandUIMode.InSpace:
                    _defaultUIState.Interactable = false;
                    break;
                case CommandUIMode.OnMoon:
                    _defaultUIState.Interactable = true;
                    break;
                case CommandUIMode.OnSellingMoon:
                    _defaultUIState.Interactable = false;
                    break;
                default:
                    _defaultUIState.Interactable = true;
                    break;
            }

            switch (layout)
            {
                case CommandUILayout.Full:
                    _defaultUIState.Visible = true;
                    break;
                case CommandUILayout.InternsAndSuit:
                    _defaultUIState.Visible = false;
                    break;
                default:
                    _defaultUIState.Visible = true;
                    break;
            }
            return _defaultUIState;
        }

        public void ApplyState(CommandUIResult result)
        {
            if (this.gameObject != null && this.gameObject.activeSelf != result.Visible)
                this.gameObject.SetActive(result.Visible);

            this.tooltipMessageNotInteractable = result.Tooltip ?? string.Empty;
            isNotInteractable = !result.Interactable;
            if (isNotInteractable)
                SetAlpha(IconImage, transparencyNotInteractable);
            else
                SetAlpha(IconImage, transparencyFull);

            UpdateHighlight(forceUpdate: true);
        }

        private void SetAlpha(Image image, float transparency)
        {
            if (image != null
                && image.color.a != transparency)
            {
                Color alpha = image.color;
                alpha.a = transparency;
                image.color = alpha;
            }
        }

        private void SetTMPDescriptionFont(TMP_FontAsset font)
        {
            if (TMPDescription != null)
            {
                TMPDescription.font = font;
            }
        }

        private void UpdateHighlight(bool forceUpdate = false)
        {
            bool highlighted = isPointerOver || isSelected;

            if (highlighted == isHovered
                && !forceUpdate)
                return;

            isHovered = highlighted;

            if (isHovered)
                StartHover();
            else
                StopHover();
        }

        private void StartHover()
        {
            if (!this.gameObject.activeSelf)
                return;

            SetAlpha(BgImage, isNotInteractable ? transparencyNotInteractable : transparencyFull);
            StopTypeTextCoroutine();
            // Disabled for the time being
            //if (TMPDescription != null)
            //{
            //    typingCoroutine = StartCoroutine(TypeText());
            //    cursorCoroutine = StartCoroutine(CursorBlink());
            //}
        }

        private void StopHover()
        {
            SetAlpha(BgImage, 0f);
            StopTypeTextCoroutine();
        }

        private void StopTypeTextCoroutine()
        {
            if (!this.gameObject.activeSelf)
                return;

            StopAllCoroutines();
            if (TMPDescription != null)
            {
                TMPDescription.text = string.Empty;
                currentText = string.Empty;
            }
        }

        IEnumerator TypeText()
        {
            foreach (char c in fullText)
            {
                currentText += c;
                UpdateText();
                yield return new WaitForSeconds(Random.Range(0.02f, 0.07f));
            }
        }

        IEnumerator CursorBlink()
        {
            while (currentText != fullText)
            {
                showCursor = !showCursor;
                UpdateText();
                yield return new WaitForSeconds(cursorBlink);
            }
            // No cursor after the end
            showCursor = false;
            UpdateText();
        }

        void UpdateText()
        {
            TMPDescription.text = currentText + (showCursor ? cursorChar : " ");
        }

        private string SetTooltipMessage()
        {
            return fullText;
        }

        #region Mouse events

        public void OnPointerEnter(PointerEventData eventData)
        {
            UIManager.Instance.UpdateLastSelectedUI(this.gameObject);
            isPointerOver = true;
            isSelected = false;

            UIManager.Instance.ToolTipBarUI.RequestShow(tooltipMessage);
            UpdateHighlight();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            isPointerOver = false;
            isSelected = false;

            UIManager.Instance.ToolTipBarUI.Hide();
            UpdateHighlight();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (isNotInteractable) return;
            if (HoldToAction) return;

            ActionValidated();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (isNotInteractable)
                return;
            if (!HoldToAction)
                return;

            OnHoldStart();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (isNotInteractable)
                return;
            if (!HoldToAction)
                return;

            OnHoldEnd();
        }

        public void OnHoldStart()
        {
            if (isNotInteractable)
                return;

            if (!HoldToAction)
            {
                ActionValidated();
                return;
            }

            UIManager.Instance.ToolTipBarUI.StartHold(holdTime, ActionValidated);
        }

        public void OnHoldEnd()
        {
            if (isNotInteractable)
                return;

            UIManager.Instance.ToolTipBarUI.StopHold();
        }

        private void ActionValidated()
        {
            UIManager.Instance.ToolTipBarUI.Hide();

            if (isNotInteractable) return;

            OnSelected?.Invoke(TypeInputAction);
        }

        #endregion

        #region Controller events

        public void OnSelect(BaseEventData eventData)
        {
            UIManager.Instance.UpdateLastSelectedUI(this.gameObject);
            isPointerOver = false;
            isSelected = true;

            UIManager.Instance.ToolTipBarUI.RequestShow(tooltipMessage);
            UpdateHighlight();
        }

        public void OnDeselect(BaseEventData eventData)
        {
            isPointerOver = false;
            isSelected = false;

            UIManager.Instance.ToolTipBarUI.Hide();
            UpdateHighlight();
        }

        public void OnSubmit(BaseEventData eventData)
        {
            if (isNotInteractable) return;
            if (HoldToAction) return;

            OnSelected?.Invoke(TypeInputAction);
        }

        #endregion
    }
}
