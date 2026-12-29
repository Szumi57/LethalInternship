using LethalInternship.Core.UI.Others;
using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LethalInternship.Core.UI.CommandsControllers.Suits
{
    public class SuitListButton : MonoBehaviour,
        IControllerUINavigationUI,
        ISelectHandler,
        IDeselectHandler
    {
        public Action OnHover = null!;
        public Action OnUnhover = null!;
        public bool IsHovered;

        public EnumControllerUINavigationGroup NavigationGroup => EnumControllerUINavigationGroup.SuitMenu;


        void Awake() { }

        public void OnSelect(BaseEventData eventData)
        {
            IsHovered = true;
            OnHover?.Invoke();
        }

        public void OnDeselect(BaseEventData eventData)
        {
            IsHovered = false;
            OnUnhover?.Invoke();
        }
    }
}
