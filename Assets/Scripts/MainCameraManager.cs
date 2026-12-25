using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;

public class MainCameraManager : MonoBehaviour
{
    public static Action<bool> OnMuteChange;
    public static Action<bool> OnCameraEffectsChange;
    public static Action OnCameraSettingAdded;
    public static Action<bool> OnCameraCubeAddedRemoved;
    public static Action<bool> OnGameCameraEffectsChange;
    public static float DistanceToAvatarBase = 5f;
    public static CameraType DefaultCameraType;
    public static bool IsCameraForcedFirstPerson;
    private static ICameraSettings cameraSettings;
    private static float baseVolume = 0f;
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

    public Skybox Skybox => skybox;
    public LineDrawManager LineDrawManager => lineDrawManager;

    public float FieldOfView
    {
        get
        {
            return mainCamera.fieldOfView;
        }
        set
        {
            mainCamera.fieldOfView = value;
        }
    }

    public Camera MainCamera => mainCamera;
    public Camera TertiaryCamera => tertiaryCamera.GetComponent<Camera>();
    public Camera SecondaryCamera => secondaryCamera.GetComponent<Camera>();
    public MVCameraBase CurrentCamera => cameraController.CurCamera;
    public ProtectedTransform ProtectedTransform => protectedTransform;
    public Vector3 FireDirection => transform.forward;
    public Vector3 FireOrigin => transform.position + transform.forward * CurrentCamera.cameraRadius;
    public PostProcessingManager PostProcessingManager => postProcessingManager;

    public bool BlueModeEnabled
    {
        get
        {
            return blueModeEnabled;
        }
        set
        {
            ScriptHooks.Blue(this, ref value);
            blueModeEnabled = value;
            secondaryCamera.gameObject.SetActive(value);
            greyScaleEffect.enabled = value;
        }
    }

    public static bool Mute
    {
        get
        {
            return isMuted;
        }
        set
        {
            isMuted = value;
            AudioListener.volume = (isMuted ? 0f : baseVolume);
            if (OnMuteChange != null)
            {
                OnMuteChange(isMuted);
            }
        }
    }

    public MaskMode CamMaskMode
    {
        get
        {
            return maskMode;
        }
        set
        {
            maskMode = value;
            switch (maskMode)
            {
            case MaskMode.Default:
                mainCamera.cullingMask = cullingMask;
                blueModeEnabled = false;
                RenderLogic(isLogicRendered);
                break;
            case MaskMode.AvatarLobbyFocus:
                mainCamera.cullingMask = 1 << LayerMask.NameToLayer("CamRotateTarget");
                blueModeEnabled = true;
                break;
            case MaskMode.SkyBoxOnly:
                mainCamera.cullingMask = 0;
                break;
            }
        }
    }

    public bool TertiaryCameraActive
    {
        get
        {
            return tertiaryCamera.gameObject.activeInHierarchy;
        }
        set
        {
            tertiaryCamera.gameObject.SetActive(value);
        }
    }

    public bool IsLogicRendered
    {
        get
        {
            return isLogicRendered;
        }
        set
        {
            RenderLogic(value);
        }
    }

    public event EventHandler<OnIgnoreInputTypesArgs> OnIgnoreInputTypes;

    public MainCameraManager() { }

    protected void Awake()
    {
        baseVolume = AudioListener.volume;
        Mute = false;
        protectedTransform = new ProtectedTransform(transform);
        postProcessingManager = GetComponent<PostProcessingManager>();
    }

    public void Init()
    {
        MainCamera.cullingMask = ~((1 << LayerMask.NameToLayer("UXElement")) | (1 << LayerMask.NameToLayer("Preview")) | (1 << LayerMask.NameToLayer("Hidden")) | (1 << LayerMask.NameToLayer("UXElementSecondary")));
        if (MVGameControllerBase.GameMode == MVGameMode.Play && (MainCamera.cullingMask & LayerMask.NameToLayer("Logic")) == LayerMask.NameToLayer("Logic"))
        {
            MainCamera.cullingMask -= 1 << LayerMask.NameToLayer("Logic");
        }
        cullingMask = MainCamera.cullingMask;
    }

    public void EnableScreenOptimizer()
    {
        screenSizeOptimizer.enabled = true;
    }

    public void PlayPlingSound()
    {
        plingSound.Play();
    }

    public void SetCameraController(MVCameraController cameraController)
    {
        if (this.cameraController != null)
        {
            this.cameraController.Deactivate();
        }
        this.cameraController = cameraController;
        cameraController.Activate();
    }

    public void UpdateAudioListener()
    {
        bool hasEars = cameraController.HasEars;
        audioListener.enabled = !hasEars;
        MVGameControllerBase.LocalPlayer.SetLocalAvatarEarsState(hasEars);
    }

    public bool IsCameraControllerSet()
    {
        return cameraController != null;
    }

    public void IgnoreInputTypes(IgnoreInputTypes inputTypes)
    {
        if (this.OnIgnoreInputTypes != null)
        {
            this.OnIgnoreInputTypes(this, new OnIgnoreInputTypesArgs(inputTypes));
        }
    }

    public void UpdateCamera()
    {
        cameraController.UpdateCamera(protectedTransform);
        transitionCamera.UpdateCamera(cameraController, protectedTransform);
    }

    public void StartTransitionCam(float transitionTime = 2f, bool soft = false)
    {
        transitionCamera.InitTransition(CurrentCamera.transform, transitionTime, soft);
    }

    public void CancelTransitionCam()
    {
        transitionCamera.AbortTransition();
    }

    private void RenderLogic(bool renderLogic)
    {
        if (renderLogic)
        {
            MainCamera.cullingMask |= 1 << LayerMask.NameToLayer("Logic");
        }
        else
        {
            MainCamera.cullingMask &= ~(1 << LayerMask.NameToLayer("Logic"));
        }
        isLogicRendered = renderLogic;
    }

    protected void OnDestroy()
    {
        cameraSettings = null;
    }

    public static void TemporaryMute(bool muteTemporarily)
    {
        if (!isTemporarilyMuted && muteTemporarily)
        {
            isTemporarilyMuted = true;
            storedMuteValue = isMuted;
            Mute = true;
        }
        else if (isTemporarilyMuted && !muteTemporarily)
        {
            isTemporarilyMuted = false;
            Mute = storedMuteValue;
        }
    }

    public static void RegisterCameraWithSettings(ICameraSettings camSettings)
    {
        cameraSettings = camSettings;
        OnCameraSettingAdded?.Invoke();
    }

    public static void UnRegisterCameraWithSettings()
    {
        cameraSettings = null;
    }

    public static ICameraSettings GetSettings()
    {
        return cameraSettings;
    }

    public static bool HasSetting()
    {
        return cameraSettings != null;
    }
}
