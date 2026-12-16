using System;
using System.Collections.Generic;
using MV.Common;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Scripting;

public class BrowserComm : MonoBehaviour
{
    public static bool enableExternalCall = true;
    public static bool enableBrowserRequest = true;
    private static string browserName = "browser name not set";
    private static int browserVersion = -1;
    private static Dictionary<int, Callback> callbacks = new Dictionary<int, Callback>();
    public Action<int, int> OnGoldPurchasedFromWeb;

    public static string BrowserName => browserName;
    public static int BrowserVersion => browserVersion;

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
        public int callbackId = -1;
        public string data;
        public string error;

        [Preserve]
        public JsonReturnData() { }

        public bool Validate()
        {
            if (callbackId == -1)
            {
                Debug.LogError("package does not contain callbackId");
                return false;
            }
            if (string.IsNullOrEmpty(data) && string.IsNullOrEmpty(error))
            {
                Debug.LogError("package does not contain data or error");
                return false;
            }
            if (!string.IsNullOrEmpty(data) && !string.IsNullOrEmpty(error))
            {
                Debug.LogError("package contains both data and error. These are mutually exclusive");
            }
            if (!string.IsNullOrEmpty(error))
            {
                Debug.LogError("JavaScript externalCall error: " + error);
                return false;
            }
            if (string.IsNullOrEmpty(data))
            {
                Debug.LogError("package does not contain data");
                return false;
            }
            return true;
        }
    }

    public static class ToJavaScript
    {
        private static int callbackIdCounter;
        private static string prefix = "UNITY_";

        static ToJavaScript() { }

        public static void GetBrowserVersion()
        {
            if (enableExternalCall)
            {
                JSBridge.ExternalCall("get_browser_version");
            }
        }

        public static void ExternalCall(string functionName)
        {
            ExternalCall(functionName, new object[0]);
        }

        public static void ExternalCall(string functionName, params object[] args)
        {
            if (enableExternalCall)
            {
                JSBridge.ExternalCall(ToNameSpace(functionName), args);
            }
            else
            {
                Debug.Log("Would have sent function [" + functionName + "] to JSBridge with args: " + args);
            }
        }

        public static void ExternalCall(string functionName, Action<bool, string> callback)
        {
            if (enableExternalCall)
            {
                callbacks.Add(callbackIdCounter, new Callback(callback));
                Dictionary<object, object> dictionary = new Dictionary<object, object>();
                dictionary.Add("callbackId", callbackIdCounter);
                Dictionary<object, object> value = dictionary;
                string text = JsonConvert.SerializeObject(value);
                JSBridge.ExternalCall(ToNameSpace(functionName), text);
                callbackIdCounter++;
            }
            else
            {
                Debug.Log("Would have sent function [" + functionName + "] to JSBridge with callback: " + callback);
            }
        }

        private static string ToNameSpace(string functionName)
        {
            return prefix + functionName;
        }
    }

    private class Callback
    {
        private Action<bool, string> callbackFunction;

        public Callback(Action<bool, string> callbackFunction)
        {
            this.callbackFunction = callbackFunction;
        }

        public void Execute(bool success, string data)
        {
            callbackFunction(success, data);
        }
    }

    public BrowserComm() { }
    static BrowserComm() { }

    public static void ExecuteBrowserRequest(string url)
    {
        if (enableBrowserRequest)
        {
            Application.OpenURL(url);
        }
    }

    public void CreatePlanetScreenshot()
    {
        if (MVGameControllerBase.JoinState == MVJoinState.Playing && MVGameControllerBase.GameMode == MVGameMode.Edit)
        {
            MVGameControllerBase.OperationRequests.UploadGameScreenShot();
        }
    }

    public void PublishPlanetFromWeb()
    {
        MVGameControllerBase.OperationRequests.PublishPlanet(delegate
        {
        });
    }

    public void GiveBrowserInfo(string browserinfo)
    {
        string[] array = browserinfo.Split(',');
        browserName = array[0];
        browserVersion = int.Parse(array[1]);
    }

    public void UserGoldUpdate(string data)
    {
        JsonGoldUpdateData jsonGoldUpdateData = JsonConvert.DeserializeObject<JsonGoldUpdateData>(data);
        if (OnGoldPurchasedFromWeb != null)
        {
            OnGoldPurchasedFromWeb(jsonGoldUpdateData.currentGold, jsonGoldUpdateData.goldAmountDelta);
        }
    }

    public void SetMute(string data)
    {
        JsonMuteData jsonMuteData = JsonConvert.DeserializeObject<JsonMuteData>(data);
        MainCameraManager.TemporaryMute(jsonMuteData.muteState);
    }

    public void ExternalCallback(string jsonData)
    {
        JsonReturnData jsonReturnData = JsonConvert.DeserializeObject<JsonReturnData>(jsonData);
        if (!callbacks.ContainsKey(jsonReturnData.callbackId))
        {
            Debug.LogWarning("No callback function with callbackId " + jsonReturnData.callbackId);
            return;
        }
        Callback callback = callbacks[jsonReturnData.callbackId];
        callbacks.Remove(jsonReturnData.callbackId);
        if (jsonReturnData.Validate())
        {
            callback.Execute(success: true, jsonReturnData.data);
        }
        else
        {
            callback.Execute(success: false, jsonReturnData.error);
        }
    }

    public void Exit()
    {
        Debug.LogWarning("This does nothing remove from web");
    }
}
