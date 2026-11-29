using System;
using UnityEngine;
using UnityEngine.UI;

namespace UGUI.Portal.Scripts
{
    [RequireComponent(typeof(UnityEngine.UI.Button))]
    public class PortalPageButton : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private UnityEngine.UI.Button button;
        [SerializeField]
        private UnityEngine.UI.Text text;
        [Header("Sprites")]
        [SerializeField]
        private Sprite normalSprite;
        [Header("Settings")]
        [SerializeField]
        private PortalPageType portalPageType;

        public PortalPageButton() { }

        private void OnDestroy() { }
        private void PageChanged(PortalPageType currentPage) { }
        private void Start() { }
        private void ButtonClicked() { }
        private void DisplayAsCurrentPage() { }
        private void DisplayAsNormalPage() { }
    }
}
