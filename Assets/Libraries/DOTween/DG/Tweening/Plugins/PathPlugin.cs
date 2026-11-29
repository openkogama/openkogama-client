using System;
using System.Reflection;
using System.Runtime.InteropServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Plugins
{
    public class PathPlugin : ABSTweenPlugin<Vector3, Path, PathOptions>
    {
        public PathPlugin() { }

        public override void Reset(TweenerCore<Vector3, Path, PathOptions> t) { }
        public override void SetFrom(TweenerCore<Vector3, Path, PathOptions> t, bool isRelative) { }
        public static ABSTweenPlugin<Vector3, Path, PathOptions> Get() { return default; }
        public override Path ConvertToStartValue(TweenerCore<Vector3, Path, PathOptions> t, Vector3 value) { return default; }
        public override void SetRelativeEndValue(TweenerCore<Vector3, Path, PathOptions> t) { }
        public override void SetChangeValue(TweenerCore<Vector3, Path, PathOptions> t) { }
        public override float GetSpeedBasedDuration(PathOptions options, float unitsXSecond, Path changeValue) { return default; }
        public override void EvaluateAndApply(PathOptions options, Tween t, bool isRelative, DOGetter<Vector3> getter, DOSetter<Vector3> setter, float elapsed, Path startValue, Path changeValue, float duration, bool usingInversePosition, int newCompletedSteps, UpdateNotice updateNotice) { }
        public void SetOrientation(PathOptions options, Tween t, Path path, float pathPerc, Vector3 tPos, UpdateNotice updateNotice) { }
        private Vector3 DivideVectorByVector(Vector3 vector, Vector3 byVector) { return default; }
    }
}
