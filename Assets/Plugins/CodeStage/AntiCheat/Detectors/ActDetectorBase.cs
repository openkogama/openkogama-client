using System;
using UnityEngine;
using UnityEngine.Events;

namespace CodeStage.AntiCheat.Detectors
{
    [AddComponentMenu("")]
    public abstract class ActDetectorBase : MonoBehaviour
    {
        protected const string CONTAINER_NAME = "Anti-Cheat Toolkit Detectors";
        protected const string MENU_PATH = "Code Stage/Anti-Cheat Toolkit/";
        protected const string GAME_OBJECT_MENU_PATH = "GameObject/Create Other/Code Stage/Anti-Cheat Toolkit/";
        protected static GameObject detectorsContainer;
        [Tooltip("Automatically start detector. Detection Event will be called on detection.")]
        public bool autoStart;
        [Tooltip("Detector will survive new level (scene) load if checked.")]
        public bool keepAlive;
        [Tooltip("Automatically dispose Detector after firing callback.")]
        public bool autoDispose;
        [SerializeField]
        protected UnityEvent detectionEvent;
        protected UnityAction detectionAction;
        [SerializeField]
        protected bool detectionEventHasListener;
        protected bool isRunning;
        protected bool started;

        protected ActDetectorBase() { }

        private void Start() { }
        private void OnEnable() { }
        private void OnDisable() { }
        private void OnApplicationQuit() { }
        protected virtual void OnDestroy() { }
        protected virtual bool Init(ActDetectorBase instance, string detectorName) { return default; }
        protected virtual void DisposeInternal() { }
        protected virtual bool DetectorHasAdditionalCallbacks() { return default; }
        internal virtual void OnCheatingDetected() { }
        protected abstract void StartDetectionAutomatically();
        protected abstract void StopDetectionInternal();
        protected abstract void PauseDetector();
        protected abstract void ResumeDetector();
    }
}
