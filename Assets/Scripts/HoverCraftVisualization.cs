using System;
using System.Collections.Generic;
using UnityEngine;
using WorldObjectTypes.HoverCraft.Shared;

public class HoverCraftVisualization : VehicleVisualizationBase
{
    public Transform hoverCraftHullRoot;
    public ParticleSystem damageSmokeEmitter;
    public ParticleSystem fire;
    public VehicleBlinker vehicleBlinker;
    private const bool DefaultUseThrusters = true;
    private bool useThrusters = true;
    public List<HoverCraftThruster> hoverCraftThrusters = new List<HoverCraftThruster>();
    public const float DefaultThrusterSize = 0.872f;
    public const float MinThrusterSize = 0.2f;
    public const float MaxThrusterSize = 0.95f;
    private float thrustersSize = 0.872f;
    public static readonly ThrustersColor DefaultThrustersColor = new ThrustersColor
    {
        colors = new ThrustersColorColorKey[]
        {
            new ThrustersColorColorKey { color = new ColorRGB { r = 1f, g = 1f, b = 1f }, time = 0.1558862f },
            new ThrustersColorColorKey { color = new ColorRGB { r = 0.098f, g = 1f, b = 0.961f }, time = 0.1911803f },
            new ThrustersColorColorKey { color = new ColorRGB { r = 0f, g = 0.412f, b = 1f }, time = 0.2735332f },
            new ThrustersColorColorKey { color = new ColorRGB { r = 0.184f, g = 0.392f, b = 0.745f }, time = 1f }
        }
    };
    private Gradient thrustersColor;
    public AudioSource moving;
    public float HoverPeriod = 0.8f;
    public float HoverAmplitude = 0.2f;
    public float rotateRollFactor = 7f;
    public float rollSpeed = 9.5f;
    public float rollMax = 30f;
    public float pitchMax = 30f;
    public float pitchSpeedTime = 10f;
    public float pitchFactor = 20f;
    public float damageParticleFactor = 10f;
    private readonly Vector3 hoverOffset;
    private float angleDiff;
    private Quaternion prevWorldRot = Quaternion.identity;
    private float maxHealth;
    private float prevHealth;
    private bool vehicleIsUnoccupied;
    private float unoccupiedTime;
    private const float VehicleAboutToBeRemovedTime = 3f;
    private Vector3 prevWorldPosition;
    private const float MinVolume = 0.03f;
    private float smoothMoveSpeed;
    private float smoothPitchFactor;
    private const float SmoothMoveSpeedTime = 5f;
    private Vector3 smoothVelocity = Vector3.zero;
    private float moveSpeed;
    private float smoothAcceleration;
    private float signedAcceleration;
    private VehicleSeatManager vehicleSeatManager;
    private Vector3 localHoverCraftHullRootBasePosition;

    public struct HoverCraftVisualizationSettings
    {
        public bool useThruster;
        public float thrustersSize;
        public ThrustersColor thrustersColor;
    }

    public HoverCraftVisualization() { }
    static HoverCraftVisualization() { }

    private void Awake()
    {
        unoccupiedTime = Time.time;
    }

    public void Init(Transform hoverCraftHull, VehicleSeatManager vsm, float maxHealthVal, MVRuntimeDataVariableClampedFloat health, bool inSpawner, HoverCraftVisualizationSettings hoverCraftVisualizationSettings) { }
    private void OnEnable() { }
    private void ActivateThrusters() { }
    private void OnDisable() { }

    private void OnHealthChange(float newHealth)
    {
        if (newHealth < maxHealth && !damageSmokeEmitter.isPlaying)
        {
            damageSmokeEmitter.Play();
            ParticleSystem.EmissionModule emission = fire.emission;
            emission.enabled = true;
        }
        if (newHealth == maxHealth && damageSmokeEmitter.isPlaying)
        {
            damageSmokeEmitter.Stop();
            ParticleSystem.EmissionModule emission2 = fire.emission;
            emission2.enabled = false;
            return;
        }
        if (prevHealth > newHealth)
        {
            vehicleBlinker.StartBlinking(BlinkType.Damage, 0.3f);
        }
        else if (prevHealth < newHealth)
        {
            vehicleBlinker.StartBlinking(BlinkType.Healing, 0.3f);
        }
        float num = (1f - newHealth / maxHealth) * damageParticleFactor;
        ParticleSystem.MainModule main = damageSmokeEmitter.main;
        main.startSizeMultiplier = num;
        prevHealth = newHealth;
        ParticleSystem.MainModule main2 = fire.main;
        main2.startSizeMultiplier = num * 0.3f;
    }

    private void Update()
    {
        AnimateHullInertia();
        CalculateMovementValues();
        AnimateHullSpeed();
        PassiveAnim();
        if (!isInSpawner)
        {
            HandleUnoccupiedVehicle();
        }
        HandleSound();
    }

    private void HandleUnoccupiedVehicle() { }
    private void PassiveAnim() { }

    private void AnimateHullInertia()
    {
        Vector3 vector = prevWorldRot * Vector3.forward;
        Vector3 vector2 = transform.rotation * Vector3.forward;
        angleDiff = Mathf.SmoothStep(angleDiff, MathFunctions.SignedAngle(vector.normalized, vector2.normalized, Vector3.up) / Time.deltaTime * rotateRollFactor, Time.deltaTime * rollSpeed);
        if (Mathf.Abs(angleDiff) < 0.0001f)
        {
            angleDiff = 0f;
        }
        prevWorldRot = transform.rotation;
        hoverCraftHullRoot.localRotation = Quaternion.AngleAxis(Mathf.Clamp(0f - angleDiff, 0f - rollMax, rollMax), Vector3.forward);
    }

    private void CalculateMovementValues() { }
    private void AnimateHullSpeed() { }
    private void HandleSound() { }
    public void UpdateSettings(HoverCraftVisualizationSettings hoverCraftVisualizationSettings) { }
    private static Gradient CreateGradient(ThrustersColor thrustersColor) { return default; }
}
