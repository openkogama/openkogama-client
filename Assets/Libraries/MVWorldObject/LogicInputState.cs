using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

public enum LogicInputState
{
    FromColdToHot = 0,
    Hot = 1,
    FromHotToCold = 2,
    Cold = 3
}
