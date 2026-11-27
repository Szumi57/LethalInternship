using UnityEngine;

namespace LethalInternship.Core.UI.Others
{
    [System.Serializable]
    public class UIPanelVisibility
    {
        public GameObject Panel = null!;
        public Behaviour? Component;

        public bool VisibleInFull = true;
        public bool VisibleInInternsAndSuit;

        public void SetVisible(bool visible)
        {
            if (Component != null)
                Component.enabled = visible;
            else
                Panel.SetActive(visible);
        }
    }
}
