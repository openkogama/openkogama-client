using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace CodeStage.AntiCheat.Detectors
{
    [AddComponentMenu("Code Stage/Anti-Cheat Toolkit/Injection Detector")]
    public class InjectionDetector : ActDetectorBase
    {
        internal const string COMPONENT_NAME = "Injection Detector";
        internal const string FINAL_LOG_PREFIX = "[ACTk] Injection Detector: ";
        protected UnityAction<string> detectionActionWithArgument;
        private static int instancesInScene;
        private bool signaturesAreNotGenuine;
        private AllowedAssembly[] allowedAssemblies;
        private string[] hexTable;

        public static InjectionDetector Instance { get; private set; }
        private static InjectionDetector GetOrCreateInstance { get => default; }

        private class AllowedAssembly
        {
            public readonly string name;
            public readonly int[] hashes;

            public AllowedAssembly(string name, int[] hashes) { }
        }

        private InjectionDetector() { }

        public static void StartDetection() { }
        public static void StartDetection(UnityAction callback) { }
        public static void StartDetection(UnityAction<string> callback) { }
        public static void StopDetection() { }
        public static void Dispose() { }
        private void Awake() { }
        protected override void OnDestroy() { }
        private void OnLevelWasLoadedNew(Scene scene, LoadSceneMode mode) { }
        private void OnLevelLoadedCallback() { }
        private void StartDetectionInternal(UnityAction callback, UnityAction<string> callbackWithArgument) { }
        protected override void StartDetectionAutomatically() { }
        protected override void PauseDetector() { }
        protected override void ResumeDetector() { }
        protected override void StopDetectionInternal() { }
        protected override void DisposeInternal() { }
        private void OnCheatingDetected(string cause) { }
        private void OnNewAssemblyLoaded(object sender, AssemblyLoadEventArgs args) { }
        private bool FindInjectionInCurrentAssemblies(out string cause) { cause = default; return default; }
        private bool AssemblyAllowed(Assembly ass) { return default; }
        private void LoadAndParseAllowedAssemblies() { }
        private int GetAssemblyHash(Assembly ass) { return default; }
        private string PublicKeyTokenToString(byte[] bytes) { return default; }
    }
}
