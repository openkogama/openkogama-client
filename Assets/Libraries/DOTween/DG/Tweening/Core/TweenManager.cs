using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using DG.Tweening;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Options;

namespace DG.Tweening.Core
{
    internal static class TweenManager
    {
        internal static bool isUnityEditor;
        internal static int maxActive;
        internal static int maxTweeners;
        internal static int maxSequences;
        internal static bool hasActiveTweens;
        internal static bool hasActiveDefaultTweens;
        internal static bool hasActiveLateTweens;
        internal static bool hasActiveFixedTweens;
        internal static bool hasActiveManualTweens;
        internal static int totActiveTweens;
        internal static int totActiveDefaultTweens;
        internal static int totActiveLateTweens;
        internal static int totActiveFixedTweens;
        internal static int totActiveManualTweens;
        internal static int totActiveTweeners;
        internal static int totActiveSequences;
        internal static int totPooledTweeners;
        internal static int totPooledSequences;
        internal static int totTweeners;
        internal static int totSequences;
        internal static bool isUpdateLoop;
        internal static Tween[] _activeTweens;
        private static Tween[] _pooledTweeners;
        private static readonly Stack<Tween> _PooledSequences;
        private static readonly List<Tween> _KillList;
        private static readonly Dictionary<Tween, TweenLink> _TweenLinks;
        private static int _totTweenLinks;
        private static int _maxActiveLookupId;
        private static bool _requiresActiveReorganization;
        private static int _reorganizeFromId;
        private static int _minPooledTweenerId;
        private static int _maxPooledTweenerId;
        private static bool _despawnAllCalledFromUpdateLoopCallback;

        internal enum CapacityIncreaseMode
        {
            TweenersAndSequences = 0,
            TweenersOnly = 1,
            SequencesOnly = 2
        }

        static TweenManager() { }

        internal static TweenerCore<T1, T2, TPlugOptions> GetTweener<T1, T2, TPlugOptions>() where TPlugOptions : struct, IPlugOptions { return default; }
        internal static DG.Tweening.Sequence GetSequence() { return default; }
        internal static void SetUpdateType(Tween t, UpdateType updateType, bool isIndependentUpdate) { }
        internal static void AddActiveTweenToSequence(Tween t) { }
        internal static void Despawn(Tween t, bool modifyActiveLists = true) { }
        internal static void PurgeAll(bool isApplicationQuitting) { }
        internal static void PurgePools() { }
        private static void RemoveTweenLink(Tween t) { }
        internal static void ResetCapacities() { }
        internal static void SetCapacities(int tweenersCapacity, int sequencesCapacity) { }
        internal static void Update(UpdateType updateType, float deltaTime, float independentTime) { }
        internal static bool Update(Tween t, float deltaTime, float independentTime, bool isSingleTweenManualUpdate) { return default; }
        internal static int FilteredOperation(DG.Tweening.Core.Enums.OperationType operationType, FilterType filterType, object id, bool optionalBool, float optionalFloat, object optionalObj = null, object[] optionalArray = null) { return default; }
        internal static bool Complete(Tween t, bool modifyActiveLists = true, DG.Tweening.Core.Enums.UpdateMode updateMode = DG.Tweening.Core.Enums.UpdateMode.Goto) { return default; }
        internal static bool Flip(Tween t) { return default; }
        internal static void ForceInit(Tween t, bool isSequenced = false) { }
        internal static bool Goto(Tween t, float to, bool andPlay = false, DG.Tweening.Core.Enums.UpdateMode updateMode = DG.Tweening.Core.Enums.UpdateMode.Goto) { return default; }
        internal static bool Pause(Tween t) { return default; }
        internal static bool Play(Tween t) { return default; }
        internal static bool PlayBackwards(Tween t) { return default; }
        internal static bool PlayForward(Tween t) { return default; }
        internal static bool Restart(Tween t, bool includeDelay = true, float changeDelayTo = -1f) { return default; }
        internal static bool Rewind(Tween t, bool includeDelay = true) { return default; }
        internal static bool SmoothRewind(Tween t) { return default; }
        internal static bool TogglePause(Tween t) { return default; }
        private static void MarkForKilling(Tween t, bool isSingleTweenManualUpdate = false) { }
        private static void EvaluateTweenLink(Tween t) { }
        private static void AddActiveTween(Tween t) { }
        private static void ReorganizeActiveTweens() { }
        private static void DespawnActiveTweens(List<Tween> tweens) { }
        private static void RemoveActiveTween(Tween t) { }
        private static void ClearTweenArray(Tween[] tweens) { }
        private static void IncreaseCapacities(CapacityIncreaseMode increaseMode) { }
        private static void ManageOnRewindCallbackWhenAlreadyRewinded(Tween t, bool isPlayBackwardsOrSmoothRewind) { }
    }
}
