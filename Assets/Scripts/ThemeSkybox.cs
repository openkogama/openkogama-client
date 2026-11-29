using System;
using UnityEngine;

public class ThemeSkybox : ThemeComponent
{
    [SerializeField]
    private PlatformSpecificMaterial skyboxMaterialSerialized;
    private Material skyboxMaterial;
    [SerializeField]
    [Tooltip("Color at the top pole of skybox sphere")]
    private Color _topColor;
    [SerializeField]
    [Tooltip("Color at the bottom pole of skybox sphere")]
    private Color _bottomColor;
    [SerializeField]
    private bool fogEnabled;
    [Range(0f, 0.5f)]
    [SerializeField]
    private float fogDensity;
    [SerializeField]
    private float fogStartDist;
    [SerializeField]
    private float fogEndDist;
    [SerializeField]
    private Color _starsTint;
    [Range(0f, 10f)]
    [SerializeField]
    [Tooltip("Reduction in stars apparent brightness closer to the horizon")]
    private float _starsExtinction;
    [Range(0f, 25f)]
    [SerializeField]
    [Tooltip("Variation in stars apparent brightness caused by the atmospheric turbulence")]
    private float _starsTwinklingSpeed;
    [SerializeField]
    private FlareLight _sun;
    [SerializeField]
    private Color _sunTint;
    [Range(0.1f, 3f)]
    [SerializeField]
    private float _sunSize;
    [Range(0.01f, 2f)]
    [SerializeField]
    [Tooltip("Actual flare brightness depends on sun tint alpha, and this property is just a coefficient for that value")]
    private float _sunFlareBrightness;
    [Range(0f, 1f)]
    [SerializeField]
    private float _sunLightContrast;
    [Range(0f, 8f)]
    [SerializeField]
    private float _sunLightIntensity;
    [SerializeField]
    private FlareLight _moon;
    [SerializeField]
    private Color _moonTint;
    [Range(0.1f, 3f)]
    [SerializeField]
    private float _moonSize;
    [Range(0.01f, 2f)]
    [SerializeField]
    [Tooltip("Actual flare brightness depends on moon tint alpha, and this property is just a coefficient for that value")]
    private float _moonFlareBrightness;
    [Range(0f, 1f)]
    [SerializeField]
    private float _moonLightContrast;
    [Range(0f, 8f)]
    [SerializeField]
    private float _moonLightIntensity;
    [Range(-0.75f, 0.75f)]
    [SerializeField]
    [Tooltip("Height of the clouds relative to the horizon")]
    private float _cloudsHeight;
    [Range(0f, 1f)]
    [SerializeField]
    [Tooltip("Distance between the cloud waves")]
    private float _cloudsOffset;
    [Range(-50f, 50f)]
    [SerializeField]
    [Tooltip("Rotation of the clouds around the positive y axis")]
    private float _cloudsRotationSpeed;
    [Range(0f, 10f)]
    [SerializeField]
    [Tooltip("Adjusts the brightness of the skybox")]
    private float _exposure;
    [SerializeField]
    private AnimationCurve lightIntensityByEmitterHeight;
    private Material previousSkyboxMaterial;
    private CameraClearFlags previousClearFlags;
    private float sunAngle;
    private float moonAngle;

    public Material Material { get => default; }
    public Color TopColor { get => default; set { } }
    public Color BottomColor { get => default; set { } }
    public bool FogEnabled { get => default; set { } }
    public float FogDensity { get => default; set { } }
    public float FogStartDistance { get => default; set { } }
    public float FogEndDistance { get => default; set { } }
    public Color StarsTint { get => default; set { } }
    public float StarsExtinction { get => default; set { } }
    public float StarsTwinklingSpeed { get => default; set { } }
    public Light SunLight { get => default; }
    public LensFlare SunFlare { get => default; }
    public Color SunTint { get => default; set { } }
    public float SunSize { get => default; set { } }
    public float SunLightContrast { get => default; set { } }
    public float SunLightIntensity { get => default; set { } }
    public float SunFlareBrightness { get => default; set { } }
    public float SunHeight { set { } }
    public float SunAxisDegrees { set { } }
    public Quaternion SunRotation { get => default; set { } }
    public Light MoonLight { get => default; }
    public LensFlare MoonFlare { get => default; }
    public float MoonSize { get => default; set { } }
    public Color MoonTint { get => default; set { } }
    public float MoonLightContrast { get => default; set { } }
    public float MoonLightIntensity { get => default; set { } }
    public float MoonFlareBrightness { get => default; set { } }
    public float MoonHeight { set { } }
    public float MoonAxisDegrees { set { } }
    public Quaternion MoonRotation { get => default; set { } }
    public float CloudsHeight { get => default; set { } }
    public float CloudsOffset { get => default; set { } }
    public float CloudsRotationSpeed { get => default; set { } }
    public float Exposure { get => default; set { } }
    private Skybox Skybox { get => default; }
    private Camera Camera { get => default; }

    [Serializable]
    private class PlatformSpecificMaterial
    {
        [SerializeField]
        private Material skyboxMaterialAndroid;
        [SerializeField]
        private Material skyboxMaterialStandalone;
        [SerializeField]
        private Material skyboxMaterialWebGL;

        public PlatformSpecificMaterial() { }

        public static implicit operator Material(PlatformSpecificMaterial m) { return default; }
    }

    public ThemeSkybox() { }

    protected void Awake() { }
    protected void OnDestroy() { }
    public override void Activate() { }
    public override void Deactivate() { }
    public void RecalculateSunLight() { }
    public void RecalculateMoonLight() { }
    public void RecalculateFogColor() { }
    private void ApplyRenderSettings() { }
}
