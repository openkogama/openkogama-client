using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.Common
{
    [Flags]
    public enum UpdateItemState
    {
        None = 0,
        Holster = 1,
        Unholster = 2,
        ResetAmmo = 4
    }
}
