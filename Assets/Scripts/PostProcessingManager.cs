using System;
using System.Collections.Generic;
using System.Linq;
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

    private void Awake()
    {
        postProcessMaterial = new Material(postProcessShader);
        resampleMaterial = new Material(resampleShader);
        postProcessMaterial.hideFlags = HideFlags.HideAndDontSave;
        resampleMaterial.hideFlags = HideFlags.HideAndDontSave;
        if (TouchControls.Available)
        {
            Toggle(IsPostProcessEffectsEnabled);
            if (TryGetComponent(out Camera view))
            {
                view.depthTextureMode = DepthTextureMode.None;
            }
            OnIsPostProcessEffectsEnabledChanged += Toggle;
        }
        OnPostProcessCameraCubeAddedRemoved = (Action<bool>)Delegate.Combine(OnPostProcessCameraCubeAddedRemoved, new Action<bool>(HandlePostProcessCubeAddedRemoved));
    }

    private void Toggle(bool on)
    {
        enabled = on;
    }

    public bool Initialize(PostProcessingSettings data)
    {
        CurrentPostProcessingSettings = data;
        bool flag = SetPostProcessingColorValues(data.colorSettings) | SetPostProcessingBloomValues(data.bloomSettings) | SetPostProcessingAmbientOcclusionValues(data.ambientOcclusionSettings) | SetPostProcessingDepthOfFieldValues(data.depthOfFieldSettings) | SetPostProcessingVignetteValues(data.vignetteSettings) | SetPostProcessingGrainValues(data.grainSettings) | SetPostProcessingLensDistortionValues(data.lensDistortionSettings);
        postProcessMaterial.shaderKeywords = activeEffectsStrings.Values.ToArray();
        if (flag != HasGamePostProcessEffects)
        {
            IsPostProcessEffectsEnabled = flag;
        }
        if (!TouchControls.Available)
        {
            Camera.main.depthTextureMode |= DepthTextureMode.Depth;
        }
        return flag;
    }

    private void OnRenderImage(RenderTexture src, RenderTexture dst)
    {
        if (!IsPostProcessEffectsEnabled)
        {
            Graphics.Blit(src, dst);
            return;
        }
        if (src.width != storedTextureResolution.x || src.height != storedTextureResolution.y)
        {
            storedTextureResolution = new Vector2Int(src.width, src.height);
            SetPostProcessingVignetteValues(CurrentPostProcessingSettings.vignetteSettings);
        }
        RenderTexture rtA = RenderTexture.GetTemporary(src.width, src.height, 0, src.format);
        RenderTexture rtB = RenderTexture.GetTemporary(src.width, src.height, 0, src.format);
        RenderTexture currentDst = rtA;
        RenderTexture currentSrc = src;
        if (activePasses.ContainsKey(Pass.AO_DOF) && !TouchControls.Available)
        {
            RunPassThenSwitchTextures(Pass.AO_DOF);
        }
        if (activePasses.ContainsKey(Pass.BLOOM))
        {
            RenderTexture reSampledTexture = GetReSampledTexture(src);
            postProcessMaterial.SetTexture("_ResampledTex", reSampledTexture);
            RunPassThenSwitchTextures(Pass.BLOOM);
            RenderTexture.ReleaseTemporary(reSampledTexture);
        }
        if (activePasses.ContainsKey(Pass.COLOR_VIGNETTE_GRAIN))
        {
            RunPassThenSwitchTextures(Pass.COLOR_VIGNETTE_GRAIN);
        }
        if (activePasses.ContainsKey(Pass.LENS_DISTORTION))
        {
            RunPassThenSwitchTextures(Pass.LENS_DISTORTION);
        }
        Graphics.Blit(currentSrc, dst);
        RenderTexture.ReleaseTemporary(rtA);
        RenderTexture.ReleaseTemporary(rtB);

        void RunPassThenSwitchTextures(Pass pass)
        {
            Graphics.Blit(currentSrc, currentDst, postProcessMaterial, (int)pass);
            currentSrc = currentDst;
            currentDst = ((currentDst == rtA) ? rtB : rtA);
        }
    }

    private RenderTexture GetReSampledTexture(RenderTexture src)
    {
        int num = src.width;
        int num2 = src.height;
        RenderTextureFormat format = src.format;
        RenderTexture[] array = new RenderTexture[resampleIterations];
        RenderTexture renderTexture = (array[0] = RenderTexture.GetTemporary(num, num2, 0, format));
        Graphics.Blit(src, renderTexture, resampleMaterial, 0);
        int i;
        for (i = 1; i < resampleIterations; i++)
        {
            num /= 2;
            num2 /= 2;
            if (num < 2 || num2 < 2)
            {
                break;
            }
            RenderTexture renderTexture2 = (array[i] = RenderTexture.GetTemporary(num, num2, 0, format));
            Graphics.Blit(renderTexture, renderTexture2, resampleMaterial, 0);
            renderTexture = renderTexture2;
        }
        for (i -= 2; i >= 0; i--)
        {
            RenderTexture renderTexture3 = array[i];
            Graphics.Blit(renderTexture, renderTexture3, resampleMaterial, 1);
            RenderTexture.ReleaseTemporary(renderTexture);
            renderTexture = renderTexture3;
        }
        return renderTexture;
    }

    private void SetEffectActiveState(PostProcessKey key, bool isActive)
    {
        activeEffectsStrings[key] = Enum.GetName(typeof(PostProcessKey), key) + (isActive ? "_ON" : "_OFF");
        if (!activeEffects.Contains(key) && isActive)
        {
            activeEffects.Add(key);
        }
        else
        {
            if (!activeEffects.Contains(key) || isActive)
            {
                return;
            }
            activeEffects.Remove(key);
        }
        Pass key2 = PostProcessKeyToPassMap[key];
        if (activePasses.ContainsKey(key2))
        {
            activePasses[key2] += (isActive ? 1 : (-1));
            if (activePasses[key2] < 1)
            {
                activePasses.Remove(key2);
            }
        }
        else if (isActive)
        {
            activePasses.Add(key2, 1);
        }
    }

    private bool SetPostProcessingColorValues(PostProcessingColorSettings colorSettings)
    {
        SetEffectActiveState(PostProcessKey.COLORS, colorSettings.colors);
        if (!colorSettings.colors)
        {
            return false;
        }
        postProcessMaterial.SetFloat("_PostExposure", (float)colorSettings.postExposure / 10f);
        postProcessMaterial.SetFloat("_Temperature", (float)colorSettings.temperature / 200f + 0.5f);
        postProcessMaterial.SetFloat("_Saturation", (float)colorSettings.saturation / 100f + 1f);
        postProcessMaterial.SetFloat("_Contrast", (float)colorSettings.contrast / 100f + 0.5f);
        return true;
    }

    private bool SetPostProcessingBloomValues(PostProcessingBloomSettings bloomSettings)
    {
        SetEffectActiveState(PostProcessKey.BLOOM, bloomSettings.bloom);
        if (!bloomSettings.bloom)
        {
            return false;
        }
        postProcessMaterial.SetFloat("_BloomIntensity", bloomSettings.intensity);
        postProcessMaterial.SetFloat("_BloomSoftKnee", (float)bloomSettings.softKnee / 10f);
        postProcessMaterial.SetColor("_BloomColor", bloomSettings.color);
        resampleIterations = bloomSettings.diffusion;
        return true;
    }

    private bool SetPostProcessingAmbientOcclusionValues(PostProcessingAmbientOcclusionSettings aoSettings)
    {
        SetEffectActiveState(PostProcessKey.AMBIENT_OCCLUSION, aoSettings.ambientOcclusion);
        if (!aoSettings.ambientOcclusion)
        {
            return false;
        }
        postProcessMaterial.SetFloat("_AmbientOcclusionIntensity", (float)aoSettings.intensity / 500f);
        postProcessMaterial.SetFloat("_AmbientOcclusionThickness", aoSettings.thickness);
        postProcessMaterial.SetColor("_AmbientOcclusionColor", aoSettings.color);
        return true;
    }

    private bool SetPostProcessingDepthOfFieldValues(PostProcessingDepthOfFieldSettings dofSettings)
    {
        SetEffectActiveState(PostProcessKey.DOF, dofSettings.depthOfField);
        if (!dofSettings.depthOfField)
        {
            return false;
        }
        postProcessMaterial.SetFloat("_FocusDistance", (float)dofSettings.focusDistance / 10f);
        postProcessMaterial.SetFloat("_Aperature", (float)dofSettings.aperture * 10f + 100f);
        postProcessMaterial.SetFloat("_FocalLength", dofSettings.focalLength);
        postProcessMaterial.SetFloat("_MaxBlurSize", dofSettings.maxBlurSize);
        return true;
    }

    private bool SetPostProcessingVignetteValues(PostProcessingVignetteSettings vignetteSettings)
    {
        SetEffectActiveState(PostProcessKey.VINGETTE, vignetteSettings.vignette);
        if (!vignetteSettings.vignette)
        {
            return false;
        }
        float num = (vignetteSettings.rounded ? ((float)storedTextureResolution.x / (float)storedTextureResolution.y) : 1f);
        float num2 = Mathf.Lerp(16f, 2f, Mathf.Sqrt(Mathf.Clamp01((float)vignetteSettings.roundness / 100f)));
        float num3 = 1f / num2;
        postProcessMaterial.SetFloat("_VingetteIntensity", (float)vignetteSettings.intensity / 100f);
        postProcessMaterial.SetFloat("_VingetteSmoothness", (float)vignetteSettings.smoothness / 100f);
        postProcessMaterial.SetColor("_VingetteColor", vignetteSettings.color);
        postProcessMaterial.SetFloat("_VingetteAspectRatio", num);
        postProcessMaterial.SetFloat("_VingetteExp", num2);
        postProcessMaterial.SetFloat("_VingetteInverseExp", num3);
        postProcessMaterial.SetFloat("_VingetteInverseCornerNorm", 1f / Mathf.Max(Mathf.Pow(Mathf.Pow(Mathf.Abs(num), num2) + 1f, num3), 1E-06f));
        return true;
    }

    private bool SetPostProcessingGrainValues(PostProcessingGrainSettings grainSettings)
    {
        SetEffectActiveState(PostProcessKey.GRAIN, grainSettings.grain);
        if (!grainSettings.grain)
        {
            return false;
        }
        postProcessMaterial.SetFloat("_GrainIntensity", (float)grainSettings.intensity / 100f);
        postProcessMaterial.SetFloat("_GrainSize", Mathf.Sqrt((float)grainSettings.size / 30f));
        postProcessMaterial.SetFloat("_GrainLuminance", (float)grainSettings.luminanceContribution / 10f);
        return true;
    }

    private bool SetPostProcessingLensDistortionValues(PostProcessingLensDistortionSettings lensDistortionSettings)
    {
        SetEffectActiveState(PostProcessKey.LENS_DISTORTION, lensDistortionSettings.lensDistortion);
        if (!lensDistortionSettings.lensDistortion)
        {
            return false;
        }
        float num = (float)lensDistortionSettings.intensity / 75f;
        if (num < 0f)
        {
            num *= 0.33f;
        }
        postProcessMaterial.SetFloat("_LensIntensity", num);
        postProcessMaterial.SetFloat("_LensAdjustment", 0.5f / (num + 1f));
        postProcessMaterial.SetFloat("_XMultiplier", (float)lensDistortionSettings.xMultiplier / 100f);
        postProcessMaterial.SetFloat("_YMultiplier", (float)lensDistortionSettings.yMultiplier / 100f);
        return true;
    }

    private void HandlePostProcessCubeAddedRemoved(bool cubeAddedRemoved)
    {
        ShortcutHandler shortcutHandler = null;
        ShortcutHandler[] array = UnityEngine.Object.FindObjectsByType<ShortcutHandler>(FindObjectsSortMode.None);
        foreach (ShortcutHandler shortcutHandler2 in array)
        {
            if (shortcutHandler2.KogamaControl == KogamaControls.ToggleCameraEffects)
            {
                shortcutHandler = shortcutHandler2;
                break;
            }
        }
        if (shortcutHandler != null && !cubeAddedRemoved)
        {
            shortcutHandler.UnRegisterShortcutKey();
        }
        else if (shortcutHandler != null)
        {
            shortcutHandler.RegisterShortcutKey();
        }
    }

    private void OnDestroy()
    {
        OnIsPostProcessEffectsEnabledChanged -= Toggle;
        OnPostProcessCameraCubeAddedRemoved = (Action<bool>)Delegate.Remove(OnPostProcessCameraCubeAddedRemoved, new Action<bool>(HandlePostProcessCubeAddedRemoved));
    }
}
