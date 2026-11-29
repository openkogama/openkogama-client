using System;
using System.Reflection;
using System.Runtime.InteropServices;
using DG.Tweening.Core;
using DG.Tweening.Core.Enums;

namespace DG.Tweening
{
    public abstract class Tween : ABSSequentiable
    {
        public float timeScale;
        public bool isBackwards;
        internal bool isInverted;
        public object id;
        public string stringId;
        public int intId;
        public object target;
        internal UpdateType updateType;
        internal bool isIndependentUpdate;
        public TweenCallback onPlay;
        public TweenCallback onPause;
        public TweenCallback onRewind;
        public TweenCallback onUpdate;
        public TweenCallback onStepComplete;
        public TweenCallback onComplete;
        public TweenCallback onKill;
        public TweenCallback<int> onWaypointChange;
        internal bool isFrom;
        internal bool isBlendable;
        internal bool isRecyclable;
        internal bool isSpeedBased;
        internal bool autoKill;
        internal float duration;
        internal int loops;
        internal LoopType loopType;
        internal float delay;
        internal Ease easeType;
        internal EaseFunction customEase;
        public float easeOvershootOrAmplitude;
        public float easePeriod;
        public string debugTargetId;
        internal System.Type typeofT1;
        internal System.Type typeofT2;
        internal System.Type typeofTPlugOptions;
        internal bool isSequenced;
        internal Sequence sequenceParent;
        internal int activeId;
        internal SpecialStartupMode specialStartupMode;
        internal bool creationLocked;
        internal bool startupDone;
        internal float fullDuration;
        internal int completedLoops;
        internal bool isPlaying;
        internal bool isComplete;
        internal float elapsedDelay;
        internal bool delayComplete;
        internal int miscInt;

        public bool isRelative { get; internal set; }
        public bool active { get; internal set; }
        public bool hasLoops { get => default; }
        public bool playedOnce { get; private set; }
        public float position { get; internal set; }

        protected Tween() { }

        internal virtual void Reset() { }
        internal virtual float UpdateDelay(float elapsed) { return default; }
        internal abstract bool Startup();
        internal abstract bool ApplyTween(float prevPosition, int prevCompletedLoops, int newCompletedSteps, bool useInversePosition, DG.Tweening.Core.Enums.UpdateMode updateMode, UpdateNotice updateNotice);
        internal static bool DoGoto(Tween t, float toPosition, int toCompletedLoops, DG.Tweening.Core.Enums.UpdateMode updateMode) { return default; }
        internal static bool OnTweenCallback(TweenCallback callback, Tween t) { return default; }
        internal static bool OnTweenCallback<T>(TweenCallback<T> callback, Tween t, T param) { return default; }
    }
}
