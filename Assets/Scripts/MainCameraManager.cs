using System;
using UnityEngine;

public class MainCameraManager : MonoBehaviour
{
    public static Action<bool> OnMuteChange;
    public static Action<bool> OnCameraEffectsChange;
    public static Action OnCameraSettingAdded;
    public static Action<bool> OnCameraCubeAddedRemoved;
    public static Action<bool> OnGameCameraEffectsChange;
    public static float DistanceToAvatarBase;
    public static CameraType DefaultCameraType;
    public static bool IsCameraForcedFirstPerson;
    private static ICameraSettings cameraSettings;
    private static float baseVolume;
    private static bool isMuted;
    private static bool isTemporarilyMuted;
    private static bool storedMuteValue;
    [SerializeField]
    private Camera mainCamera;
    [SerializeField]
    private Transform secondaryCamera;
    [SerializeField]
    private Transform tertiaryCamera;
    [SerializeField]
    private TransitionCamera transitionCamera;
    [SerializeField]
    private AudioSource plingSound;
    [SerializeField]
    private GrayscaleEffect greyScaleEffect;
    [SerializeField]
    private Skybox skybox;
    [SerializeField]
    private AudioListener audioListener;
    [SerializeField]
    private LineDrawManager lineDrawManager;
    [SerializeField]
    private ScreenSizeOptimizer screenSizeOptimizer;
    public Shader transparentMultiplyColor;
    private PostProcessingManager postProcessingManager;
    private MVCameraController cameraController;
    private ProtectedTransform protectedTransform;
    private bool isLogicRendered;
    private bool blueModeEnabled;
    private int cullingMask;
    private MaskMode maskMode;

    public Skybox Skybox { get => default; }
    public LineDrawManager LineDrawManager { get => default; }
    public float FieldOfView { get => default; set { } }
    public Camera MainCamera { get => default; }
    public Camera TertiaryCamera { get => default; }
    public Camera SecondaryCamera { get => default; }
    public MVCameraBase CurrentCamera { get => default; }
    public ProtectedTransform ProtectedTransform { get => default; }
    public Vector3 FireDirection { get => default; }
    public Vector3 FireOrigin { get => default; }
    public PostProcessingManager PostProcessingManager { get => default; }
    public bool BlueModeEnabled { get => default; set { } }
    public static bool Mute { get => default; set { } }
    public MaskMode CamMaskMode { get => default; set { } }
    public bool TertiaryCameraActive { get => default; set { } }
    public bool IsLogicRendered { get => default; set { } }

    public event EventHandler<OnIgnoreInputTypesArgs> OnIgnoreInputTypes;

    public MainCameraManager() { }
    static MainCameraManager() { }

    protected void Awake() { }
    public void Init() { }
    public void EnableScreenOptimizer() { }
    public void PlayPlingSound() { }
    public void SetCameraController(MVCameraController camController) { }
    public void UpdateAudioListener() { }
    public bool IsCameraControllerSet() { return default; }
    public void IgnoreInputTypes(IgnoreInputTypes inputTypes) { }
    public void UpdateCamera() { }
    public void StartTransitionCam(float transitionTime = 2f, bool soft = false) { }
    public void CancelTransitionCam() { }
    private void RenderLogic(bool renderLogic) { }
    protected void OnDestroy() { }
    public static void TemporaryMute(bool muteTemporarily) { }
    public static void RegisterCameraWithSettings(ICameraSettings camSettings) { }
    public static void UnRegisterCameraWithSettings() { }
    public static ICameraSettings GetSettings() { return default; }
    public static bool HasSetting() { return default; }
}
