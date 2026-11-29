using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;

namespace DG.Tweening.Plugins
{
    public class StringPlugin : ABSTweenPlugin<string, string, StringOptions>
    {
        private static readonly StringBuilder _Buffer;
        private static readonly List<char> _OpenedTags;

        public StringPlugin() { }
        static StringPlugin() { }

        public override void SetFrom(TweenerCore<string, string, StringOptions> t, bool isRelative) { }
        public override void Reset(TweenerCore<string, string, StringOptions> t) { }
        public override string ConvertToStartValue(TweenerCore<string, string, StringOptions> t, string value) { return default; }
        public override void SetRelativeEndValue(TweenerCore<string, string, StringOptions> t) { }
        public override void SetChangeValue(TweenerCore<string, string, StringOptions> t) { }
        public override float GetSpeedBasedDuration(StringOptions options, float unitsXSecond, string changeValue) { return default; }
        public override void EvaluateAndApply(StringOptions options, Tween t, bool isRelative, DOGetter<string> getter, DOSetter<string> setter, float elapsed, string startValue, string changeValue, float duration, bool usingInversePosition, int newCompletedSteps, UpdateNotice updateNotice) { }
        private StringBuilder Append(string value, int startIndex, int length, bool richTextEnabled) { return default; }
        private char[] ScrambledCharsToUse(StringOptions options) { return default; }
    }
}
