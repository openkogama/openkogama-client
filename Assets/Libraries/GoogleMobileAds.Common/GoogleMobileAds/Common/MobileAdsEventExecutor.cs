using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;

namespace GoogleMobileAds.Common
{
    public class MobileAdsEventExecutor : MonoBehaviour
    {
        public static MobileAdsEventExecutor instance = null;
        private static List<Action> adEventsQueue = new List<Action>();
        private static volatile bool adEventsQueueEmpty = true;

        private sealed class _InvokeInUpdate_c__AnonStorey0
        {
            internal UnityEvent eventParam;

            public _InvokeInUpdate_c__AnonStorey0() { }

            internal void __m__0() { }
        }

        public MobileAdsEventExecutor() { }
        static MobileAdsEventExecutor() { }

        public static void Initialize()
        {
            if (!IsActive())
            {
                GameObject gameObject = new GameObject("MobileAdsMainThreadExecuter");
                gameObject.hideFlags = HideFlags.HideAndDontSave;
                UnityEngine.Object.DontDestroyOnLoad(gameObject);
                instance = gameObject.AddComponent<MobileAdsEventExecutor>();
            }
        }

        public static bool IsActive()
        {
            return instance != null;
        }

        public void Awake()
        {
            UnityEngine.Object.DontDestroyOnLoad(gameObject);
        }

        public static void ExecuteInUpdate(Action action)
        {
            lock (adEventsQueue)
            {
                adEventsQueue.Add(action);
                adEventsQueueEmpty = false;
            }
        }

        public static void InvokeInUpdate(UnityEvent eventParam) { }

        public void Update()
        {
            if (adEventsQueueEmpty)
            {
                return;
            }
            List<Action> list = new List<Action>();
            lock (adEventsQueue)
            {
                list.AddRange(adEventsQueue);
                adEventsQueue.Clear();
                adEventsQueueEmpty = true;
            }
            foreach (Action item in list)
            {
                item();
            }
        }

        public void OnDisable()
        {
            instance = null;
        }
    }
}
