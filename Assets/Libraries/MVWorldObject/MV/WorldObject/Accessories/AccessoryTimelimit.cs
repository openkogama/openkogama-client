using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.Accessories
{
    public class AccessoryTimelimit
    {
        public int timeLimit;
        public System.DateTime timeLimitStartTime;

        public bool IsTimeLimited { get => default; }

        public AccessoryTimelimit() { }

        public TimeSpan GetTimeLeft() { return default; }
        public bool GetHasTimeLeft() { return default; }
        public override string ToString() { return default; }
        public static string ToPrettyFormat(TimeSpan span) { return default; }
    }
}
