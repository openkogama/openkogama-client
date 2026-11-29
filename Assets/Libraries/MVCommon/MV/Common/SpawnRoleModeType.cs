using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.Common
{
    [Flags]
    public enum SpawnRoleModeType
    {
        None = 0,
        Playing = 1,
        Dead = 2,
        Hidden = 4
    }
}
