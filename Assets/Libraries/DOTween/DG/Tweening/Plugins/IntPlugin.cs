using System;
using System.Reflection;
using System.Runtime.InteropServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;

namespace DG.Tweening.Plugins
{
    public class IntPlugin : ABSTweenPlugin<int, int, NoOptions>
    {
        public IntPlugin() { }

        public override void Reset(TweenerCore<int, int, NoOptions> t) { }
        public override void SetFrom(TweenerCore<int, int, NoOptions> t, bool isRelative) { }
        public override int ConvertToStartValue(TweenerCore<int, int, NoOptions> t, int value) { return default; }
        public override void SetRelativeEndValue(TweenerCore<int, int, NoOptions> t) { }
        public override void SetChangeValue(TweenerCore<int, int, NoOptions> t) { }
        public override float GetSpeedBasedDuration(NoOptions options, float unitsXSecond, int changeValue) { return default; }
        public override void EvaluateAndApply(NoOptions options, Tween t, bool isRelative, DOGetter<int> getter, DOSetter<int> setter, float elapsed, int startValue, int changeValue, float duration, bool usingInversePosition, int newCompletedSteps, UpdateNotice updateNotice) { }
    }
}
