using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SplashController : StreamedAudioClip.IReceiver
{
    [Header("Rings")]
    [SerializeField]
    private ParticleSystem waterRingParticles;
    [SerializeField]
    private float timeBeforeNewRingIsEmitted;
    [SerializeField]
    private float distanceBeforeNewRingIsEmitted;
    [Header("Splash")]
    [SerializeField]
    private ParticleSystem waterSplashParticles;
    [SerializeField]
    [Tooltip("Actual number is based off avatar speed.")]
    private float baseNumberOfSplashParticles;
    [Range(0f, 4f)]
    [SerializeField]
    [Tooltip("Actual number is based off avatar speed.")]
    private float baseSplashParticlesSpeed;
    [SerializeField]
    private Color splashTint;
    [Header("Pillar")]
    [SerializeField]
    private ParticleSystem waterPillarParticles;
    [Range(0f, 10f)]
    [SerializeField]
    private float waterPillarDensity;
    [SerializeField]
    private Color pillarTint;
    [Header("Sound")]
    [Range(0f, 1f)]
    [SerializeField]
    private float splashSoundVolume;
    [SerializeField]
    private StreamedAudioClip streamedSplashSound;
    private AudioClip splashSound;
    private static int currentObjectID;
    private static readonly Dictionary<int, ObjectData> objectIDToData;

    public int NewObjectID { get => default; }

    private class ObjectData
    {
        public float TimeSinceLastRingEmission { get; set; }
        public Vector3 LastRingPosition { get; set; }
        public int LastFrameInWater { get; set; }
        public bool IsInWater { get; set; }

        public ObjectData() { }
    }

    public SplashController() { }
    static SplashController() { }

    public void Initialize() { }
    public void Destroy() { }
    public void CleanUpInactiveObjectIDs() { }
    public void WaterSplash(Bounds bounds, Vector3 velocity, int objectID) { }
    private float CalcSplashSoundVolume(Vector3 velocity) { return default; }
    private static ObjectData GetObjectData(int objectID) { return default; }
    private static Vector3 BoundsToPosition(Bounds b) { return default; }
    private void EmitWaterRing(Vector3 position) { }
    private void EmitWaterSplash(Vector3 position, Vector3 velocity) { }
    private void EmitWaterPillar(Vector3 position, Vector3 impactVelocity) { }
    public void OnAudioReceived(AudioClip a) { }
}
