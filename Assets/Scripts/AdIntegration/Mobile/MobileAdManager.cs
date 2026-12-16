using System;
using System.Collections.Generic;
using Assets.Scripts.AdIntegration;
using GoogleMobileAds.Api;
using GoogleMobileAds.Api.Mediation.IronSource;
using GoogleMobileAds.Api.Mediation.UnityAds;
using MV.Common;
using Newtonsoft.Json;
using UnityEngine;

namespace Assets.Scripts.AdIntegration.Mobile
{
    public class MobileAdManager : IAdManager, IUpdatecontrollerSubscriberUpdate
    {
        private static ConsentAndCompliance consentAndCompliance;
        private bool isInitialized;
        private static bool testing;
        private RewardedAdResultHandler rewardedAdResultHandler;
        private InterstitialAdResultHandler interstitialAdResultHandler;
        private InternalAdManagerState internalAdManagerState;
        private IAdUIManager adUIManager;
        private bool timeoutAdAfterDelayAsUnlocked;
        private int timeoutSuccessDelay = 30;
        private float timeOfRewardedAdStart;
        private float interstitialTimeoutAfterRewardedAd;
        private float lastSeenRewardedAd;

        public string RewardedAdNotAvailableText => TM._("Please watch the ad from start to finish, or try again later.");
        public bool IsAdRunning => rewardedAdResultHandler != null || interstitialAdResultHandler != null;
        public TimeSpan TimeSinceLastAd => internalAdManagerState.TimeSinceLastAd;
        public TimeSpan TimeSinceLastInterstitial => internalAdManagerState.TimeSinceLastInterstitial;
        public TimeSpan TimeSinceLastRewarded => internalAdManagerState.TimeSinceLastRewarded;
        public bool ReadyForRewardedAdRequest => internalAdManagerState.ReadyForRewardedAdRequest;
        public bool ReadyForInterstitialAdRequest => internalAdManagerState.ReadyForRewardedAdRequest && Time.time - lastSeenRewardedAd >= interstitialTimeoutAfterRewardedAd;

        private class AdLoadState
        {
            private const int loadAttemptsMax = 0;
            public bool loadingAd;
            private int loadAttempts;

            public bool IsOk => loadAttempts >= 0;

            public AdLoadState() { }

            public void ResetAttempts()
            {
                loadAttempts = 0;
            }

            public bool Reload()
            {
                if (loadAttempts < 0)
                {
                    loadAttempts++;
                    return true;
                }
                Debug.LogError("Failed to get an ad after " + loadAttempts);
                return false;
            }

            public override string ToString()
            {
                return $"IsOk {IsOk}\n loadingAd {loadingAd}\n loadAttemps {loadAttempts}\n";
            }
        }

        public class InternalStateInterstitial
        {
            private System.DateTime prevInterstitialTime;
            private AdLoadState adLoadState = new AdLoadState();
            private InterstitialAdResult interstitialAdResult = InterstitialAdResult.Done;
            private InterstitialAd interstitial;
            private bool isHandlingRequest;
            private Action<InterstitialAdResult> interstitialAdCallback;

            public TimeSpan TimeSinceLastInterstitial => DateTime.Now - prevInterstitialTime;
            public bool IsHandlingRequest => isHandlingRequest;
            public bool IsOk => adLoadState.IsOk;

            public InternalStateInterstitial() { }

            public void RequestInterstitialAd(Action<InterstitialAdResult> interstitialAdCallback) { }
            public void CreateAndLoadInterstitialAd() { }
            private void LoadInterstitialAd() { }
            private void SetupCallbacks() { }
            private void RemoveCallbacks() { }

            private void DestroyInterstitial()
            {
                if (interstitial != null)
                {
                    RemoveCallbacks();
                    interstitial.Destroy();
                }
                interstitial = null;
            }

            public void Destroy()
            {
                DestroyInterstitial();
                interstitialAdCallback = null;
            }

            private void HandleError()
            {
                if (adLoadState.Reload())
                {
                    LoadInterstitialAd();
                    return;
                }
                interstitialAdResult = InterstitialAdResult.ErrorInternal;
                FinishRequest();
            }

            private void FinishRequest()
            {
                if (interstitialAdCallback == null)
                {
                    Debug.LogError("Callback already done. This is probably due to multiple callbacks. For instance HandleRewardedAdFailedToShow and HandleRewardedAdClosed");
                    return;
                }
                try
                {
                    interstitialAdCallback(interstitialAdResult);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
                finally
                {
                    prevInterstitialTime = DateTime.Now;
                    interstitialAdResult = InterstitialAdResult.Done;
                    interstitialAdCallback = null;
                    isHandlingRequest = false;
                }
            }

            public override string ToString() { return default; }
            private void ADLoadCallback(InterstitialAd ad, LoadAdError error) { }

            private void InterstitialOnOnAdFullScreenContentOpened()
            {
                Debug.Log("InternalStateInterstitial:InterstitialOnOnAdFullScreenContentOpened - event received");
                adLoadState.ResetAttempts();
            }

            private void InterstitialOnOnAdFullScreenContentClosed() { }

            private void InterstitialOnOnAdClicked()
            {
                Debug.Log("InternalStateInterstitial:InterstitialOnOnAdClicked event callback");
            }

            private void InterstitialOnOnAdFullScreenContentFailed(AdError error) { }

            private void InterstitialOnOnAdImpressionRecorded()
            {
                Debug.Log("InternalStateInterstitial:InterstitialOnOnAdImpressionRecorded event callback");
            }

            private void InterstitialOnOnAdPaid(AdValue adValue) { }
        }

        private class InternalStateRewardedAd
        {
            private System.DateTime prevInterstitialTime;
            private AdLoadState adLoadState = new AdLoadState();
            private RewardedAdResult rewardAdResult = RewardedAdResult.RewardNotUnlocked;
            private Action<RewardedAdResult> rewardedAdCallback;
            private RewardedAd rewardedAd;
            private bool isHandlingRequest;

            public TimeSpan TimeSinceLastRewarded => DateTime.Now - prevInterstitialTime;
            public bool IsHandlingRequest => isHandlingRequest;
            public bool IsOk => adLoadState.IsOk;

            public InternalStateRewardedAd() { }

            public void RequestRewardedAd(Action<RewardedAdResult> rewardedAdCallback) { }
            public void CreateAndLoadRewardedAd() { }
            private void LoadRewardedAd() { }
            private void SetupCallbacks() { }
            private void RemoveCallbacks() { }

            private void DestroyRewardedAd()
            {
                RemoveCallbacks();
                rewardedAd = null;
            }

            public void Destroy()
            {
                rewardedAdCallback = null;
                DestroyRewardedAd();
            }

            private void HandleRewardedAdLoaded(RewardedAd ad, LoadAdError error) { }
            private void UserRewardEarnedCallback(Reward reward) { }

            private void RewardedAdOnOnAdFullScreenContentOpened()
            {
                Debug.Log("InternalStateRewardedAd:RewardedAdOnOnAdFullScreenContentOpened event received");
                adLoadState.ResetAttempts();
            }

            private void RewardedAdOnOnAdFullScreenContentClosed() { }
            private void RewardedAdOnOnAdFullScreenContentFailed(AdError obj) { }

            private void RewardedAdOnOnAdImpressionRecorded()
            {
                Debug.Log("InternalStateRewardedAd:RewardedAdOnOnAdImpressionRecorded event callback");
            }

            private void RewardedAdOnOnAdPaid(AdValue adValue) { }

            private void RewardedAdOnOnAdClicked()
            {
                Debug.Log("InternalStateRewardedAd:RewardedAdOnOnAdClicked event callback");
            }

            private void HandleError()
            {
                if (adLoadState.Reload())
                {
                    CreateAndLoadRewardedAd();
                    return;
                }
                rewardAdResult = RewardedAdResult.ErrorInternal;
                FinishRequest();
            }

            private void FinishRequest()
            {
                if (rewardedAdCallback == null)
                {
                    Debug.LogError("Callback already done. This is probably due to multiple callbacks. For instance HandleRewardedAdFailedToShow and HandleRewardedAdClosed");
                    return;
                }
                try
                {
                    rewardedAdCallback(rewardAdResult);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
                finally
                {
                    rewardAdResult = RewardedAdResult.RewardNotUnlocked;
                    rewardedAdCallback = null;
                    isHandlingRequest = false;
                    prevInterstitialTime = DateTime.Now;
                }
            }

            public override string ToString() { return default; }
        }

        private class InterstitialAdResultHandler
        {
            public bool IsDone;
            private readonly Action<InterstitialAdResult> interstitialCallback;
            private InterstitialAdResult interstitialAdResult;
            private readonly IAdUIManager adUIManager;
            private readonly AdContext context;

            public InterstitialAdResultHandler(Action<InterstitialAdResult> interstitialCallback, IAdUIManager adUIManager, AdContext context)
            {
                this.context = context;
                this.adUIManager = adUIManager;
                this.interstitialCallback = interstitialCallback;
            }

            public void SetResult(InterstitialAdResult interstitialAdResult)
            {
                IsDone = true;
                this.interstitialAdResult = interstitialAdResult;
            }

            public void DoCallBack()
            {
                try
                {
                    SendStat("Ad.InterstitialFinished." + context);
                    if (interstitialAdResult == InterstitialAdResult.Done)
                    {
                        SendStat("Ad.InterstitialShown");
                        SendStat(string.Concat("Ad.InterstitialFinished.", context, ".Success"));
                    }
                    else
                    {
                        SendStat(string.Concat("Ad.InterstitialFinished.", context, ".Failure"));
                    }
                    adUIManager.PopInterstitial(interstitialAdResult);
                    interstitialCallback(interstitialAdResult);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }

        private class RewardedAdResultHandler
        {
            public bool IsDone;
            private readonly Action<RewardedAdResult> rewardedAdCallback;
            private RewardedAdResult rewardedAdResult;
            private readonly IAdUIManager adUIManager;
            private readonly AdContext context;

            public RewardedAdResultHandler(Action<RewardedAdResult> rewardedAdCallback, IAdUIManager adUIManager, AdContext context)
            {
                this.context = context;
                this.adUIManager = adUIManager;
                this.rewardedAdCallback = rewardedAdCallback;
            }

            public void SetResult(RewardedAdResult rewardedAdResult)
            {
                IsDone = true;
                this.rewardedAdResult = rewardedAdResult;
            }

            public void DoCallBack()
            {
                try
                {
                    SendStat("Ad.RewardedFinished." + context);
                    if (rewardedAdResult == RewardedAdResult.RewardUnlocked)
                    {
                        SendStat("Ad.RewardedShown");
                        SendStat(string.Concat("Ad.RewardedFinished.", context, ".Success"));
                    }
                    else
                    {
                        SendStat(string.Concat("Ad.RewardedFinished.", context, ".Failure"));
                    }
                    adUIManager.PopRewardedVideo(rewardedAdResult);
                    rewardedAdCallback(rewardedAdResult);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }

        private class ConsentAndCompliance
        {
            private ConsentData consentData = new ConsentData();

            public bool DoTagForChildDirectedTreatment => consentData.isChild && consentData.isAmerican;
            public bool TagForUnderAgeOfConsent => consentData.isChild && consentData.isEuropean;

            public bool HasConsented
            {
                get
                {
                    bool flag = !consentData.isEuropean || !consentData.isChild;
                    bool flag2 = consentData.isEuropean || consentData.isAmerican;
                    return (consentData.hasConsented && flag) || !flag2;
                }
            }

            public bool IsGDPRConsentRequired => consentData.isEuropean;

            public ConsentAndCompliance()
            {
                consentData = new ConsentData();
            }

            public ConsentAndCompliance(ConsentData consentData)
            {
                this.consentData = consentData;
            }

            public override string ToString()
            {
                return consentData.ToString();
            }
        }

        private class InternalAdManagerState
        {
            private bool isReady;
            private InternalStateRewardedAd internalStateRewardedAds = new InternalStateRewardedAd();
            private InternalStateInterstitial internalStateInterstitial = new InternalStateInterstitial();

            public TimeSpan TimeSinceLastAd => new TimeSpan(Math.Min(TimeSinceLastInterstitial.Ticks, TimeSinceLastRewarded.Ticks));
            public TimeSpan TimeSinceLastInterstitial => internalStateInterstitial.TimeSinceLastInterstitial;
            public TimeSpan TimeSinceLastRewarded => internalStateRewardedAds.TimeSinceLastRewarded;
            public bool IsReady => isReady;
            public bool ReadyForRewardedAdRequest => IsReady && !IsHandlingRequest && internalStateRewardedAds.IsOk;
            public bool ReadyForInterstitialAdRequest => IsReady && !IsHandlingRequest && internalStateInterstitial.IsOk;
            public bool IsHandlingRequest => internalStateRewardedAds.IsHandlingRequest || internalStateInterstitial.IsHandlingRequest;

            public InternalAdManagerState()
            {
                internalStateRewardedAds = new InternalStateRewardedAd();
                internalStateInterstitial = new InternalStateInterstitial();
            }

            public void Initialize()
            {
                internalStateRewardedAds.CreateAndLoadRewardedAd();
                internalStateInterstitial.CreateAndLoadInterstitialAd();
                isReady = true;
            }

            public void RequestRewardedAd(Action<RewardedAdResult> rewardedAdCallback)
            {
                if (!ReadyForRewardedAdRequest)
                {
                    Debug.LogError("Rewarded ad request is not ready. Request should not have been made.");
                    rewardedAdCallback(RewardedAdResult.ErrorClient);
                }
                else
                {
                    internalStateRewardedAds.RequestRewardedAd(rewardedAdCallback);
                }
            }

            public void RequestInterstitial(Action<InterstitialAdResult> interstitialCallback)
            {
                if (!ReadyForInterstitialAdRequest)
                {
                    Debug.LogError("Interstitial ad request is not ready. Request should not have been made.");
                    interstitialCallback(InterstitialAdResult.ErrorClient);
                }
                else
                {
                    internalStateInterstitial.RequestInterstitialAd(interstitialCallback);
                }
            }

            public void Destroy()
            {
                internalStateRewardedAds.Destroy();
                internalStateInterstitial.Destroy();
            }

            public override string ToString()
            {
                return $"isReady {isReady}\n internalStateInterstitial {internalStateInterstitial}\n internalStateRewardedAd {internalStateRewardedAds}\n";
            }
        }

        public MobileAdManager(bool testing)
        {
            MobileAdManager.testing = testing;
        }

        public void InitializeAdConfigSettings(AdConfigSettings config)
        {
            timeoutAdAfterDelayAsUnlocked = config.AdTimeoutAsSuccess;
            timeoutSuccessDelay = config.AdTimeoutAsSuccessDelay;
            interstitialTimeoutAfterRewardedAd = config.InterstitialTimeoutAfterRewardedAd;
        }

        public bool HideFullscreen()
        {
            return false;
        }

        public void Initialize() { }

        public void InitializeCallbackManager(IAdUIManager adUIManager)
        {
            this.adUIManager = adUIManager;
        }

        private void SetupConsentAndCompliance(ConsentData consentData) { }

        public void RequestRewardedAd(Action<RewardedAdResult> rewardedAdCallback, AdContext context)
        {
            if (rewardedAdResultHandler != null)
            {
                Debug.LogError("Unhandled reward handler detected");
                rewardedAdCallback(RewardedAdResult.ErrorClient);
                return;
            }
            if (adUIManager.AdShowing())
            {
                Debug.Log("Ad already showing, aborting");
                rewardedAdCallback(RewardedAdResult.ErrorClient);
                return;
            }
            timeOfRewardedAdStart = Time.time;
            SendRewardRequestStats(context);
            adUIManager.ShowRewardedVideo(RewardedAdCallback);
            rewardedAdResultHandler = new RewardedAdResultHandler(rewardedAdCallback, adUIManager, context);
            internalAdManagerState.RequestRewardedAd(RewardedAdCallback);
        }

        private void SendRewardRequestStats(AdContext context)
        {
            SendStat("Ad.RewardRequest");
            SendStat("Ad.RewardRequest." + context);
            MVGameControllerBase.OperationRequests.IncrementStatRequest(IncrementStatRequestType.RewardedAdRequest);
        }

        public void RequestInterstitial(Action<InterstitialAdResult> interstitialCallback, AdContext context)
        {
            if (interstitialAdResultHandler != null)
            {
                Debug.LogError("Unhandled interstitial ad handler detected");
                interstitialCallback(InterstitialAdResult.ErrorClient);
                return;
            }
            if (adUIManager.AdShowing())
            {
                Debug.Log("Ad already showing, aborting");
                interstitialCallback(InterstitialAdResult.ErrorClient);
                return;
            }
            SendInterstitialAdRequestStats(context);
            adUIManager.ShowInterstitial(InterstitialCallback);
            interstitialAdResultHandler = new InterstitialAdResultHandler(interstitialCallback, adUIManager, context);
            internalAdManagerState.RequestInterstitial(InterstitialCallback);
        }

        private void SendInterstitialAdRequestStats(AdContext context)
        {
            SendStat("Ad.InterstitialRequest." + context);
            SendStat("Ad.InterstitialRequest");
            MVGameControllerBase.OperationRequests.IncrementStatRequest(IncrementStatRequestType.InterstitialAdRequest);
        }

        private void InterstitialCallback(InterstitialAdResult obj)
        {
            interstitialAdResultHandler.SetResult(obj);
        }

        private void RewardedAdCallback(RewardedAdResult obj)
        {
            if (timeoutAdAfterDelayAsUnlocked && Time.time - timeOfRewardedAdStart >= (float)timeoutSuccessDelay)
            {
                obj = RewardedAdResult.RewardUnlocked;
            }
            if (obj == RewardedAdResult.RewardUnlocked)
            {
                lastSeenRewardedAd = Time.time;
            }
            rewardedAdResultHandler.SetResult(obj);
        }

        public void Destroy()
        {
            UpdateController.RemoveUpdateObject(this);
            rewardedAdResultHandler = null;
            interstitialAdResultHandler = null;
            if (internalAdManagerState != null)
            {
                internalAdManagerState.Destroy();
                internalAdManagerState = null;
            }
            isInitialized = false;
        }

        public override string ToString()
        {
            if (internalAdManagerState == null)
            {
                return "internalAdManagerState not initialized";
            }
            return $"{consentAndCompliance}\n{internalAdManagerState}";
        }

        public void UpdateControllerUpdate()
        {
            if (rewardedAdResultHandler != null && rewardedAdResultHandler.IsDone)
            {
                rewardedAdResultHandler.DoCallBack();
                rewardedAdResultHandler = null;
            }
            if (interstitialAdResultHandler != null && interstitialAdResultHandler.IsDone)
            {
                interstitialAdResultHandler.DoCallBack();
                interstitialAdResultHandler = null;
            }
        }

        private void SetConsent(ConsentAndCompliance cac) { }
        private void SetConsentVungle(ConsentAndCompliance cac) { }
        private void SetConsentAdColony(ConsentAndCompliance cac) { }
        private void SetConsentAppLovin(ConsentAndCompliance cac) { }
        private void SetConsentUnityAds(bool hasConsented) { }

        private void SetConsentIronSource(bool hasConsented)
        {
            IronSource.SetConsent(hasConsented);
        }

        private static AdRequest CreateAdRequest() { return default; }

        private static void SendStat(string stat)
        {
            if (!testing)
            {
                StatHatWrapper.Count(stat, 1);
            }
        }

        private void InitCompleteAction(InitializationStatus initializationStatus)
        {
            Debug.Log("InitCompleteAction#######################################");
            foreach (KeyValuePair<string, AdapterStatus> item in initializationStatus.getAdapterStatusMap())
            {
                if (item.Value.InitializationState == AdapterState.Ready)
                {
                    Debug.LogFormat("{0}. {1}.", item.Value.Description, item.Value.InitializationState);
                }
                else
                {
                    Debug.LogErrorFormat("{0}. {1}.", item.Value.Description, item.Value.InitializationState);
                }
            }
        }
    }
}
