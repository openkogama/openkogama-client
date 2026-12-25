using System.IO;
using System.Runtime.InteropServices;

internal static class ScriptsMedia
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern string ScriptsMediaAddress(byte[] data, int length);

    public static string Address(string path)
    {
        byte[] data = File.ReadAllBytes(path);
        return ScriptsMediaAddress(data, data.Length);
    }
#else
    public static string Address(string path)
    {
        return path;
    }
#endif
}
