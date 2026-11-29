using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using DG.Tweening.Core;
using DG.Tweening.Core.Enums;

namespace DG.Tweening
{
    public sealed class Sequence : Tween
    {
        internal readonly List<Tween> sequencedTweens;
        private readonly List<ABSSequentiable> _sequencedObjs;
        internal float lastTweenInsertTime;

        internal Sequence() { }

        internal static Sequence DoInsert(Sequence inSequence, Tween t, float atPosition) { return default; }
        internal override float UpdateDelay(float elapsed) { return default; }
        internal override void Reset() { }
        internal override bool Startup() { return default; }
        internal override bool ApplyTween(float prevPosition, int prevCompletedLoops, int newCompletedSteps, bool useInversePosition, DG.Tweening.Core.Enums.UpdateMode updateMode, UpdateNotice updateNotice) { return default; }
        internal static void Setup(Sequence s) { }
        internal static bool DoStartup(Sequence s) { return default; }
        internal static bool DoApplyTween(Sequence s, float prevPosition, int prevCompletedLoops, int newCompletedSteps, bool useInversePosition, DG.Tweening.Core.Enums.UpdateMode updateMode) { return default; }
        private static bool ApplyInternalCycle(Sequence s, float fromPos, float toPos, DG.Tweening.Core.Enums.UpdateMode updateMode, bool useInverse, bool prevPosIsInverse, bool multiCycleStep = false) { return default; }
        private static void StableSortSequencedObjs(List<ABSSequentiable> list) { }
        private static bool IsAnyCallbackSet(Sequence s) { return default; }
    }
}
