using System;
using TMPro;
using UnityEngine;

namespace UGUI.Portal.Scripts
{
    public class PopupHandler : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private TMP_Text titleText;
        [SerializeField]
        private CanvasGroup canvasGroup;
        [SerializeField]
        private FadingTween fadingTween;
        private Action actionButtonCallback;

        public PopupHandler() { }

        public void UpdatePopup(string title, Action actionButtonPressedCallback = null) { }
        public void FadeIn() { }
        public void ActionButtonPressed() { }
    }
}
