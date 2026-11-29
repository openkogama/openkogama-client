using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

public class BrowserComm : MonoBehaviour
{
    public static bool enableExternalCall;
    public static bool enableBrowserRequest;
    private static string browserName;
    private static int browserVersion;
    private static Dictionary<int, Callback> callbacks;
    public Action<int, int> OnGoldPurchasedFromWeb;

    public static string BrowserName { get => default; }
    public static int BrowserVersion { get => default; }

    private class JsonGoldUpdateData
    {
        public int goldAmountDelta;
        public int currentGold;

        [Preserve]
        public JsonGoldUpdateData() { }
    }

    private class JsonMuteData
    {
        public bool muteState;

        [Preserve]
        public JsonMuteData() { }
    }

    private class JsonReturnData
    {
        public int callbackId;
        public string data;
        public string error;

        [Preserve]
        public JsonReturnData() { }

        public bool Validate() { return default; }
    }

    public static class ToJavaScript
    {
        private static int callbackIdCounter;
        private static string prefix;

        static ToJavaScript() { }

        public static void GetBrowserVersion() { }
        public static void ExternalCall(string functionName) { }
        public static void ExternalCall(string functionName, params object[] args) { }
        public static void ExternalCall(string functionName, Action<bool, string> callback) { }
        private static string ToNameSpace(string functionName) { return default; }
    }

    private class Callback
    {
        private Action<bool, string> callbackFunction;

        public Callback(Action<bool, string> callbackFunction) { }

        public void Execute(bool success, string data) { }
    }

    public BrowserComm() { }
    static BrowserComm() { }

    public static void ExecuteBrowserRequest(string url) { }
    public void CreatePlanetScreenshot() { }
    public void PublishPlanetFromWeb() { }
    public void GiveBrowserInfo(string browserinfo) { }
    public void UserGoldUpdate(string data) { }
    public void SetMute(string data) { }
    public void ExternalCallback(string jsonData) { }
    public void Exit() { }
}
