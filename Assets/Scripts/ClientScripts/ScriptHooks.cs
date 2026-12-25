using System;
using System.Collections.Generic;
using System.Text;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

public static unsafe class ScriptHooks
{
    private const int Slots = 9;
    private const int Reals = 4;

    static ScriptHooks()
    {
        LogicObjectManager.LoopCheck = LinkLoop;
        LogicObjectManager.LinkCheck = LinkValidate;
    }

    private static readonly Dictionary<string, byte[]> names = new Dictionary<string, byte[]>();

    public static void Prepare() { }

    private static byte[] Name(string name)
    {
        if (!names.TryGetValue(name, out byte[] text))
        {
            text = Encoding.UTF8.GetBytes(name + "\0");
            names[name] = text;
        }
        return text;
    }

    private static bool Run(string name, long* args, long* result = null)
    {
        return ClientScripts.Running && ScriptsNative.scripts_event(Name(name), args, Slots, result) != 0;
    }

    private static long Address(object value)
    {
        return value == null ? 0 : (long)UnsafeUtility.As<object, IntPtr>(ref value);
    }

    private static long Bits(float value)
    {
        return *(uint*)&value;
    }

    private static float Real(long bits)
    {
        uint low = (uint)bits;
        return *(float*)&low;
    }

    public static bool Flag(string name)
    {
        return Flag(name, out double _);
    }

    public static bool Flag(string name, out double value)
    {
        value = 0;
        return ClientScripts.Running && ScriptsNative.scripts_flag(Name(name), out value) != 0;
    }

    public static bool Run(string name, object self)
    {
        long* args = stackalloc long[Slots];
        args[0] = Address(self);
        return Run(name, args);
    }

    public static bool Run(string name, object self, object other)
    {
        long* args = stackalloc long[Slots];
        args[0] = Address(self);
        args[1] = Address(other);
        return Run(name, args);
    }

    public static bool Run(string name, object self, int value)
    {
        long* args = stackalloc long[Slots];
        args[0] = Address(self);
        args[1] = value;
        return Run(name, args);
    }

    public static void Move(object self, ref Vector3 delta)
    {
        Vector3 moved = delta;
        long* args = stackalloc long[Slots];
        args[0] = Address(self);
        args[1] = (long)(IntPtr)(&moved);
        Run("editor.move_character", args);
        delta = moved;
    }

    public static void Real(string name, object self, int place, ref float value)
    {
        long* args = stackalloc long[Slots];
        args[0] = Address(self);
        args[Reals + place] = Bits(value);
        Run(name, args);
        value = Real(args[Reals + place]);
    }

    public static void Blue(object self, ref bool value)
    {
        long* args = stackalloc long[Slots];
        args[0] = Address(self);
        args[1] = value ? 1 : 0;
        Run("camera.blue_mode", args);
        value = args[1] != 0;
    }

    public static void Slider(object self, ref float value, ref float least, ref float most)
    {
        long* args = stackalloc long[Slots];
        args[0] = Address(self);
        args[Reals + 2] = Bits(value);
        args[Reals + 3] = Bits(least);
        args[8] = Bits(most);
        Run("settings.slider_float", args);
        value = Real(args[Reals + 2]);
        least = Real(args[Reals + 3]);
        most = Real(args[8]);
    }

    public static void Slider(object self, ref int value, ref int least, ref int most)
    {
        long* args = stackalloc long[Slots];
        args[0] = Address(self);
        args[2] = value;
        args[3] = least;
        args[8] = most;
        Run("settings.slider_int", args);
        value = (int)args[2];
        least = (int)args[3];
        most = (int)args[8];
    }

    public static bool SelectHit(object self, VoxelHit hit, ref bool add)
    {
        long* args = stackalloc long[Slots];
        args[0] = Address(self);
        args[1] = (long)(IntPtr)UnsafeUtility.AddressOf(ref hit);
        args[2] = add ? 1 : 0;
        bool cancelled = Run("editor.select_hit", args);
        add = args[2] != 0;
        return cancelled;
    }

    public static bool LinkTarget(string name, object self, MVWorldObjectClient target, out bool valid)
    {
        long* args = stackalloc long[Slots];
        long result = 0;
        args[0] = Address(self);
        args[1] = Address(target);
        bool cancelled = Run(name, args, &result);
        valid = result != 0;
        return cancelled;
    }

    private static bool LinkLoop(ref bool loop)
    {
        byte found = loop ? (byte)1 : (byte)0;
        long* args = stackalloc long[Slots];
        args[3] = (long)(IntPtr)(&found);
        bool cancelled = Run("editor.link_loop", args);
        loop = found != 0;
        return cancelled;
    }

    private static bool LinkValidate(ref LogicObjectManager.ReportSeverity severity, ref LogicObjectManager.ValidateLinkStatus status)
    {
        int level = (int)severity;
        long result = (long)status;
        long* args = stackalloc long[Slots];
        args[8] = (long)(IntPtr)(&level);
        bool cancelled = Run("editor.link_validate", args, &result);
        severity = (LogicObjectManager.ReportSeverity)level;
        status = (LogicObjectManager.ValidateLinkStatus)result;
        return cancelled;
    }

    public static bool Command(string line)
    {
        return ClientScripts.Running && ScriptsNative.scripts_command(Encoding.UTF8.GetBytes(line + "\0")) != 0;
    }
}
