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
    public delegate int WordCallback(int word, byte* argument, byte* buffer, int capacity);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int AskCallback(int request, byte* argument);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int SoundCallback(int action, int voice, IntPtr clip, float* samples, int count, int channels, int rate, float volume, float pitch, int loop);

    [StructLayout(LayoutKind.Sequential)]
    public struct Callbacks
    {
        public LogCallback log;
        public SendCallback send;
        public WantCallback want;
        public FontCallback font;
        public WordCallback word;
        public AskCallback ask;
        public SoundCallback sound;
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
    public static extern int scripts_start(ref Callbacks callbacks, byte[] local, byte[] server, byte[] home);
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
    public static extern void scripts_readable(float size);
    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern int scripts_key_at(float x, float y, float unit);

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
    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern int scripts_event(byte[] name, long* args, int count, long* result);
    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern int scripts_flag(byte[] name, out double value);
    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern int scripts_command(byte[] line);
}
