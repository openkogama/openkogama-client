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

        public void UpdatePopup(string title, Action actionButtonPressedCallback = null)
        {
            titleText.text = title;
            actionButtonCallback = actionButtonPressedCallback;
        }

        public void FadeIn()
        {
            canvasGroup.alpha = 0f;
            gameObject.SetActive(true);
            fadingTween.FadeIn(0.4f);
        }

        public void ActionButtonPressed() { }
    }
}
