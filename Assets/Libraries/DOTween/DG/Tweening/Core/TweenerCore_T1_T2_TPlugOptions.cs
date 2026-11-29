using System;
using System.Reflection;
using System.Runtime.InteropServices;
using DG.Tweening;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;

namespace DG.Tweening.Core
{
    public class TweenerCore<T1, T2, TPlugOptions> : Tweener
        where TPlugOptions : struct, IPlugOptions
    {
        public T2 startValue;
        public T2 endValue;
        public T2 changeValue;
        public TPlugOptions plugOptions;
        public DOGetter<T1> getter;
        public DOSetter<T1> setter;
        internal ABSTweenPlugin<T1, T2, TPlugOptions> tweenPlugin;
        private System.Type _colorType;
        private System.Type _color32Type;

        internal TweenerCore() { }

        internal override Tweener SetFrom(bool relative) { return default; }
        internal sealed override void Reset() { }
        internal override float UpdateDelay(float elapsed) { return default; }
        internal override bool Startup() { return default; }
        internal override bool ApplyTween(float prevPosition, int prevCompletedLoops, int newCompletedSteps, bool useInversePosition, DG.Tweening.Core.Enums.UpdateMode updateMode, UpdateNotice updateNotice) { return default; }
    }
}
