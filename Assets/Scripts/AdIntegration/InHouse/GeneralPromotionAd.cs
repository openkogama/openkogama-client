using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AdIntegration.InHouse
{
    public class GeneralPromotionAd : MonoBehaviour
    {
        [SerializeField]
        private RectTransform promotionImageParent;
        [SerializeField]
        private CanvasGroup canvasGroup;
        [SerializeField]
        private UnityEngine.UI.Text promotionHeader;
        [SerializeField]
        private GameObject redirectButton;
        [SerializeField]
        private UnityEngine.UI.Text redirectButtonURLText;
        [SerializeField]
        private GameObject goToKogamaPopupPrefab;
        [SerializeField]
        private GameObject actionButton;
        [SerializeField]
        private UnityEngine.UI.Text actionText;
        [SerializeField]
        private UnityEngine.UI.Button continueButton;
        [SerializeField]
        private UnityEngine.UI.Text continueText;
        [SerializeField]
        private Image continueAdIcon;
        [SerializeField]
        private EmbeddedPlayerConfig embeddedPlayerConfig;
        [SerializeField]
        private UnityEngine.UI.Text whySeeingThisText;
        private GeneralPromotionType generalPromotionType = GeneralPromotionType.BlockedWithTimer;
        private float startTime;
        private float secondsToWait = 20f;
        private bool finishedWaiting;
        private bool promotionShowsAd;
        private string startContinueText;
        private bool popped;
        private PromotionActionType promotionActionType;
        private EmbeddedSiteConfigData embeddedSiteConfigData;
        private bool redirectAllowed;

        private string StartContinueText { get => default; }

        public GeneralPromotionAd() { }

        private void Start() { }
        private void Initialize(PromotionLooksData promotionLooksData, GeneralPromotionType type, bool showWhyText) { }

        public void InitializeWithTimer(GeneralPromotionInitTimer initTimer)
        {
            Initialize(initTimer.looksData, GeneralPromotionType.BlockedWithTimer, initTimer.showWhyText);
            secondsToWait = initTimer.timeoutSuccessDelay;
        }

        public void InitializeWithAd(GeneralPromotionInitWithAd initWithAd) { }
        private static void OnWinningConditionFulfilled(IWinningCondition winningCondition) { }
        private void OnDestroy() { }
        public void KogamaRedirect() { }
        private void ShowGoToKogamaPopup() { }
        public void ActionButtonCallback() { }
        private void PerformAction(string statKey, UnityAction<bool, bool> action) { }
        public void OnContinueClicked() { }
        public void Pop() { }
        private IEnumerator FadeOutAndPop() { return default; }
        private void Update() { }
        private void ActivateContinueButton() { }
    }
}
