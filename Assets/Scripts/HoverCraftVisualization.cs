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
        },
        alphas = new ThrustersColorAlphaKey[]
        {
            new ThrustersColorAlphaKey { alpha = 0f, time = 0f },
            new ThrustersColorAlphaKey { alpha = 1f, time = 0.09999237f },
            new ThrustersColorAlphaKey { alpha = 1f, time = 0.4764782f },
            new ThrustersColorAlphaKey { alpha = 0f, time = 1f }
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

    private void Awake()
    {
        unoccupiedTime = Time.time;
        thrustersColor = CreateGradient(DefaultThrustersColor);
    }

    public void Init(Transform hoverCraftHull, VehicleSeatManager vsm, float maxHealthVal, MVRuntimeDataVariableClampedFloat health, bool inSpawner, HoverCraftVisualizationSettings hoverCraftVisualizationSettings)
    {
        localHoverCraftHullRootBasePosition = hoverCraftHullRoot.transform.localPosition;
        isInSpawner = inSpawner;
        vehicleSeatManager = vsm;
        Vector3 localPosition = hoverCraftHull.localPosition;
        Quaternion localRotation = hoverCraftHull.localRotation;
        hoverCraftHull.parent = hoverCraftHullRoot;
        hoverCraftHull.localPosition = localPosition;
        hoverCraftHull.localRotation = localRotation;
        prevWorldPosition = transform.position;
        prevWorldPosition.y = 0f;
        prevWorldRot = transform.rotation;
        maxHealth = maxHealthVal;
        prevHealth = health.Value;
        health.OnChange = (MVRuntimeDataVariable.OnChangeDelegate)Delegate.Combine(health.OnChange, (MVRuntimeDataVariable.OnChangeDelegate)((object healthVal) =>
        {
            OnHealthChange((float)healthVal);
        }));
        vehicleBlinker.Init(hoverCraftHull.gameObject.GetComponentsInChildren<MeshFilter>());
        vehicleBlinker.Visible = true;
        UpdateSettings(hoverCraftVisualizationSettings);
        if (isInSpawner)
        {
            enabled = false;
        }
    }

    private void OnEnable()
    {
        vehicleBlinker.enabled = true;
        ActivateThrusters();
        smoothMoveSpeed = 0f;
        smoothPitchFactor = 0f;
        prevWorldPosition = transform.position;
    }

    private void ActivateThrusters()
    {
        foreach (HoverCraftThruster hoverCraftThruster in hoverCraftThrusters)
        {
            hoverCraftThruster.UpdateSize(thrustersSize);
            hoverCraftThruster.UpdateColor(thrustersColor);
            hoverCraftThruster.ToggleOnOff(useThrusters);
        }
    }

    private void OnDisable()
    {
        if (vehicleBlinker != null)
        {
            vehicleBlinker.enabled = false;
        }
        foreach (HoverCraftThruster hoverCraftThruster in hoverCraftThrusters)
        {
            if (hoverCraftThruster != null)
            {
                hoverCraftThruster.Disable();
            }
        }
        if (fire != null)
        {
            fire.Clear();
        }
    }

    private void OnHealthChange(float newHealth)
    {
        if (newHealth < maxHealth && !damageSmokeEmitter.isPlaying)
        {
            damageSmokeEmitter.Play();
            ParticleSystem.EmissionModule emission = fire.emission;
            emission.enabled = true;
        }
        if (newHealth >= maxHealth && damageSmokeEmitter.isPlaying)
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

    private void HandleUnoccupiedVehicle()
    {
        if (!vehicleIsUnoccupied && vehicleSeatManager.OccupiedSeatsCount == 0)
        {
            unoccupiedTime = Time.time;
            vehicleIsUnoccupied = true;
        }
        if (vehicleIsUnoccupied && vehicleSeatManager.OccupiedSeatsCount > 0)
        {
            vehicleIsUnoccupied = false;
        }
        if (vehicleIsUnoccupied && 30f - (Time.time - unoccupiedTime) < 3f)
        {
            vehicleBlinker.StartBlinking(BlinkType.AboutToExpire, 0.3f);
        }
    }

    private void PassiveAnim()
    {
        hoverCraftHullRoot.transform.localPosition = hoverOffset + Vector3.up * (Mathf.Sin(Time.realtimeSinceStartup / HoverPeriod) * HoverAmplitude) + localHoverCraftHullRootBasePosition;
    }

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

    private void CalculateMovementValues()
    {
        Vector3 position = transform.position;
        position.y = 0f;
        Vector3 b = (position - prevWorldPosition) / Time.deltaTime;
        moveSpeed = b.magnitude;
        float num = smoothMoveSpeed;
        smoothMoveSpeed = Mathf.SmoothStep(smoothMoveSpeed, moveSpeed, Time.deltaTime * 5f);
        smoothVelocity = Vector3.Lerp(smoothVelocity, b, Time.deltaTime * 5f);
        signedAcceleration = (smoothMoveSpeed - num) / Time.deltaTime;
        prevWorldPosition = position;
    }

    private void AnimateHullSpeed()
    {
        float num = Vector3.Dot((transform.rotation * Vector3.forward).normalized, smoothVelocity);
        num = ((num > 0f) ? 1f : (-1f));
        smoothAcceleration = Mathf.SmoothStep(smoothAcceleration, signedAcceleration * num, Time.deltaTime * 5f);
        smoothPitchFactor = Mathf.SmoothStep(smoothPitchFactor, smoothAcceleration * pitchFactor, Time.deltaTime * pitchSpeedTime);
        hoverCraftHullRoot.localRotation *= Quaternion.AngleAxis(Mathf.Clamp(smoothPitchFactor, 0f - pitchMax, pitchMax), Vector3.right);
    }

    private void HandleSound()
    {
        moving.volume = Mathf.Clamp(smoothMoveSpeed / 70f, 0.03f, 1f);
    }

    public void UpdateSettings(HoverCraftVisualizationSettings hoverCraftVisualizationSettings)
    {
        useThrusters = hoverCraftVisualizationSettings.useThruster;
        thrustersSize = hoverCraftVisualizationSettings.thrustersSize;
        thrustersColor = CreateGradient(hoverCraftVisualizationSettings.thrustersColor);
        ActivateThrusters();
        if (!useThrusters)
        {
            HoverAmplitude = 0f;
        }
    }

    private static Gradient CreateGradient(ThrustersColor thrustersColor)
    {
        GradientColorKey[] array = new GradientColorKey[thrustersColor.colors.Length];
        for (int i = 0; i < thrustersColor.colors.Length; i++)
        {
            ThrustersColorColorKey thrustersColorColorKey = thrustersColor.colors[i];
            array[i] = new GradientColorKey(new Color(thrustersColorColorKey.color.r, thrustersColorColorKey.color.g, thrustersColorColorKey.color.b, 1f), thrustersColorColorKey.time);
        }
        GradientAlphaKey[] array2 = new GradientAlphaKey[thrustersColor.alphas.Length];
        for (int j = 0; j < thrustersColor.alphas.Length; j++)
        {
            ThrustersColorAlphaKey thrustersColorAlphaKey = thrustersColor.alphas[j];
            array2[j] = new GradientAlphaKey(thrustersColorAlphaKey.alpha, thrustersColorAlphaKey.time);
        }
        Gradient gradient = new Gradient();
        gradient.colorKeys = array;
        gradient.alphaKeys = array2;
        gradient.mode = GradientMode.Blend;
        return gradient;
    }
}
