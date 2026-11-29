using System;
using System.Collections;
using System.Collections.Generic;
using AntiHack;
using Assets.Scripts.AdIntegration;
using Assets.Scripts.Network.Player.SpawnRoles.SpawnRoleData.Mediator;
using Assets.Scripts.Subscription;
using MV.Common;
using UnityEngine;
using UnityEngine.Networking;

public abstract class MVGameControllerBase : MonoBehaviour, IUpdatecontrollerSubscriberUpdate
{
    public const bool LevelingTestMode = false;
    public const bool ClientShopInsideInventory = true;
    [SerializeField]
    protected RegionConfigManager regionConfigManager;
    [SerializeField]
    protected DebugLogHandler debugLogHandler;
    [SerializeField]
    private MainCameraManager mainCameraManager;
    [SerializeField]
    private Styles styles;
    [SerializeField]
    private MaterialLoader materialLoader;
    [SerializeField]
    protected PrefabPool prefabPool;
    [SerializeField]
    protected TextureIntegrityChecker textureIntegrityChecker;
    [SerializeField]
    private ThemeRepository themeRepository;
    [SerializeField]
    private StreamingAssetManager streamingAssetManager;
    [SerializeField]
    protected EmbeddedPlayerConfig embeddedPlayerConfig;
    public static OnReceivedGameMsgDelegate OnReceivedGameMsg;
    public static OnReceivedNotificationEventDelegate OnReceivedNotification;
    public static OnPostGameInitDelegate OnPostGameInit;
    protected static MVGameControllerBase instance;
    protected MVNetworkGame game;
    private AudioManager audioManager;
    private BrowserComm browserComm;
    private LevelLoader levelLoader;
    private SkinnedMeshOptimizeManager skinnedMeshOptimizeManager;
    private FlagDebriefingControl flagDebriefingControl;
    private GoldRewardManager goldRewardManager;
    protected JoystickControllerStack joystickControllerStack;
    private bool quitHasBeenCalled;
    private TimeReward timeReward;
    private OverrideMaterials overrideMaterials;
    private LoadStats loadStats;
    private MVJoinState _joinState;
    private FirstFrameUpdateActorReady firstFrameUpdateActorReady;
    private int reAuthTestTries;
    protected ModeControllerBase modeController;
    private Action<MVJoinState> onJoinStateChanged;
    [SerializeField]
    private AudioBuild audioBuild;
    [SerializeField]
    private WaterPlaneManager waterPlaneManagerPrefab;
    private WaterPlaneManager waterPlaneManager;
    [SerializeField]
    private SkyboxManager skyboxManager;
    [SerializeField]
    private SubscriberCooldownsManager subscriberCooldownsManager;

    public static SpawnRoleDataMediator SpawnRoleDataMediatorLocal { get => default; }
    public static MVLocalPlayer LocalPlayer { get => default; }
    public static GameEventManager GameEventManager { get => default; }
    public static bool IsInitialized { get; protected set; }
    public static bool DisconnectIsOk { get; private set; }
    public static IPlayModeUI PlayModeUI { get; protected set; }
    public static IEditModeUI EditModeUI { get; protected set; }
    public static bool IsAlive { get => default; }
    public static MVNetworkGame Game { get => default; }
    public static AudioManager AudioManager { get => default; }
    public static BrowserComm BrowserComm { get => default; }
    public static LevelLoader LevelLoader { get => default; }
    public static SkinnedMeshOptimizeManager SkinnedMeshOptimizeManager { get => default; }
    public static FlagDebriefingControl FlagDebriefingControl { get => default; }
    public static GoldRewardManager GoldRewardManager { get => default; }
    public static TextureIntegrityChecker TextureIntegrityChecker { get => default; }
    public static StreamingAssetManager StreamingAssetManager { get => default; }
    protected EmbeddedPlayerConfig EmbeddedPlayerConfig { get => default; }
    protected RegionConfig RegionConfig { get => default; }
    public static StaticAssetsConfig StaticAssetsConfig { get => default; }
    public static bool WebPlayAsTouch { get; set; }
    public static bool PortalUI { get; set; }
    public bool ShuttingDown { get; protected set; }
    public static bool WebPlayAsTouchInitialized { get; set; }
    public static GameSessionData GameSessionData { get; private set; }
    public static BuildTarget BuildTarget { get => default; }
    public static Action OnFirstFrameUpdateActorReady { get => default; set { } }
    private static bool OkToReAuth { get => default; }
    public static int ReAuthTries { get => default; }
    public static bool UsingDevSessionData { get => default; }
    public static MVNetworkGame.OperationRequests OperationRequests { get => default; }
    public static LoadStats LoadStats { get => default; }
    public static MVGameMode GameMode { get => default; }
    public static MVWorldObjectClientManager WOCM { get => default; }
    public static TimeReward TimeReward { get => default; }
    public static bool IsTouristSession { get => default; }
    public static IAdManager AdManager { get => default; }
    protected abstract IAdManager GetAdManager { get; }
    public static bool SeekAdConsent { get; set; }
    public static MVJoinState JoinState { get => default; set { } }
    public static Action<MVJoinState> OnJoinStateChanged { get => default; set { } }
    protected abstract bool IsPlayingInternal { get; }
    public static bool IsPlaying { get => default; }
    public static MaterialLoader MaterialLoader { get => default; }
    public static MainCameraManager MainCameraManager { get => default; }
    public static WaterPlaneManager WaterPlaneManager { get => default; }
    public static SkyboxManager SkyboxManager { get => default; }
    public static SubscriberCooldownsManager SubscriberCooldownsManager { get => default; }
    public static bool Quitting { get; private set; }
    public static bool LeavingEditPlayMode { get; set; }

    public delegate void OnReceivedGameMsgDelegate(MVGameMsgType type, Dictionary<object, object> gameMsgData);

    public delegate void OnReceivedNotificationEventDelegate(NotificationType type, Dictionary<object, object> data);

    public delegate void OnPostGameInitDelegate();

    protected class VersionData
    {
        public int minVersion { get; set; }
        public int version { get; set; }

        public VersionData() { }

        public bool ForceUpdate(int clientVersion) { return default; }
        public override string ToString() { return default; }
    }

    protected MVGameControllerBase() { }

    public static bool IsInCorrectInventory(bool insidePlayerInventory) { return default; }
    protected virtual void Awake() { }
    private IEnumerator InitRegionDependent() { return default; }
    protected virtual void Start() { }
    protected virtual void OnDestroy() { }
    public static void UnregisterPlayModeController() { }
    protected void Update() { }
    protected void FixedUpdate() { }
    protected virtual void LateUpdate() { }
    protected void OnDrawGizmos() { }
    private void OnRTGAppInitialize() { }
    public static void RegisterPlayModeController(ModeControllerBase playModeController) { }
    public static void PostGameMsg(MVGameMsgType gameMsgType, Dictionary<object, object> gameMsgData) { }
    public static void PostGameMsg(MVGameMsgType gameMsgType, string message) { }
    public static void PostDestroyCleanup() { }
    public void UpdateControllerUpdate() { }
    public static void RegisterJoystickControllerStack(JoystickControllerStack joystickControllerStack) { }
    public static void PushJoystick(ControlType joystickType) { }
    public static void PopJoystick() { }
    public static void SetGameSessionData(GameSessionData gameSessionData) { }
    public static bool TryReauth() { return default; }
    public static void ApplicationQuit(QuitBaseCallback applicationQuitObject) { }
    public static void RegisterOverrideMaterials() { }
    private static extern bool SetWindowPos(IntPtr hwnd, int hWndInsertAfter, int x, int Y, int cx, int cy, int wFlags);
    public static extern IntPtr FindWindow(string className, string windowName);
    public static void SetPosition(int x, int y, int resX = 0, int resY = 0) { }
    protected void OnApplicationQuit() { }
    protected void ShutDown() { }
    protected abstract void HandleApplicationQuit(QuitBaseCallback quitBaseCallback);
    protected virtual void CleanUp() { }
    protected void CleanUpPortal() { }
    protected void HandleQuitDisconnect() { }
    private void AlternatePortTest() { }
    protected virtual void StartGame() { }
    protected virtual void InitWebGL(bool developmentMode) { }
    protected virtual void InitStandAlone(bool developmentMode) { }
    protected void OnReceivedReAuthWebParametersFromHttpRequest(UnityWebRequest www) { }
    protected void OnReceivedSessionData(UnityWebRequest www) { }
    protected virtual void UpdateInternal() { }
    protected void Initialize() { }
    private void HandleDebugShortCuts() { }
    private void StartGameWithSessionData(bool ok, string sessionDataJson) { }
    private void ReceivedLoadStatsCallback(bool ok, string data) { }
    private void UpdateGame() { }
    protected static void DeleteScreenPlayerPrefs() { }
    public void UpdateControllerLateUpdate() { }
    public static void ForceEmbedSite(string url) { }
    public static void TogglePlayerIndicators() { }
}
