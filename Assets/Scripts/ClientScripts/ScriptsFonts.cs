using System;
using System.IO;
using UnityEngine;

internal static class ScriptsFonts
{
    private static readonly string[] families =
    {
        "segoe", "segui", "arial", "verdana", "tahoma", "calibri", "trebuc", "consola", "cour", "times", "georgia"
    };

    public static byte[] Find(string file)
    {
        if (Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor)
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
        TextAsset font = Resources.Load<TextAsset>("ScriptFonts/" + Replacement(name));
        return font == null ? null : font.bytes;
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
