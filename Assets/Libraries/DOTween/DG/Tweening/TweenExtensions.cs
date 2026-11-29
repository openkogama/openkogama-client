using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace DG.Tweening
{
    public static class TweenExtensions
    {
        private static void DoGoto(Tween t, float to, bool andPlay, bool withCallbacks) { }

        public static void Complete(this Tween t) { }
        public static void Complete(this Tween t, bool withCallbacks) { }
        public static void Goto(this Tween t, float to, bool andPlay = false) { }
        public static void Kill(this Tween t, bool complete = false) { }
        public static void PlayBackwards(this Tween t) { }
        public static void Rewind(this Tween t, bool includeDelay = true) { }
        public static int CompletedLoops(this Tween t) { return default; }
        public static float Duration(this Tween t, bool includeLoops = true) { return default; }
        public static float ElapsedPercentage(this Tween t, bool includeLoops = true) { return default; }
        public static float ElapsedDirectionalPercentage(this Tween t) { return default; }
        public static bool IsComplete(this Tween t) { return default; }
    }
}
