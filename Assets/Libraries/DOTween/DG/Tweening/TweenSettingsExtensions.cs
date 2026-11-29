using System;
using System.Reflection;
using System.Runtime.InteropServices;
using DG.Tweening.Core;
using DG.Tweening.Plugins;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening
{
    public static class TweenSettingsExtensions
    {
        private static bool ValidateAddToSequence(Sequence s, Tween t, bool ignoreTween = false) { return default; }

        public static T SetTarget<T>(this T t, object target) where T : Tween { return default; }
        public static T SetLoops<T>(this T t, int loops, LoopType loopType) where T : Tween { return default; }
        public static T SetEase<T>(this T t, Ease ease) where T : Tween { return default; }
        public static T SetUpdate<T>(this T t, UpdateType updateType) where T : Tween { return default; }
        public static T OnStart<T>(this T t, TweenCallback action) where T : Tween { return default; }
        public static T OnUpdate<T>(this T t, TweenCallback action) where T : Tween { return default; }
        public static Sequence Append(this Sequence s, Tween t) { return default; }
        public static Sequence Join(this Sequence s, Tween t) { return default; }
        public static T SetRelative<T>(this T t) where T : Tween { return default; }
        public static Tweener SetOptions(this TweenerCore<float, float, FloatOptions> t, bool snapping) { return default; }
        public static Tweener SetOptions(this TweenerCore<Vector2, Vector2, VectorOptions> t, bool snapping) { return default; }
        public static Tweener SetOptions(this TweenerCore<Vector2, Vector2, VectorOptions> t, AxisConstraint axisConstraint, bool snapping = false) { return default; }
        public static Tweener SetOptions(this TweenerCore<Vector3, Vector3, VectorOptions> t, bool snapping) { return default; }
        public static Tweener SetOptions(this TweenerCore<Vector3, Vector3, VectorOptions> t, AxisConstraint axisConstraint, bool snapping = false) { return default; }
        public static Tweener SetOptions(this TweenerCore<Color, Color, ColorOptions> t, bool alphaOnly) { return default; }
        public static Tweener SetOptions(this TweenerCore<string, string, StringOptions> t, bool richTextEnabled, ScrambleMode scrambleMode = ScrambleMode.None, string scrambleChars = null) { return default; }
        public static Tweener SetOptions(this TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> t, bool snapping) { return default; }
        public static Tweener SetOptions(this TweenerCore<Vector2, Vector2, CircleOptions> t, float endValueDegrees, bool relativeCenter = true, bool snapping = false) { return default; }
    }
}
