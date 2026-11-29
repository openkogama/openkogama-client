using System;
using System.Reflection;
using System.Runtime.InteropServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Plugins
{
    public class Vector3Plugin : ABSTweenPlugin<Vector3, Vector3, VectorOptions>
    {
        public Vector3Plugin() { }

        public override void Reset(TweenerCore<Vector3, Vector3, VectorOptions> t) { }
        public override void SetFrom(TweenerCore<Vector3, Vector3, VectorOptions> t, bool isRelative) { }
        public override Vector3 ConvertToStartValue(TweenerCore<Vector3, Vector3, VectorOptions> t, Vector3 value) { return default; }
        public override void SetRelativeEndValue(TweenerCore<Vector3, Vector3, VectorOptions> t) { }
        public override void SetChangeValue(TweenerCore<Vector3, Vector3, VectorOptions> t) { }
        public override float GetSpeedBasedDuration(VectorOptions options, float unitsXSecond, Vector3 changeValue) { return default; }
        public override void EvaluateAndApply(VectorOptions options, Tween t, bool isRelative, DOGetter<Vector3> getter, DOSetter<Vector3> setter, float elapsed, Vector3 startValue, Vector3 changeValue, float duration, bool usingInversePosition, int newCompletedSteps, UpdateNotice updateNotice) { }
    }
}
