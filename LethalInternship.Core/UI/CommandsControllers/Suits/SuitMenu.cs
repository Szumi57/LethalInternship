using LethalInternship.Core.Managers;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LethalInternship.Core.UI.CommandsControllers.Suits
{
    public class SuitMenu : MonoBehaviour,
        IPointerEnterHandler,
        IPointerExitHandler
    {
        private SuitListPanel SuitListPanel = null!;

        void Awake()
        {
            SuitListPanel = GetComponentInChildren<SuitListPanel>();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (UIManager.Instance.IsCommandsAllOpen)
                UIManager.Instance.CommandsAllController.SetLayout(Rules.CommandUILayout.InternsAndSuit);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (SuitListPanel != null
                && SuitListPanel.isActiveAndEnabled
                && SuitListPanel.Focusing)
            {
                return;
            }

            if (UIManager.Instance.IsCommandsAllOpen)
                UIManager.Instance.CommandsAllController.SetLayout(Rules.CommandUILayout.Full);
        }
    }
}
