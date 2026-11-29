using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.Common
{
    public enum PlayerGameState : byte
    {
        None = 0,
        Normal = 1,
        Paused = 2,
        Observer = 3
    }
}
