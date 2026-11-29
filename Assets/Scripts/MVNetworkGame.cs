using System;
using System.Collections.Generic;
using Assets.Scripts.AdIntegration;
using CodeStage.AntiCheat.ObscuredTypes;
using ExitGames.Client.Photon;
using MV.Common;
using MV.WorldObject;
using MV.WorldObject.MetaData;
using MV.WorldObject.OwnershipData;
using MV.WorldObject.RuntimeEvents;
using UnityEngine;
using UnityEngine.Events;

public class MVNetworkGame : IPhotonPeerListener
{
    private const string appName = "MVGameServer";
    private const float serviceCallInterval = 0.07f;
    public readonly GameEventManager GameEventManager;
    private readonly Dictionary<Region, float> timeZoneMap;
    private bool isPublished;
    private MVConnState connState;
    private MVItemBusinessLogic itemBusinessLogic;
    private GameDataQueryManager gameDataQueryManager;
    private TransformNetworkManager transformNetworkManager;
    private MVTeamManager teamManager;
    private GameStatCounterManager gameStatCounterManager;
    private LevelRewardsManager levelRewardsManager;
    private float prevServiceCallTime;
    private int serverTimeInMilliseconds;
    private int lastFrameServerTimeUpdate;
    private int localTimeInMilliseconds;
    private int lastFrameLocalTimeUpdate;
    private WorldNetwork worldNetwork;
    public Action<int, Dictionary<object, object>> PurchaseProductResponseHandler;
    public Action<IWinningCondition> OnWinningConditionFulfilled;
    public Action<int> OnActiveAvatar;
    public Action<bool> OnItemAddedToWorld;
    public UnityAction<string> OnPublishedPlanet;
    public UnityAction<string> OnAddWorldObjectToInventoryCallbackDev;
    public Action<bool> OnSetAvatarAccessoryResponse;
    public OnReceivedChatMessageDelegate OnReceivedChatMessage;
    public OnMarketPlaceActionCompleteDelegate OnMarketPlaceActionComplete;
    public Action OnActiveAvatarSet;
    public Action OnAccessoryUnequipped;
    private readonly MVPlayerContainer playerContainer;
    private PhotonLoggingConfig photonLoggingConfig;
    private EmbeddedSiteConfigData embeddedSiteConfigData;
    private LogicObjectManagerClientWrapper logicObjectManagerClientWrapper;
    private RuntimeVariableNetworkManager runtimeVariableNetworkManager;
    private GameDataQueryManager.GameDataQuery gameDataQuery;
    private EventHandling eventHandling;
    private OperationRequests operationRequests;
    private OperationResponseHandling operationResponseHandling;
    private StatusChangedHandling statusChangedHandling;

    public LogicObjectManagerClient LogicObjectManager { get; private set; }
    public Region Region { get; private set; }
    public float TimeZone { get => default; }
    public MVItemBusinessLogic ItemBusinessLogic { get => default; }
    public MVGameCoinManager GameCoinManager { get; private set; }
    public ItemCategories ItemCategories { get; private set; }
    public MVConnState ConnState { get => default; set { } }
    public bool IsPlaying { get => default; }
    public MVNetworkGameStateListener NetworkGameStateListener { get; private set; }
    public PhotonPeer Peer { get; private set; }
    public ObscuredString XpKey { get; private set; }
    public int MarketPlaceLevel { get; private set; }
    public int PublishLevel { get; private set; }
    public string AdConsentEndpointURL { get; private set; }
    public string KogamaMainpageURL { get; private set; }
    public CreySettings CreySettings { get; private set; }
    public CustomTouristPromotionSettings CustomTouristPromotionSettings { get; private set; }
    public ElitePromotionSettings EliteSettings { get; private set; }
    public int ServerTimeInMilliSeconds { get => default; }
    public int LocalTimeInMilliSeconds { get => default; }
    public int StepTimeStamp { get => default; }
    public MVMaterialRepository MaterialRepository { get; private set; }
    public PlayerRepository PlayerRepository { get; private set; }
    public ShopRepository ShopRepository { get; private set; }
    public GameTierShopRepository GameTierShopRepository { get; private set; }
    public AvatarRepository AvatarShopRepository { get; private set; }
    public MvAvatarMetaDataWoMap AvatarMetaDataWoMap { get; private set; }
    public LevelRewardsManager LevelRewardsManager { get => default; }
    public MVTeamManager TeamManager { get => default; }
    public MVGameModeChangeNotifier GameStateController { get; private set; }
    public FriendList Friends { get; private set; }
    public MVLocalObjectController PlayerController { get; private set; }
    public GameStatCounterManager GameStatCounterManager { get => default; }
    public WinningConditionManager WinningConditionManager { get; private set; }
    public World World { get => default; }
    public MVWorldObjectClientManager WorldObjectClientManager { get => default; }
    public OperationRequests OperationRequestSender { get => default; }
    public TransformNetworkManager TransformNetworkManager { get => default; }
    public MVPlayerContainer MVPlayerContainer { get => default; }
    public MVLocalPlayer LocalPlayer { get => default; }
    public RuntimeVariableNetworkManager RuntimeVariableNetworkManager { get => default; }

    public event EventHandler<ReceivedItemFromQueryEventArgs> ReceivedItemFromQuery;
    public event EventHandler<ReceivedItemFromQueryEventArgs> ReceivedAvatarBodiesFromQuery;
    public event Action<string> ReceivedAccessoryData;
    public event Action<PlanetOwnershipsData> ReceivedPlanetOwnershipData;
    public event Action<Dictionary<int, List<int>>> ReceivedPlanetPermissionsData;
    public event EventHandler<ScreenshotUploadedEventArgs> ScreenshotUploaded;

    public delegate void OnReceivedChatMessageDelegate(MVPlayer sender, string message);

    public delegate void OnMarketPlaceActionCompleteDelegate(bool success);

    private class EventHandling
    {
        private DynamicEventCallbackManager dynamicEventCallbackManager;
        private bool cacheEvents;
        private Queue<ExitGames.Client.Photon.EventData> cachedEvents;
        private MVNetworkGame networkGame;
        private const float maxJoinTimeValue = 250000f;

        public bool CacheEvents { set { } }

        private class DynamicEventCallbackManager
        {
            private Dictionary<MVEventCodes, EventCallback> eventCallbacks;
            private readonly HashSet<MVEventCodes> eventsHandledByDynamicEventCallbackManager;

            private class EventCallback
            {
                public event Action<ExitGames.Client.Photon.EventData> OnEventData;

                public EventCallback() { }

                public void Notify(ExitGames.Client.Photon.EventData eventData) { }
                public void Subscribe(Action<ExitGames.Client.Photon.EventData> callback) { }
                public bool UnSubscribe(Action<ExitGames.Client.Photon.EventData> callback) { return default; }
            }

            public DynamicEventCallbackManager() { }

            public bool IsDynamicEvent(MVEventCodes eventCode) { return default; }
            public void Notify(MVEventCodes eventCode, ExitGames.Client.Photon.EventData eventData) { }
            public void SubscribeToEvent(MVEventCodes eventCode, Action<ExitGames.Client.Photon.EventData> callback) { }
            public void UnSubscribeToEvent(MVEventCodes eventCode, Action<ExitGames.Client.Photon.EventData> callback) { }
        }

        public EventHandling(MVNetworkGame networkGame) { }

        public void UncacheEventsFromJoin() { }
        public void OnEvent(ExitGames.Client.Photon.EventData photonEvent) { }
        private void HandleEvent(MVEventCodes eventCode, ExitGames.Client.Photon.EventData photonEvent) { }
        public void SubscribeToEvent(MVEventCodes eventCode, Action<ExitGames.Client.Photon.EventData> callback) { }
        public void UnSubscribeToEvent(MVEventCodes eventCode, Action<ExitGames.Client.Photon.EventData> callback) { }
        private void HandleActorReadyMetric() { }
    }

    private class GameDataQueryManager
    {
        private readonly Dictionary<int, GameDataQuery> gameDataQueries;

        public class GameDataQuery
        {
            private BytePacker bp;
            private int instigatorActorNumber;

            public QueryType QueryType { get; private set; }
            public int InstigatorActorNumber { get => default; }

            public GameDataQuery(BytePacker bp, int instigatorActorNumber, QueryType queryType) { }

            public override string ToString() { return default; }
            public void AddGameDataQuery(GameDataQuery gameDataQuery) { }
            public BytePacker GetBytePacker() { return default; }
        }

        public GameDataQueryManager() { }

        public void HandleDataBatch(int instigator, int queryId, QueryType queryType, bool queryDataLeft, BytePacker bp) { }
        public void OnGameQueryReady(int queryId) { }
        private void OnGetGameBatch(int queryId, GameDataQuery gameDataQuery) { }
        private void InitializeGameQueryData(GameDataQuery gameDataQuery) { }
    }

    private class LogicEventQueue
    {
        private readonly Dictionary<int, Queue<ExitGames.Client.Photon.EventData>> logicEvents;

        public int Count { get => default; }

        public LogicEventQueue() { }

        public void Enqueue(ExitGames.Client.Photon.EventData eventData) { }
        public void Dequeue(int timestamp) { }
        private void HandleEvent(ExitGames.Client.Photon.EventData photonEvent) { }
    }

    private class LogicObjectManagerClientWrapper
    {
        private LogicEventQueue logicEventQueue;
        private readonly MVNetworkGame networkGame;
        private UpdateEvaluator updateEvaluatorStep;
        private UpdateEvaluator fastFordwardUpdateEvaluator;

        public int StepTimeStamp { get => default; }

        public LogicObjectManagerClientWrapper(MVNetworkGame networkGame, int stepTimestamp) { }

        public void EnqueueLogicEvent(ExitGames.Client.Photon.EventData eventData) { }
        public void Step() { }
        public void FastForward(int timestamp) { }
        public void FastForwardImmediately(int timestamp) { }
        public void Reset() { }
        public void Update() { }
        private void ExecuteRemainingFrames() { }
        private void UpdateLogicObjectManager() { }
    }

    private class UpdateEvaluator
    {
        private int lastUpdateTick;
        private int accumulatedTime;
        private int stepTimestamp;
        private readonly int updateInterval;

        public int StepTimestamp { get => default; set { } }
        public int UpdateInterval { get => default; }

        public UpdateEvaluator(int updateInterval) { }

        public bool DoUpdate(LogicObjectManager logicObjectManager) { return default; }
    }

    public class OperationRequests
    {
        private OperationResponsePendingManager operationResponsePendingManager;
        private MVNetworkGame networkGame;
        private PhotonPeer peer;
        public string dummyData;
        private bool gamepointWelcomeClaimed;

        public OperationRequests(MVNetworkGame networkGame) { }

        public void UploadData(int id, byte[] uploadData) { }
        public void TryRemovePendingOperation(MVOperationCodes operationCode) { }
        public void Syncronize() { }
        public void ClaimRewardedAdXP(bool success) { }
        public void SyncronizePing() { }
        public void SetSpawnRoleBody(int avatarCreatorWoId, int avatarBodyDbId) { }
        public void TogglePreviewTier() { }
        public void IncrementStatRequest(IncrementStatRequestType statRequestType, int value = 0) { }
        public void ClaimPlayingNewGameRewardedGold() { }
        public void GetHighScoreList() { }
        public void GetTopHighScoreList() { }
        public void CustomDevCommands() { }
        public void GetAvatarBodies() { }
        public void GetActorsPlanetOwnerships(int profileId) { }
        public void GetAllPlanetPermissions(int profileID) { }
        public void CreateSpawnRole(int avatarSpawnerWoId) { }
        public void ClaimGamePointWelcomeReward() { }
        public void AddObjectLink(ObjectLink link) { }
        public void PublishPlanet(Action<string> errorHandler) { }
        private bool PublishPlanet(bool newImagePending, Action<string> errorHandler) { return default; }
        public void UploadGameScreenShot() { }
        private void HandleUploadScreenShotData(byte[] screenshot) { }
        public bool IsOperationPending(MVOperationCodes operationCode) { return default; }
        public void RequestAcceptFriendShip(int friendID) { }
        public void ResetPlayerPlanetData() { }
        public void RequestRejectFriendShip(int friendID) { }
        public void StartSessionTime() { }
        public void RequestWoUniquePrototype(int woId) { }
        public void Handshake() { }
        public void JoinGame(string encrypt) { }
        public bool AddLink(Link link) { return default; }
        public void UpdateWorldObject(int id, Vector3 position, byte[] rotation, TransformPackageType packageType) { }
        public void UpdateLineOfFire(int worldObjectIDPickupOwner, Vector3 camDir, Vector3 camOrigin) { }
        public void TransferWorldObjectsToGroup(int groupId, int[] worldObjects) { }
        public void TransferOwnership(int worldObjectID, int ownerActorNr, Transform t) { }
        public void PostGameMsg(MVGameMsgType gameMsgType, Dictionary<object, object> gameMsgData) { }
        public void PostChatMsg(Dictionary<object, object> gameMsgData, MVGameMsgType chatMsgType) { }
        public void PostNotificationOperation(NotificationType type, Dictionary<object, object> notificationData) { }
        public void LockHierarchy(int worldObjectID, bool lockHierarchy) { }
        public void UpdateWorldObjectDataPartial(int worldObjectID, string keyPath, object value) { }
        public void UpdateWorldObjectDataPartial(int worldObjectID, Dictionary<object, object> woData) { }
        public void RemoveWorldObjectDataPartial(int worldObjectID, string keyPath) { }
        public void RemoveWorldObjectDataPartial(int worldObjectID, Dictionary<object, object> woDataToRemove) { }
        public void WorldObjectRPC(int worldObjectID, Dictionary<object, object> dataPackage) { }
        public void UpdateWorldObjectRunTimeData(int worldObjectID, Dictionary<object, object> worldObjectRunTimeData) { }
        public void RegisterWorldObject(WorldObjectType type, int groupId, Dictionary<object, object> woData, Vector3 position, Quaternion rotation, Vector3 scale, bool localOwner, bool transferOwnershipToServerOnLeave) { }
        public void RequestBuiltInItem(BuiltInItem builtInItem, int groupId, Dictionary<object, object> customData, Vector3 position, Quaternion rotation, Vector3 scale, bool localOwner, bool transferOwnershipToServerOnLeave) { }
        public void AddItemToWorld(int itemId, int groupId, Vector3 position, Quaternion rotation, bool localOwner, bool transferOwnershipToServerOnLeave, bool isPreviewItem) { }
        public void CloneWorldObjectTree(MVWorldObjectClient root, bool localOwner, bool setAsPreviewItem, bool cloneToRootGroup) { }
        public void CloneWorldObjectTreeWithPosition(MVWorldObjectClient root, Vector3 position, Quaternion rotation, bool localOwner, bool setAsPreviewItem, bool cloneToRootGroup, bool isTempObject) { }
        public void CloneTempWorldObjectWithOriginalReference(MVWorldObjectClient root, Vector3 position, Quaternion rotation) { }
        private Dictionary<byte, object> CreateBasicCloneData(MVWorldObjectClient root, bool localOwner, bool setAsPreviewItem, bool cloneToRootGroup) { return default; }
        private Dictionary<byte, object> CreateWithPositionCloneData(MVWorldObjectClient root, Vector3 position, Quaternion rotation, bool localOwner, bool setAsPreviewItem, bool cloneToRootGroup, bool isTempObject) { return default; }
        public void AddPlanetToPlanet(int planetId, int subtreeId) { }
        public void UnregisterWorldObject(int worldObjectID) { }
        public void LocalPlayerLevelChanged(int level) { }
        public void JoinNotification() { }
        public void Ban(CheatType cheatType) { }
        public void AutoRegisterLocalPrototype(int woId, int worldInventoryID) { }
        public void UpdatePrototype(int worldInventoryID, byte[] prototypeData) { }
        public void UpdatePrototypeScale(int worldInventoryID, float scale) { }
        public void AddWorldObjectToInventory(int worldObjectID) { }
        public void RemoveItemFromInventory(int itemID) { }
        public void UpdateInventorySlots(Dictionary<object, object> itemIdToSlotIndexTable) { }
        public void SendClientLog(string logString, string stackTrace, LogType type, Dictionary<string, object> extraSentryData, Dictionary<string, string> tags) { }
        public void ReportCaptureFlag(int woid) { }
        public void ReportReachedTimeAttackFlag(int captureTime, int woid) { }
        public void ResetLogicChunk(int worldObjectID) { }
        public bool RequestFriendShipByID(int id, ref string errorText) { return default; }
        public void RequestMarketPlaceItem(int itemID) { }
        public void RequestAddItemToMarketPlace(int itemID, string itemName, string itemDescription) { }
        public void RequestRemoveItemFromMarketPlace(int itemID) { }
        public void RequestLargeDBQuery(MVOperationCodes operationCode, DBQuery query, Dictionary<object, object> inData, int numRowsPerReturn) { }
        public void RequestResetTerrain() { }
        public void SendRuntimeEventOperation(RuntimeEvent runtimeEvent) { }
        public void SetTeam(MVTeam team) { }
        public void AttachWorldObjectToSeat(int seatOwnerWoID, int worldObjectID, VehicleSeatBase seatBase) { }
        public void AddAvatarToAvatarShopInventory(int worldObjectId, string name) { }
        public void DeleteAvatarFromShopInventory(int worldObjectId) { }
        public void SpawnVehicleWithDriver(int worldObjectSpawnerVehicleID, int worldObjectID, VehicleSeatBase seatBase) { }
        public void VehicleEnergyUse(int worldObjectSpawnerVehicleEnergyID, int worldObjectID) { }
        public void DetachWorldObjectFromVehicle(int worldObjectID) { }
        public void SetAvatarAccessorySlot(int avatarBodyWoID, int streamingAssetId, float offset, float scale) { }
        public void UnEquipAccessory(int avatarBodyWoID, AccessorySlotType accessorySlotType) { }
        public void ResetAvatar(int AvatarID) { }
        public void SetActiveAvatar(int AvatarID) { }
        public void UpdateAvatarAccessoryOffset(int bodyWoID, AccessorySlotType slot, float offset) { }
        public void UpdateAvatarAccessoryScale(int bodyWoID, AccessorySlotType slot, float scale) { }
        public void PurchaseSwitchTheme(int themeId, Dictionary<object, object> themeSettingsData) { }
        public void UnlockMaterial(int materialID) { }
        public void UnlockClientShopInventoryItem(int itemId) { }
        public void PurchaseAvatar(int avatarId) { }
        public void RemoveLink(int linkID) { }
        public void RemoveObjectLink(int objectLinkID) { }
        public void TriggerBoxEnter(int triggerBoxOwnerId, int triggerInstigatorId) { }
        public void TriggerBoxExit(int triggerBoxOwnerId, int triggerInstigatorId) { }
        public bool UploadScreenshot(ImageType imageType) { return default; }
        public void PurchaseAvatarAccessory(int streamingAssetID) { }
        public void PurchaseTier(GamePassTier gamePassTier) { }
        public void PurchaseGameBooster(string gameBooster) { }
        public void PurchaseAvatarAccessoryBundle(int bundleId) { }
        public void LogicActivateRequest(int woID, bool activate) { }
        public void SetFirstTimeEvent(FirstTimeEvent firstTimeEvent) { }
        public void SetTier(GamePassTier gamePassTier) { }
        public void SetGamePassTierToSeenOperation(GamePassTier gamePassTier) { }
        public void SetHighlightToSeen(int highlightId) { }
        public void OverrideFirstTimeEvent(FirstTimeEvent firstTimeEvent, bool overrideValue) { }
        public void ResetFirstTimeEvents(bool overrideValue) { }
        public void SetProfileSettings(ProfileSettingKey key, object value) { }
        public void GetResetAvatar(int avatarWoID) { }
        public void RevokeEditRights(MVPlayer target) { }
        public void Kick(MVPlayer target, string reason) { }
        public void Observe(bool observe = true) { }
        private void AdminOperation(byte adminOperationType, int amount, int profileId, string msg) { }
        public void ShutdownSession() { }
        public void Ban(int hours, MVPlayer target, string reason) { }
        public void Expel(MVPlayer target, string reason) { }
        public void SetSayChatBubbleVisible(bool shouldShow) { }
        public void GetThemesData() { }
        public void ResetHighlights() { }
        public void RequestAccessoryData() { }
        public void SetEarningsReportToSeenOperation() { }
        public void SetActiveSpawnRole(int woID) { }
        public void RequestUpdateGoldResponse() { }
        private void PurchaseProduct(MVProductType productTypeID, Dictionary<object, object> productData) { }
        public void ChangeMaterial(ObscuredByte currentMaterialId) { }
        public void GetInventoryItemData(int itemID) { }
        public void AdAction(AdType adType, AdActionType actionType, AdContext adContext = AdContext.None) { }
    }

    private class OperationResponseHandling
    {
        private MVNetworkGame networkGame;

        public OperationResponseHandling(MVNetworkGame networkGame) { }

        public void HandleOperationResponse(OperationResponse operationResponse) { }
        private void ExecuteOperationResponse(MVOperationCodes opCode, Dictionary<byte, object> returnValues, short returnCode) { }
    }

    private class ReconnectWithAlternatePortHandler
    {
        private const int alternateSecureWebSocketPort = 19091;
        private const int alternateWebSocketPort = 19090;
        private const int alternateUDPPort = 27000;
        private bool triedAlternatePort;
        private MVNetworkGame networkGame;

        public ReconnectWithAlternatePortHandler(MVNetworkGame networkGame) { }

        public bool IsHandling(StatusCode statusCode) { return default; }
        private static int GetAlternatePort(string serverIP) { return default; }
    }

    private class StatusChangedHandling
    {
        private ReconnectWithAlternatePortHandler reconnectWithAlternatePortHandler;
        private bool registeredFatalStatusCodeInStatHat;
        private MVNetworkGame networkGame;

        public StatusChangedHandling(MVNetworkGame networkGame) { }

        private void HandleDisconnectMetric(StatusCode returnCode) { }
        public void OnStatusChanged(StatusCode returnCode) { }
    }

    public MVNetworkGame(PhotonLoggingConfig photonLoggingConfig, EmbeddedSiteConfigData embeddedSiteConfigData) { }

    public void SubscribeToEvent(MVEventCodes eventCode, Action<ExitGames.Client.Photon.EventData> callback) { }
    public void UnSubscribeToEvent(MVEventCodes eventCode, Action<ExitGames.Client.Photon.EventData> callback) { }
    private void CreatePrivateClasses() { }
    private void networkGameStateListener_OnGameStateChanged(object sender, GameStateChangeEventArgs e) { }
    public void Update() { }
    public void Cleanup() { }
    private void UpdateGame() { }
    public void Service() { }
    public bool Join() { return default; }
    private static void GeneratePlanetScreenShot(Action<byte[]> callback) { }
    public void OnUnregisterWorldObjectResponse(int worldObjectID) { }
    public void OnResetLogicChunkEvent(int worldObjectID) { }
    public void OnPickupItemStateChangeEvent(PickupItemState state, int worldObjectID, int instigatorActorNr) { }
    public void OnUpdateLineOfFire(int worldObjectID, Vector3 camOrigin, Vector3 camDir) { }
    public void AllModesSetup(ExitGames.Client.Photon.EventData photonEvent) { }
    public void PlayModeSetup(ExitGames.Client.Photon.EventData photonEvent) { }
    public void BuildModeSetup(ExitGames.Client.Photon.EventData photonEvent) { }
    private void SetupLogicManager(int stepTimestamp) { }
    public void OnNotificationEventReceived(NotificationType type, Dictionary<object, object> data) { }
    private void OnRequestFriendshipResponse(int returnCode) { }
    public void OnPurchaseProductResponse(int returnCode, Dictionary<object, object> purchaseResponseData) { }
    public void AddCloneToWorldObjects(MVWorldObjectClient wo) { }
    private Dictionary<byte, object> GetAttachWorldObjectToSeatData(VehicleSeatBase seatBase) { return default; }
    private void OnJoinResponse(Dictionary<byte, object> returnValues) { }
    private MVLocalPlayer CreateLocalPlayer(int actorNr, int planetOwnershipTypeID, List<int> planetPermissionIDs, UserProfileData userProfileData) { return default; }
    private void InitializeManagers() { }
    private void OnRequestMaterialsResponse(Dictionary<object, object> materialList) { }
    private void CreatePlayersFromUserList(Dictionary<object, object> userList) { }
    private void OnGetBuiltInItemBusinessData(Dictionary<object, object> builtInItemBusinessData) { }
    private void OnRequestFriendsResponse(Dictionary<object, object> friendsList) { }
    private void WOCM_InitializedGameQueryDataHandler(object sender, InitializedGameQueryDataEventArgs e) { }
    private void TransferBodyResponseHandler(object sender, OnTransferWosResponseEventArgs e) { }
    private void OnTransferOwnershipResponse(Dictionary<byte, object> returnValues, int returnCode) { }
    private void OnLockHierarchyResponse(Dictionary<byte, object> returnValues, int returnCode) { }
    private void OnRequestWoUniquePrototypeFailed(Dictionary<byte, object> returnValues) { }
    private void OnInventoryChange(Dictionary<object, object> inventory, long inventoryVersion) { }
    private void OnLockHierarchyEvent(ExitGames.Client.Photon.EventData eventData) { }
    private void OnUnregisterWorldObjectEvent(int worldObjectID) { }
    private void OnUpdateWorldObjectEvent(ExitGames.Client.Photon.EventData photonEvent) { }
    private void OnWorldObjectRPCEvent(ExitGames.Client.Photon.EventData photonEvent) { }
    private void OnTransferOwnershipEvent(ExitGames.Client.Photon.EventData photonEvent) { }
    private void OnUnregisterPrototypeEvent(int worldInventoryID) { }
    private void OnFriendRequestEvent(int friendID, int profileID, int friendProfileID) { }
    private void OnFriendUpdateEvent(int friendID, int profileID, FriendStatus status) { }
    private void OnAddLinkEvent(int fromID, int toID, int linkID) { }
    private void OnRemoveLinkEvent(int linkID) { }
    private void OnAddObjectLinkEvent(int fromID, int toID, int linkID) { }
    private void OnRemoveObjectLinkEvent(int linkID) { }
    private void OnTriggerBoxEnterEvent(int actorNr, int worldObjectID) { }
    private void OnTriggerBoxExitEvent(int actorNr, int worldObjectID) { }
    private void OnTriggerBoxStayBegin(int worldObjectID, int instigatorId) { }
    private void OnTriggerBoxStayEnd(int worldObjectID) { }
    private void OnRemoveItemFromInventory(int itemID) { }
    private void OnWoUniquePrototypeEvent(int woId, int worldInventoryId) { }
    public void ResetPlayer() { }
    public void OnSetWorldObjectsToPurchasedEvent(int purchaseProfileId, int itemId) { }
    public void OnTransferWorldObjectsToGroup(ExitGames.Client.Photon.EventData eventData) { }
    public MVWorldObjectClient OnCloneWorldObjectTree(ExitGames.Client.Photon.EventData eventData) { return default; }
    public MVWorldObjectClient OnCloneWorldObjectTreePosition(ExitGames.Client.Photon.EventData eventData) { return default; }
    public void OnCloneTempWorldObjectWithOriginalReferenceEvent(ExitGames.Client.Photon.EventData eventData) { }
    public void OnGetGameBatch(ExitGames.Client.Photon.EventData eventData) { }
    private void OnGameQueryReady(ExitGames.Client.Photon.EventData eventData) { }
    private void OnPostWinnerReportEvent() { }
    private IWinningCondition GetWinningCondition() { return default; }
    private void OnCollectiblePickedUp(ExitGames.Client.Photon.EventData photonEvent) { }
    private void OnGetActiveAvatarResponse(int woid) { }
    public void OnSetTeamEvent(int actorNr, MVTeam team) { }
    public void OnGetItemCategories(Dictionary<object, object> outData) { }
    public void OnGetPlanetOwnershipTypes(Dictionary<object, object> outData) { }
    private void OnInventoryResultSetResponse(Dictionary<object, object> outData) { }
    private void OnShopInventoryResultSetResponse(Dictionary<object, object> outData, bool isDone) { }
    private void OnAvatarShopInventoryResultSetResponse(Dictionary<object, object> outData) { }
    public void OnAddItemToInventory(Dictionary<byte, object> returnValues, short returnCode) { }
    public void OnAddWorldObjectToInventoryResponseDev(int returnCode, int worldObjectID, int itemID) { }
    public void OnOperationResponse(OperationResponse operationResponse) { }
    public void OnStatusChanged(StatusCode statusCode) { }
    public void OnEvent(ExitGames.Client.Photon.EventData eventData) { }
    private void HandleGameSnapshotData(BytePacker bytePacker, QueryType queryType, bool dataLeft) { }
    private void CreateGame() { }
    private void OnGameCreated(object sender, InitializedGameQueryDataEventArgs initializedGameQueryDataEventArgs) { }
    private void OnLevelChanged(int actorNr, int level) { }
    private void OnSetSayChatBubbleVisible(int actorNr, bool visible) { }
    private void LoadModeGui() { }
    public void DebugReturn(DebugLevel level, string debug) { }
}
