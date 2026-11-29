using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using DG.Tweening;
using UnityEngine;

namespace DG.Tweening.Core
{
    [AddComponentMenu("")]
    public class DOTweenComponent : MonoBehaviour, IDOTweenInit
    {
        public int inspectorUpdater;
        private float _unscaledTime;
        private float _unscaledDeltaTime;
        private bool _paused;
        private float _pausedTime;
        private bool _isQuitting;
        private bool _duplicateToDestroy;

        public DOTweenComponent() { }

        private void Awake() { }
        private void Start() { }
        private void Update() { }
        private void LateUpdate() { }
        private void FixedUpdate() { }
        private void OnDrawGizmos() { }
        private void OnDestroy() { }
        public void OnApplicationPause(bool pauseStatus) { }
        private void OnApplicationQuit() { }
        public IDOTweenInit SetCapacity(int tweenersCapacity, int sequencesCapacity) { return default; }
        internal IEnumerator WaitForCompletion(Tween t) { return default; }
        internal IEnumerator WaitForRewind(Tween t) { return default; }
        internal IEnumerator WaitForKill(Tween t) { return default; }
        internal IEnumerator WaitForElapsedLoops(Tween t, int elapsedLoops) { return default; }
        internal IEnumerator WaitForPosition(Tween t, float position) { return default; }
        internal IEnumerator WaitForStart(Tween t) { return default; }
        internal static void Create() { }
        internal static void DestroyInstance() { }
    }
}
