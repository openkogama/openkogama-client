using System;
using System.Reflection;
using System.Threading;
using GoogleMobileAds;
using GoogleMobileAds.Common;

namespace GoogleMobileAds.Api
{
    public class MobileAds
    {
        private readonly IMobileAdsClient client;
        private static IClientFactory clientFactory;
        private static SynchronizationContext _synchronizationContext;
        private static int _unityMainThreadId;
        private static MobileAds instance;

        public static MobileAds Instance { get => default; }
        public static bool RaiseAdEventsOnUnityMainThread { get; }

        private sealed class _Initialize_c__AnonStorey0
        {
            internal Action<InitializationStatus> initCompleteAction;

            private sealed class _Initialize_c__AnonStorey1
            {
                internal IInitializationStatusClient initStatusClient;
                internal _Initialize_c__AnonStorey0 __f__ref_0;

                public _Initialize_c__AnonStorey1() { }

                internal void __m__0() { }
            }

            public _Initialize_c__AnonStorey0() { }

            internal void __m__0(IInitializationStatusClient initStatusClient) { }
        }

        private sealed class _RaiseAction_c__AnonStorey4
        {
            internal Action action;

            public _RaiseAction_c__AnonStorey4() { }

            internal void __m__0(object state) { }
        }

        static MobileAds() { }
        public MobileAds() { }

        public static void Initialize(Action<InitializationStatus> initCompleteAction)
        {
            client.Initialize(initCompleteAction);
            MobileAdsEventExecutor.Initialize();
        }

        public static void SetRequestConfiguration(RequestConfiguration requestConfiguration) { }

        public static void SetiOSAppPauseOnBackground(bool pause)
        {
            client.SetiOSAppPauseOnBackground(pause);
        }

        internal static IClientFactory GetClientFactory() { return default; }
        internal static void RaiseAction(Action action) { }
        internal static void SetUnityMainThreadSynchronizationContext() { }

        private static IMobileAdsClient GetMobileAdsClient()
        {
            return GoogleMobileAdsClientFactory.MobileAdsInstance();
        }
    }
}
