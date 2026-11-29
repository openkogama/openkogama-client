using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkyboxManager : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField]
    private float skyContrast;
    [SerializeField]
    private AnimationCurve lightDuskDawnFalloff;
    [Header("Dependencies")]
    [SerializeField]
    private Light sunLight;
    [SerializeField]
    private Camera targetCamera;
    [SerializeField]
    private MeshRenderer horizontalPlane;
    public static readonly Color defaultColor;
    public static readonly Color brightAmbient;
    public const float defaultSunAngle = 80f;
    public const float defaultFogDensity = 0.007f;
    public Color currentColor;
    public float currentSunAngle;
    public float currentFogDensity;
    public SkyboxColorChangedDelegate OnSkyboxColorChanged;
    private List<MVSkybox> mvSkyboxes;
    private Color targetColor;
    private float targetSunAngle;
    private float targetFogDensity;
    private bool initialized;
    private bool pendingLateInitialization;

    public delegate void SkyboxColorChangedDelegate(Color newColor);

    public SkyboxManager() { }
    static SkyboxManager() { }

    public void RefreshColor() { }
    public void Add(MVSkybox skybox) { }
    public void Remove(MVSkybox skybox) { }
    private IEnumerator DoAnimate() { return default; }
    protected void Awake() { }
    public void Enable() { }
    public void Disable() { }
    protected void OnEnable() { }
    private void Initialize() { }
    private void CalcAndSetSkyboxSettings() { }
    private void ComputeSkyboxSettings(out Color color, out float sunAngle, out float fogDensity) { color = default; sunAngle = default; fogDensity = default; }
    private void SetColor(Color color, float sunAngle, float fogDensity) { }
    public static void ResetAmbientLight() { }
}
