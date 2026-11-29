using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.Common
{
    public enum CheatType : byte
    {
        SpeedHack = 0,
        MemTampering = 1,
        TextureTampering = 2,
        CheatSoftwareRunning = 3
    }
}
