using System;
using System.Runtime.InteropServices;

internal static unsafe class ScriptsNative
{
#if UNITY_EDITOR || UNITY_STANDALONE
    private const string Library = "clientscripts";
#else
    private const string Library = "__Internal";
#endif

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void LogCallback(byte* text, int length);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int SendCallback(byte* name, byte* data, int length);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int WantCallback(byte* id, byte* path, int capacity);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int FontCallback(byte* name, byte* data, int capacity);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int PositionCallback(int place, float* value);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int WordCallback(int word, byte* argument, byte* buffer, int capacity);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void CopyCallback(byte* text);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int PartsCallback(byte* element, Part* items, int capacity);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int HideCallback(byte* element, Saved* items, int count, int capacity);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void RestoreCallback(byte* element, Saved* items, int count);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int CursorCallback(int action, int wasLocked);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void SuppressCallback();

    [StructLayout(LayoutKind.Sequential)]
    public struct Part
    {
        public int id;
        public int shown;
        public int active;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Saved
    {
        public int id;
        public int canvas;
        public int active;
        public float x;
        public float y;
        public float z;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Callbacks
    {
        public LogCallback log;
        public SendCallback send;
        public WantCallback want;
        public FontCallback font;
        public PositionCallback position;
        public WordCallback word;
        public CopyCallback copy;
        public PartsCallback parts;
        public HideCallback hide;
        public RestoreCallback restore;
        public CursorCallback cursor;
        public SuppressCallback suppress;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Vertex
    {
        public float x;
        public float y;
        public uint color;
        public float u;
        public float v;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Command
    {
        public float left;
        public float top;
        public float right;
        public float bottom;
        public ulong texture;
        public int first;
        public int count;
        public int nearest;
        public int unused;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct TextureOp
    {
        public ulong id;
        public byte* pixels;
        public int kind;
        public int x;
        public int y;
        public int width;
        public int height;
        public int unused;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Output
    {
        public Vertex* vertices;
        public uint* indices;
        public Command* commands;
        public TextureOp* textures;
        public int vertexCount;
        public int indexCount;
        public int commandCount;
        public int textureCount;
        public float width;
        public float height;
        public int blocking;
        public int mouse;
        public int typing;
        public int scripts;
    }

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern int scripts_start(ref Callbacks callbacks, byte[] local, byte[] server);
    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void scripts_key(int code, int down);
    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void scripts_pointer(float x, float y, int touch);
    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void scripts_wheel(float x, float y);
    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void scripts_write(byte[] text);
    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void scripts_focus(int focused);
    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern int scripts_consumed(int code);
    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void scripts_message(byte[] name, byte[] data, int length);
    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void scripts_loading();
    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void scripts_world();
    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void scripts_watch();
    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void scripts_late();
    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void scripts_frame(double dt, float width, float height, float scale, out Output output);
    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void scripts_stop();
}
