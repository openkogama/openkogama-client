using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

internal static class ScriptsFonts
{
    private static readonly string[] families =
    {
        "segoe", "segui", "arial", "verdana", "tahoma", "calibri", "trebuc", "consola", "cour", "times", "georgia"
    };

    private static readonly string[] files = { "selawk", "selawkb", "selawkl", "selawksb", "selawksl" };
    private static readonly Dictionary<string, byte[]> loaded = new Dictionary<string, byte[]>();

    private static bool HasSystemFonts => Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor;

    public static IEnumerator Load()
    {
        if (HasSystemFonts)
        {
            yield break;
        }
        string root = Application.streamingAssetsPath;
        if (!root.Contains("://"))
        {
            root = "file://" + root;
        }
        foreach (string name in files)
        {
            using (UnityWebRequest request = UnityWebRequest.Get(root + "/ScriptFonts/" + name + ".bytes"))
            {
                request.timeout = 15;
                yield return request.SendWebRequest();
                if (request.result == UnityWebRequest.Result.Success)
                {
                    loaded[name] = request.downloadHandler.data;
                }
            }
        }
    }

    public static byte[] Find(string file)
    {
        if (HasSystemFonts)
        {
            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), file);
            if (File.Exists(path))
            {
                return File.ReadAllBytes(path);
            }
        }
        string name = Path.GetFileNameWithoutExtension(file).ToLowerInvariant();
        if (!Array.Exists(families, family => name.StartsWith(family)))
        {
            return null;
        }
        return loaded.TryGetValue(Replacement(name), out byte[] font) ? font : null;
    }

    private static string Replacement(string name)
    {
        switch (name)
        {
            case "segoeuil":
                return "selawkl";
            case "segoeuisl":
                return "selawksl";
            case "seguisb":
                return "selawksb";
        }
        return name.EndsWith("b") || name.EndsWith("bd") ? "selawkb" : "selawk";
    }
}
