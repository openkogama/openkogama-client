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
    public class DoublePlugin : ABSTweenPlugin<double, double, NoOptions>
    {
        public DoublePlugin() { }

        public override void Reset(TweenerCore<double, double, NoOptions> t) { }
        public override void SetFrom(TweenerCore<double, double, NoOptions> t, bool isRelative) { }
        public override double ConvertToStartValue(TweenerCore<double, double, NoOptions> t, double value) { return default; }
        public override void SetRelativeEndValue(TweenerCore<double, double, NoOptions> t) { }
        public override void SetChangeValue(TweenerCore<double, double, NoOptions> t) { }
        public override float GetSpeedBasedDuration(NoOptions options, float unitsXSecond, double changeValue) { return default; }
        public override void EvaluateAndApply(NoOptions options, Tween t, bool isRelative, DOGetter<double> getter, DOSetter<double> setter, float elapsed, double startValue, double changeValue, float duration, bool usingInversePosition, int newCompletedSteps, UpdateNotice updateNotice) { }
    }
}
