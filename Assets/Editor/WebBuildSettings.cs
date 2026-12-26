#if UNITY_WEBGL
using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

public static class WebBuildSettings
{
    [InitializeOnLoadMethod]
    private static void Apply()
    {
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.FullWithoutStacktrace;
        PlayerSettings.WebGL.debugSymbolMode = WebGLDebugSymbolMode.External;
        PlayerSettings.WebGL.wasm2023 = true;
        PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.WebGL, Il2CppCodeGeneration.OptimizeSpeed);
        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            PropertyInfo property = assembly.GetType("UnityEditor.WebGL.UserBuildSettings")?.GetProperty("codeOptimization", BindingFlags.Public | BindingFlags.Static);
            if (property == null)
            {
                continue;
            }
            property.SetValue(null, Enum.Parse(property.PropertyType, "RuntimeSpeed"));
            Debug.Log("web code optimization: " + property.GetValue(null));
        }
    }
}
#endif
