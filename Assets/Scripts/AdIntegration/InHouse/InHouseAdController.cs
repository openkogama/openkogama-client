using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace AdIntegration.InHouse
{
    public class InHouseAdController : MonoBehaviour, IInHousePromotion
    {
        [SerializeField]
        private GeneralPromotionAd generalPromotionAdPrefab;
        [SerializeField]
        private PromotionLooksData touristLooksData;
        [SerializeField]
        private PromotionLooksData registeredLooksData;
        private GeneralPromotionAd generalPromotionAd;
        private Action<bool> callback;
        private bool timeoutAsEnabled;
        private int timeoutSuccessDelay = 30;
        private const int TimeoutInterstitial = 5;

        public bool Showing { get; private set; }

        public InHouseAdController() { }

        private void Awake() { }

        public void Initialize(bool timeoutEnabled, int timeoutDelay)
        {
            timeoutAsEnabled = timeoutEnabled;
            timeoutSuccessDelay = timeoutDelay;
        }

        public void ShowPromotionRewarded(Action<bool> onPromotionFinished) { }

        private void OnPromotionPopped()
        {
            callback?.Invoke(obj: true);
            Showing = false;
            callback = null;
            generalPromotionAd = null;
        }

        public void ShowPromotionInterstitial(Action<bool> onPromotionFinished) { }
        private void ShowInHouseAd(Action<bool> onPromotionFinished, int timeout) { }

        public void Pop()
        {
            generalPromotionAd.Pop();
        }
    }
}
