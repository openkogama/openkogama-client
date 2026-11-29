using System;
using System.Reflection;
using UnityEngine;

namespace GoogleMobileAds.Common
{
    public class AppStateEventClient : MonoBehaviour
    {
        private static AppStateEventClient instance;
        private static Action<AppState> __f__am_cache0;

        public static AppStateEventClient Instance { get => default; }

        public event Action<AppState> AppStateChanged;

        public AppStateEventClient() { }

        private void OnApplicationPause(bool isPaused) { }
        private static void _AppStateChanged_m__0(AppState param_0001479d) { }
    }
}
