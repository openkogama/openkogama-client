using System;
using System.Threading.Tasks;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening
{
    public static class DOTweenModuleUnityVersion
    {
        public static Sequence DOGradientColor(this Material target, Gradient gradient, float duration) { return default; }
        public static Sequence DOGradientColor(this Material target, Gradient gradient, string property, float duration) { return default; }
        public static CustomYieldInstruction WaitForCompletion(this Tween t, bool returnCustomYieldInstruction) { return default; }
        public static CustomYieldInstruction WaitForRewind(this Tween t, bool returnCustomYieldInstruction) { return default; }
        public static CustomYieldInstruction WaitForKill(this Tween t, bool returnCustomYieldInstruction) { return default; }
        public static CustomYieldInstruction WaitForElapsedLoops(this Tween t, int elapsedLoops, bool returnCustomYieldInstruction) { return default; }
        public static CustomYieldInstruction WaitForPosition(this Tween t, float position, bool returnCustomYieldInstruction) { return default; }
        public static CustomYieldInstruction WaitForStart(this Tween t, bool returnCustomYieldInstruction) { return default; }
        public static TweenerCore<Vector2, Vector2, VectorOptions> DOOffset(this Material target, Vector2 endValue, int propertyID, float duration) { return default; }
        public static TweenerCore<Vector2, Vector2, VectorOptions> DOTiling(this Material target, Vector2 endValue, int propertyID, float duration) { return default; }
        public static async Task AsyncWaitForCompletion(this Tween t) { return default; }
        public static async Task AsyncWaitForRewind(this Tween t) { return default; }
        public static async Task AsyncWaitForKill(this Tween t) { return default; }
        public static async Task AsyncWaitForElapsedLoops(this Tween t, int elapsedLoops) { return default; }
        public static async Task AsyncWaitForPosition(this Tween t, float position) { return default; }
        public static async Task AsyncWaitForStart(this Tween t) { return default; }
    }
}
