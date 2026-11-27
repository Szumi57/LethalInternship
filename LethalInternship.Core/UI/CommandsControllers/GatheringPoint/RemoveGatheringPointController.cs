using LethalInternship.Core.Managers;
using LethalInternship.Core.UI.Others;
using LethalInternship.Core.UI.Rules;
using LethalInternship.SharedAbstractions.Constants;
using LethalInternship.SharedAbstractions.Enums;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LethalInternship.Core.UI.CommandsControllers.GatheringPoint
{
    public class RemoveGatheringPointController : MonoBehaviour,
        IVisibilityUI,
        IPointerEnterHandler,
        IPointerExitHandler,
        IPointerDownHandler,
        IPointerUpHandler,
        ISelectHandler,
        IDeselectHandler,
        IHoldHandler
    {
        public static System.Action OnSelected = null!;

        // Visibility
        public bool AlwaysActive => false;
        public bool RequiresVehicle { get; set; }
        public bool RequiresGatheringPoint { get; set; }
        public bool AllowedInRestrictedLocation { get; set; }
        private readonly CommandUIState _defaultUIState = new CommandUIState() { Interactable = false, Visible = true };

        public EnumInputAction TypeInputAction { get; } = EnumInputAction.RemoveGatheringPoint;
        public Image FrameImage = null!;
        public Image IconImage = null!;

        private float transparency = 1f;
        private bool isHovered;
        private bool isPointerOver;
        private bool isSelected;
        private float holdTime = 0.5f;

        private bool isNotInteractable;
        private string tooltipMessageNotInteractable = string.Empty;
        private string tooltipMessage => isNotInteractable ? tooltipMessageNotInteractable : SetTooltipMessage();

        void Awake() { }

        void OnEnable()
        {
            isPointerOver = false;
            isSelected = false;
            isHovered = false;
            StopHover();
        }

        public CommandUIState GetState(CommandUIMode mode,
                                       CommandUILayout layout)
        {
            _defaultUIState.Interactable = !isNotInteractable;
            _defaultUIState.Visible = this.gameObject != null && this.gameObject.activeSelf;
            return _defaultUIState;
        }

        public void ApplyState(CommandUIResult result)
        {
            if (this.gameObject != null && this.gameObject.activeSelf != result.Visible)
                this.gameObject.SetActive(result.Visible);

            this.tooltipMessageNotInteractable = result.Tooltip ?? string.Empty;
            isNotInteractable = false;

            SetAlpha(IconImage, transparency);
            SetAlpha(FrameImage, transparency);
            UpdateHighlight(forceUpdate: true);
        }

        private string SetTooltipMessage()
        {
            return UIConst.COMMANDS_BUTTON_STRING[(int)TypeInputAction];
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

        private void StartHover()
        {
            FrameImage.pixelsPerUnitMultiplier = 10f;
        }

        private void StopHover()
        {
            FrameImage.pixelsPerUnitMultiplier = 25f;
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

        public void OnHoldStart()
        {
            UIManager.Instance.ToolTipBarUI.StartHold(holdTime, ActionValidated);
        }

        public void OnHoldEnd()
        {
            UIManager.Instance.ToolTipBarUI.StopHold();
        }

        private void ActionValidated()
        {
            UIManager.Instance.ToolTipBarUI.Hide();

            if (isNotInteractable) return;

            OnSelected?.Invoke();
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

        public void OnPointerDown(PointerEventData eventData)
        {
            if (isNotInteractable)
                return;

            OnHoldStart();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (isNotInteractable)
                return;

            OnHoldEnd();
        }

        #endregion

        #region Controller events

        public void OnSelect(BaseEventData eventData)
        {
            if (!InputManager.Instance.IsUsingController)
                return;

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

        #endregion
    }
}
