using System;
using System.Collections.Generic;
using UGUI.Desktop.Scripts.EditMode.SettingsBoxes.Camera;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class PostProcessingManager : MonoBehaviour
{
    private static readonly Dictionary<PostProcessKey, Pass> PostProcessKeyToPassMap = new Dictionary<PostProcessKey, Pass>
    {
        { PostProcessKey.AMBIENT_OCCLUSION, Pass.AO_DOF },
        { PostProcessKey.BLOOM, Pass.BLOOM },
        { PostProcessKey.DOF, Pass.AO_DOF },
        { PostProcessKey.COLORS, Pass.COLOR_VIGNETTE_GRAIN },
        { PostProcessKey.VINGETTE, Pass.COLOR_VIGNETTE_GRAIN },
        { PostProcessKey.GRAIN, Pass.COLOR_VIGNETTE_GRAIN },
        { PostProcessKey.LENS_DISTORTION, Pass.LENS_DISTORTION }
    };

    public static Action<bool> OnGameHasPostProcessingChanged;
    public static Action<bool> OnIsPostProcessEffectsEnabledChanged;
    public static Action<bool> OnPostProcessCameraCubeAddedRemoved;
    public static PostProcessingSettings CurrentPostProcessingSettings;
    private static bool isPostProcessEffectsEnabled;
    private static bool hasGamePostProcessEffects;
    [SerializeField]
    private Shader postProcessShader;
    [SerializeField]
    private Shader resampleShader;
    private Material postProcessMaterial;
    private Material resampleMaterial;
    private Vector2Int storedTextureResolution;
    private int resampleIterations;
    private readonly Dictionary<PostProcessKey, string> activeEffectsStrings = new Dictionary<PostProcessKey, string>();
    private readonly HashSet<PostProcessKey> activeEffects = new HashSet<PostProcessKey>();
    private readonly Dictionary<Pass, int> activePasses = new Dictionary<Pass, int>();

    public static bool IsPostProcessEffectsEnabled
    {
        get
        {
            return isPostProcessEffectsEnabled;
        }
        set
        {
            isPostProcessEffectsEnabled = value;
            OnIsPostProcessEffectsEnabledChanged?.Invoke(value);
        }
    }

    public static bool HasGamePostProcessEffects
    {
        get
        {
            return hasGamePostProcessEffects;
        }
        set
        {
            hasGamePostProcessEffects = value;
            OnGameHasPostProcessingChanged?.Invoke(value);
        }
    }

    private enum Pass
    {
        AO_DOF = 0,
        BLOOM = 1,
        COLOR_VIGNETTE_GRAIN = 2,
        LENS_DISTORTION = 3
    }

    private enum PostProcessKey
    {
        AMBIENT_OCCLUSION = 0,
        BLOOM = 1,
        DOF = 2,
        COLORS = 3,
        VINGETTE = 4,
        GRAIN = 5,
        LENS_DISTORTION = 6
    }

    public PostProcessingManager() { }
    static PostProcessingManager() { }

    private void Awake() { }
    public bool Initialize(PostProcessingSettings data) { return default; }
    private void OnRenderImage(RenderTexture src, RenderTexture dst) { }
    private RenderTexture GetReSampledTexture(RenderTexture src) { return default; }
    private void SetEffectActiveState(PostProcessKey key, bool isActive) { }
    private bool SetPostProcessingColorValues(PostProcessingColorSettings colorSettings) { return default; }
    private bool SetPostProcessingBloomValues(PostProcessingBloomSettings bloomSettings) { return default; }
    private bool SetPostProcessingAmbientOcclusionValues(PostProcessingAmbientOcclusionSettings aoSettings) { return default; }
    private bool SetPostProcessingDepthOfFieldValues(PostProcessingDepthOfFieldSettings dofSettings) { return default; }
    private bool SetPostProcessingVignetteValues(PostProcessingVignetteSettings vignetteSettings) { return default; }
    private bool SetPostProcessingGrainValues(PostProcessingGrainSettings grainSettings) { return default; }
    private bool SetPostProcessingLensDistortionValues(PostProcessingLensDistortionSettings lensDistortionSettings) { return default; }
    private void HandlePostProcessCubeAddedRemoved(bool cubeAddedRemoved) { }
    private void OnDestroy() { }
}
