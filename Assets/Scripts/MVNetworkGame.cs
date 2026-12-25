using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Assets.Scripts.AdIntegration;
using Assets.Scripts.ProfileSettings;
using BuildSystem;
using CodeStage.AntiCheat.ObscuredTypes;
using ExitGames.Client.Photon;
using MV.Common;
using MV.WorldObject;
using MV.WorldObject.AntiCheat;
using MV.WorldObject.GamePassSystem;
using MV.WorldObject.GamePassSystem.GamePassEarnings;
using MV.WorldObject.MetaData;
using MV.WorldObject.OwnershipData;
using MV.WorldObject.RuntimeEvents;
using MV.WorldObject.Security;
using MV.WorldObject.SpawnRoles;
using MV.WorldObject.Subscription;
using MV.WorldObject.ThemesData;
using Newtonsoft.Json;
using UGUI.Desktop.Scripts.EditMode.Inventories;
using UnityEngine;
using UnityEngine.Events;
using WorldObjectTypes.VehicleEnergy;

public class MVNetworkGame : IPhotonPeerListener
{
    private const string appName = "MVGameServer";
    private const float serviceCallInterval = 0.07f;
    public readonly GameEventManager GameEventManager = new GameEventManager();
    private readonly Dictionary<Region, float> timeZoneMap = new Dictionary<Region, float>
    {
        {
            Region.dev,
            2f
        },
        {
            Region.test,
            2f
        },
        {
            Region.friends,
            -5.5f
        },
        {
            Region.brazil,
            -3f
        },
        {
            Region.www,
            2.5f
        }
    };
    private bool isPublished;
    private MVConnState connState;
    private MVItemBusinessLogic itemBusinessLogic = new MVItemBusinessLogic();
    private GameDataQueryManager gameDataQueryManager = new GameDataQueryManager();
    private TransformNetworkManager transformNetworkManager = new TransformNetworkManager();
    private MVTeamManager teamManager = new MVTeamManager();
    private GameStatCounterManager gameStatCounterManager = new GameStatCounterManager();
    private LevelRewardsManager levelRewardsManager = new LevelRewardsManager();
    private float prevServiceCallTime;
    private int serverTimeInMilliseconds;
    private int lastFrameServerTimeUpdate = -1;
    private int localTimeInMilliseconds;
    private int lastFrameLocalTimeUpdate = -1;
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
    private readonly MVPlayerContainer playerContainer = new MVPlayerContainer();
    private PhotonLoggingConfig photonLoggingConfig;
    private EmbeddedSiteConfigData embeddedSiteConfigData;
    private LogicObjectManagerClientWrapper logicObjectManagerClientWrapper;
    private RuntimeVariableNetworkManager runtimeVariableNetworkManager = new RuntimeVariableNetworkManager();
    private GameDataQueryManager.GameDataQuery gameDataQuery;
    private EventHandling eventHandling;
    private OperationRequests operationRequests;
    private OperationResponseHandling operationResponseHandling;
    private StatusChangedHandling statusChangedHandling;

    public LogicObjectManagerClient LogicObjectManager { get; private set; }
    public Region Region { get; private set; }
    public float TimeZone => timeZoneMap[Region];
    public MVItemBusinessLogic ItemBusinessLogic => itemBusinessLogic;
    public MVGameCoinManager GameCoinManager { get; private set; }
    public ItemCategories ItemCategories { get; private set; }

    public MVConnState ConnState
    {
        get
        {
            return connState;
        }
        set
        {
            connState = value;
        }
    }

    public bool IsPlaying => MVGameControllerBase.IsPlaying;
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

    public int ServerTimeInMilliSeconds
    {
        get
        {
            if (lastFrameServerTimeUpdate != Time.frameCount)
            {
                serverTimeInMilliseconds = Peer.ServerTimeInMilliSeconds;
                lastFrameServerTimeUpdate = Time.frameCount;
            }
            return serverTimeInMilliseconds;
        }
    }

    public int LocalTimeInMilliSeconds
    {
        get
        {
            if (lastFrameLocalTimeUpdate != Time.frameCount)
            {
                localTimeInMilliseconds = SupportClass.GetTickCount();
                lastFrameLocalTimeUpdate = Time.frameCount;
            }
            return localTimeInMilliseconds;
        }
    }

    public int StepTimeStamp => logicObjectManagerClientWrapper.StepTimeStamp;
    public MVMaterialRepository MaterialRepository { get; private set; }
    public PlayerRepository PlayerRepository { get; private set; }
    public ShopRepository ShopRepository { get; private set; }
    public GameTierShopRepository GameTierShopRepository { get; private set; }
    public AvatarRepository AvatarShopRepository { get; private set; }
    public MvAvatarMetaDataWoMap AvatarMetaDataWoMap { get; private set; }
    public LevelRewardsManager LevelRewardsManager => levelRewardsManager;
    public MVTeamManager TeamManager => teamManager;
    public MVGameModeChangeNotifier GameStateController { get; private set; }
    public FriendList Friends { get; private set; }
    public MVLocalObjectController PlayerController { get; private set; }
    public GameStatCounterManager GameStatCounterManager => gameStatCounterManager;
    public WinningConditionManager WinningConditionManager { get; private set; }
    public World World => worldNetwork;

    public MVWorldObjectClientManager WorldObjectClientManager
    {
        get
        {
            if (worldNetwork == null)
            {
                return null;
            }
            return worldNetwork.WorldObjectClientManager;
        }
    }

    public OperationRequests OperationRequestSender => operationRequests;
    public TransformNetworkManager TransformNetworkManager => transformNetworkManager;
    public MVPlayerContainer MVPlayerContainer => playerContainer;
    public MVLocalPlayer LocalPlayer => playerContainer.LocalPlayer;
    public RuntimeVariableNetworkManager RuntimeVariableNetworkManager => runtimeVariableNetworkManager;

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
        private DynamicEventCallbackManager dynamicEventCallbackManager = new DynamicEventCallbackManager();
        private bool cacheEvents;
        private Queue<ExitGames.Client.Photon.EventData> cachedEvents = new Queue<ExitGames.Client.Photon.EventData>();
        private MVNetworkGame networkGame;
        private const float maxJoinTimeValue = 250000f;

        public bool CacheEvents
        {
            set
            {
                cacheEvents = value;
            }
        }

        private class DynamicEventCallbackManager
        {
            private Dictionary<MVEventCodes, EventCallback> eventCallbacks = new Dictionary<MVEventCodes, EventCallback>();
            private readonly HashSet<MVEventCodes> eventsHandledByDynamicEventCallbackManager = new HashSet<MVEventCodes> { MVEventCodes.XPRewardedAdReady };

            private class EventCallback
            {
                public event Action<ExitGames.Client.Photon.EventData> OnEventData;

                public EventCallback() { }

                public void Notify(ExitGames.Client.Photon.EventData eventData)
                {
                    if (OnEventData != null)
                    {
                        OnEventData(eventData);
                    }
                    else
                    {
                        Debug.LogError("No subscribers to event data");
                    }
                }

                public void Subscribe(Action<ExitGames.Client.Photon.EventData> callback)
                {
                    OnEventData += callback;
                }

                public bool UnSubscribe(Action<ExitGames.Client.Photon.EventData> callback)
                {
                    OnEventData -= callback;
                    if (OnEventData == null)
                    {
                        return false;
                    }
                    return true;
                }
            }

            public DynamicEventCallbackManager() { }

            public bool IsDynamicEvent(MVEventCodes eventCode)
            {
                return eventsHandledByDynamicEventCallbackManager.Contains(eventCode);
            }

            public void Notify(MVEventCodes eventCode, ExitGames.Client.Photon.EventData eventData)
            {
                eventCallbacks[eventCode].Notify(eventData);
            }

            public void SubscribeToEvent(MVEventCodes eventCode, Action<ExitGames.Client.Photon.EventData> callback)
            {
                if (!eventsHandledByDynamicEventCallbackManager.Contains(eventCode))
                {
                    throw new Exception("Event not handled by dynamic event callback manager");
                }
                if (!eventCallbacks.ContainsKey(eventCode))
                {
                    eventCallbacks.Add(eventCode, new EventCallback());
                }
                eventCallbacks[eventCode].Subscribe(callback);
            }

            public void UnSubscribeToEvent(MVEventCodes eventCode, Action<ExitGames.Client.Photon.EventData> callback)
            {
                if (!eventCallbacks[eventCode].UnSubscribe(callback))
                {
                    eventCallbacks.Remove(eventCode);
                }
            }
        }

        public EventHandling(MVNetworkGame networkGame)
        {
            this.networkGame = networkGame;
        }

        public void UncacheEventsFromJoin()
        {
            cacheEvents = false;
            while (cachedEvents.Count > 0)
            {
                OnEvent(cachedEvents.Dequeue());
            }
        }

        public void OnEvent(ExitGames.Client.Photon.EventData photonEvent)
        {
            if (cacheEvents)
            {
                cachedEvents.Enqueue(photonEvent);
                return;
            }
            if (MVGameControllerBase.JoinState != MVJoinState.Playing)
            {
                JoinUIUpdater.UpdateJoinStateForUI((MVEventCodes)photonEvent.Code);
            }
            HandleEvent((MVEventCodes)photonEvent.Code, photonEvent);
        }

        private void HandleEvent(MVEventCodes eventCode, ExitGames.Client.Photon.EventData photonEvent)
        {
            switch (eventCode)
            {
            case MVEventCodes.Join:
            {
                int profileID = (int)photonEvent[(byte)MVParameterKeys.ProfileID];
                int num3 = (int)photonEvent[(byte)MVParameterKeys.ActorNr];
                string regionCode = (string)photonEvent[(byte)MVParameterKeys.RegionCode];
                BuildTarget buildTarget = (BuildTarget)photonEvent[(byte)MVParameterKeys.ClientBuildTarget];
                MVTeam team2 = (MVTeam)(int)photonEvent[(byte)MVParameterKeys.TeamID];
                bool observer = (bool)photonEvent[(byte)MVParameterKeys.Bool];
                UserProfileData userProfileData = JsonConvert.DeserializeObject<UserProfileData>((string)photonEvent[(byte)MVParameterKeys.UserProfileData]);
                if (num3 == networkGame.LocalPlayer.ActorNr)
                {
                    Debug.LogError("Received join event for localPlayerActorNumber");
                    break;
                }
                MVPlayer mVPlayer = new MVPlayer(num3, profileID, regionCode, buildTarget, userProfileData, isReady: false, observer);
                mVPlayer.Team = team2;
                networkGame.MVPlayerContainer.Add(mVPlayer);
                break;
            }
            case MVEventCodes.RequestMaterials:
                networkGame.OnRequestMaterialsResponse((Dictionary<object, object>)photonEvent[(byte)MVParameterKeys.MaterialList]);
                break;
            case MVEventCodes.GetPlanetOwnershipTypes:
                networkGame.OnGetPlanetOwnershipTypes((Dictionary<object, object>)photonEvent[(byte)MVParameterKeys.DBQueryOutData]);
                break;
            case MVEventCodes.GetItemCategories:
                networkGame.OnGetItemCategories((Dictionary<object, object>)photonEvent[(byte)MVParameterKeys.DBQueryOutData]);
                break;
            case MVEventCodes.SetupUserAvatarEdit:
                networkGame.AllModesSetup(photonEvent);
                break;
            case MVEventCodes.SetupUserPlayMode:
                networkGame.AllModesSetup(photonEvent);
                networkGame.PlayModeSetup(photonEvent);
                break;
            case MVEventCodes.SetupUserBuildMode:
                networkGame.AllModesSetup(photonEvent);
                networkGame.PlayModeSetup(photonEvent);
                networkGame.BuildModeSetup(photonEvent);
                break;
            case MVEventCodes.GameSnapshotData:
            {
                BytePacker bytePacker = new BytePacker((byte[])photonEvent[(byte)MVParameterKeys.Data]);
                QueryType queryType = (QueryType)photonEvent[(byte)MVParameterKeys.QueryType];
                bool dataLeft = (bool)photonEvent[(byte)MVParameterKeys.QueryDataLeft];
                networkGame.HandleGameSnapshotData(bytePacker, queryType, dataLeft);
                break;
            }
            case MVEventCodes.SetActorReady:
                if ((int)photonEvent[(byte)MVParameterKeys.ActorNr] == MVGameControllerBase.Game.LocalPlayer.ActorNr)
                {
                    MVGameControllerBase.JoinState = MVJoinState.Playing;
                    HandleActorReadyMetric();
                    networkGame.GameCoinManager.Reset(networkGame);
                    networkGame.OperationRequestSender.StartSessionTime();
                }
                try
                {
                    MVGameControllerBase.Game.MVPlayerContainer.SetPlayerReady((int)photonEvent[(byte)MVParameterKeys.ActorNr], (bool)photonEvent[(byte)MVParameterKeys.Bool]);
                }
                catch (Exception)
                {
                    if (MVGameControllerBase.JoinState == MVJoinState.Playing)
                    {
                        Debug.LogError("Could not add player to player list. OwnActor=" + ((int)photonEvent[(byte)MVParameterKeys.ActorNr] == MVGameControllerBase.Game.LocalPlayer.ActorNr).ToString() + " PendingPlayer=" + MVGameControllerBase.Game.MVPlayerContainer.IsPendingPlayer((int)photonEvent[(byte)MVParameterKeys.ActorNr]).ToString());
                    }
                }
                break;
            case MVEventCodes.RequestFriends:
                networkGame.OnRequestFriendsResponse((Dictionary<object, object>)photonEvent[(byte)MVParameterKeys.Friends]);
                break;
            case MVEventCodes.GetItemInventory:
                networkGame.OnInventoryResultSetResponse((Dictionary<object, object>)photonEvent[(byte)MVParameterKeys.Data]);
                break;
            case MVEventCodes.GetItemShopInventory:
                networkGame.OnShopInventoryResultSetResponse((Dictionary<object, object>)photonEvent[(byte)MVParameterKeys.Data], !(bool)photonEvent[(byte)MVParameterKeys.HasMoreResultSets]);
                break;
            case MVEventCodes.GetBuiltInItemBusinessData:
                networkGame.OnGetBuiltInItemBusinessData((Dictionary<object, object>)photonEvent[(byte)MVParameterKeys.ItemBusinessData]);
                break;
            case MVEventCodes.LargeDBQueryAvatarShopInventory:
                networkGame.OnAvatarShopInventoryResultSetResponse((Dictionary<object, object>)photonEvent[(byte)MVParameterKeys.Data]);
                break;
            case MVEventCodes.InitializeAvatarEdit:
            {
                byte[] buffer = (byte[])photonEvent[(byte)MVParameterKeys.AvatarMetaDataWoMap];
                networkGame.AvatarMetaDataWoMap = new MvAvatarMetaDataWoMap(new BytePacker(buffer));
                break;
            }
            case MVEventCodes.GetActiveAvatar:
                networkGame.OnGetActiveAvatarResponse((int)photonEvent[(byte)MVParameterKeys.WorldObjectID]);
                break;
            case MVEventCodes.Leave:
            {
                int num4 = (int)photonEvent[(byte)MVParameterKeys.ActorNr];
                if (num4 != networkGame.LocalPlayer.ActorNr)
                {
                    if (networkGame.MVPlayerContainer.ContainsKey(num4))
                    {
                        MVPlayer mVPlayer2 = networkGame.MVPlayerContainer[num4];
                        Dictionary<object, object> dictionary6 = new Dictionary<object, object>();
                        dictionary6[(byte)0] = num4;
                        dictionary6[(byte)3] = mVPlayer2.UserProfileData.UserName;
                        dictionary6[(byte)6] = MVGameControllerBase.Game.Friends.IsFriend(mVPlayer2.ProfileID);
                        MVGameControllerBase.PostGameMsg(MVGameMsgType.UserLeft, dictionary6);
                        networkGame.gameStatCounterManager.RemoveTeamScoreOnActorLeave(num4, mVPlayer2.Team);
                        networkGame.gameStatCounterManager.RemoveStatsFromActor(num4);
                    }
                    networkGame.MVPlayerContainer.Remove(num4);
                }
                else
                {
                    Debug.LogError("Local player leave event");
                }
                break;
            }
            case MVEventCodes.NotificationEvent:
            {
                NotificationType type = (NotificationType)(int)photonEvent[(byte)MVParameterKeys.NotificationType];
                Dictionary<object, object> data = (Dictionary<object, object>)photonEvent[(byte)MVParameterKeys.NotificationData];
                networkGame.OnNotificationEventReceived(type, data);
                break;
            }
            case MVEventCodes.UnregisterWorldObject:
                networkGame.OnUnregisterWorldObjectEvent((int)photonEvent[(byte)MVParameterKeys.WorldObjectID]);
                break;
            case MVEventCodes.UpdateWorldObject:
                networkGame.OnUpdateWorldObjectEvent(photonEvent);
                break;
            case MVEventCodes.TransferOwnership:
                networkGame.OnTransferOwnershipEvent(photonEvent);
                break;
            case MVEventCodes.UnregisterPrototype:
                networkGame.OnUnregisterPrototypeEvent((int)photonEvent[(byte)MVParameterKeys.WorldInventoryID]);
                break;
            case MVEventCodes.UpdatePrototype:
                networkGame.worldNetwork.WorldInventory.OnUpdatePrototypeEvent((int)photonEvent[(byte)MVParameterKeys.WorldInventoryID], (byte[])photonEvent[(byte)MVParameterKeys.WorldInventoryData]);
                break;
            case MVEventCodes.UpdatePrototypeScale:
                networkGame.worldNetwork.WorldInventory.OnUpdatePrototypeScaleEvent((int)photonEvent[(byte)MVParameterKeys.WorldInventoryID], (float)photonEvent[(byte)MVParameterKeys.Scale]);
                break;
            case MVEventCodes.UpdateWorldObjectData:
                networkGame.worldNetwork.WorldObjectClientManagerNetwork.OnUpdateWorldObjectDataEvent((int)photonEvent[(byte)MVParameterKeys.WorldObjectID], (Dictionary<object, object>)photonEvent[(byte)MVParameterKeys.WorldObjectData]);
                break;
            case MVEventCodes.UpdateWorldObjectDataPartial:
            {
                int worldObjectID8 = (int)photonEvent[(byte)MVParameterKeys.WorldObjectID];
                Dictionary<object, object> worldObjectData = (Dictionary<object, object>)photonEvent[(byte)MVParameterKeys.WorldObjectData];
                networkGame.worldNetwork.WorldObjectClientManagerNetwork.OnUpdateWorldObjectDataPartialEvent(worldObjectID8, worldObjectData);
                break;
            }
            case MVEventCodes.RemoveWorldObjectDataPartial:
            {
                int worldObjectID7 = (int)photonEvent[(byte)MVParameterKeys.WorldObjectID];
                Dictionary<object, object> worldObjectDataToRemove = (Dictionary<object, object>)photonEvent[(byte)MVParameterKeys.WorldObjectDataToRemove];
                networkGame.worldNetwork.WorldObjectClientManagerNetwork.OnRemoveWorldObjectDataPartialEvent(worldObjectID7, worldObjectDataToRemove);
                break;
            }
            case MVEventCodes.UpdateWorldObjectRunTimeData:
                if ((int)photonEvent[(byte)MVParameterKeys.ActorNr] != networkGame.LocalPlayer.ActorNr)
                {
                    networkGame.worldNetwork.WorldObjectClientManagerNetwork.OnUpdateWorldObjectRunTimeDataEvent((int)photonEvent[(byte)MVParameterKeys.WorldObjectID], (Dictionary<object, object>)photonEvent[(byte)MVParameterKeys.WorldObjectRunTimeData]);
                }
                break;
            case MVEventCodes.AddLink:
                networkGame.OnAddLinkEvent((int)photonEvent[(byte)MVParameterKeys.LinkFromID], (int)photonEvent[(byte)MVParameterKeys.LinkToID], (int)photonEvent[(byte)MVParameterKeys.LinkID]);
                break;
            case MVEventCodes.RemoveLink:
                networkGame.OnRemoveLinkEvent((int)photonEvent[(byte)MVParameterKeys.LinkID]);
                break;
            case MVEventCodes.AddObjectLink:
                networkGame.OnAddObjectLinkEvent((int)photonEvent[(byte)MVParameterKeys.LinkFromID], (int)photonEvent[(byte)MVParameterKeys.LinkToID], (int)photonEvent[(byte)MVParameterKeys.LinkID]);
                break;
            case MVEventCodes.RemoveObjectLink:
                networkGame.OnRemoveObjectLinkEvent((int)photonEvent[(byte)MVParameterKeys.LinkID]);
                break;
            case MVEventCodes.RemoveItemFromInventory:
                networkGame.OnRemoveItemFromInventory((int)photonEvent[(byte)MVParameterKeys.ItemID]);
                break;
            case MVEventCodes.InventoryChange:
                networkGame.OnInventoryChange((Dictionary<object, object>)photonEvent[(byte)MVParameterKeys.Data], (long)photonEvent[51]);
                break;
            case MVEventCodes.FriendRequest:
            {
                int friendID2 = (int)photonEvent[(byte)MVParameterKeys.FriendID];
                int profileID3 = (int)photonEvent[(byte)MVParameterKeys.ProfileID];
                int friendProfileID = (int)photonEvent[(byte)MVParameterKeys.FriendProfileID];
                networkGame.OnFriendRequestEvent(friendID2, profileID3, friendProfileID);
                break;
            }
            case MVEventCodes.FriendUpdate:
            {
                int friendID = (int)photonEvent[(byte)MVParameterKeys.FriendID];
                int profileID2 = (int)photonEvent[(byte)MVParameterKeys.ProfileID];
                FriendStatus status = (FriendStatus)photonEvent[(byte)MVParameterKeys.FriendStatusID];
                networkGame.OnFriendUpdateEvent(friendID, profileID2, status);
                break;
            }
            case MVEventCodes.TriggerBoxEnter:
            {
                int worldObjectID6 = (int)photonEvent[(byte)MVParameterKeys.WorldObjectID];
                int actorNr2 = (int)photonEvent[(byte)MVParameterKeys.ActorNr];
                networkGame.OnTriggerBoxEnterEvent(actorNr2, worldObjectID6);
                break;
            }
            case MVEventCodes.TriggerBoxExit:
            {
                int worldObjectID5 = (int)photonEvent[(byte)MVParameterKeys.WorldObjectID];
                int actorNr = (int)photonEvent[(byte)MVParameterKeys.ActorNr];
                networkGame.OnTriggerBoxExitEvent(actorNr, worldObjectID5);
                break;
            }
            case MVEventCodes.TriggerBoxStayBegin:
            {
                int worldObjectID4 = (int)photonEvent[(byte)MVParameterKeys.WorldObjectID];
                int instigatorId = (int)photonEvent[(byte)MVParameterKeys.ActorNr];
                networkGame.OnTriggerBoxStayBegin(worldObjectID4, instigatorId);
                break;
            }
            case MVEventCodes.TriggerBoxStayEnd:
            {
                int worldObjectID3 = (int)photonEvent[(byte)MVParameterKeys.WorldObjectID];
                networkGame.OnTriggerBoxStayEnd(worldObjectID3);
                break;
            }
            case MVEventCodes.LockHierarchy:
                networkGame.OnLockHierarchyEvent(photonEvent);
                break;
            case MVEventCodes.WoUniquePrototype:
                networkGame.OnWoUniquePrototypeEvent((int)photonEvent[(byte)MVParameterKeys.WorldObjectID], (int)photonEvent[(byte)MVParameterKeys.WorldInventoryID]);
                break;
            case MVEventCodes.GameStateChange:
                networkGame.NetworkGameStateListener.ChangeState((MVGameStateType)(int)photonEvent[(byte)MVParameterKeys.GameStateType], (int)photonEvent[(byte)MVParameterKeys.GameStateStartTime], (int)photonEvent[(byte)MVParameterKeys.GameStateDuration], fromGameSnapshot: false);
                break;
            case MVEventCodes.PropertiesChanged:
            {
                Dictionary<object, object> dictionary5 = (Dictionary<object, object>)photonEvent[(byte)MVParameterKeys.Properties];
                {
                    foreach (string key in dictionary5.Keys)
                    {
                        Debug.Log(key + ": " + dictionary5[key]);
                    }
                    break;
                }
            }
            case MVEventCodes.ResetLogicChunk:
                networkGame.OnResetLogicChunkEvent((int)photonEvent[(byte)MVParameterKeys.WorldObjectID]);
                break;
            case MVEventCodes.PickupItemStateChange:
                networkGame.OnPickupItemStateChangeEvent((PickupItemState)(int)photonEvent[(byte)MVParameterKeys.PickupItemState], (int)photonEvent[(byte)MVParameterKeys.WorldObjectID], (int)photonEvent[(byte)MVParameterKeys.ActorNr]);
                break;
            case MVEventCodes.UpdateLineOfFire:
            {
                Vector3 camOrigin = new Vector3((float)photonEvent[(byte)MVParameterKeys.CamOriginX], (float)photonEvent[(byte)MVParameterKeys.CamOriginY], (float)photonEvent[(byte)MVParameterKeys.CamOriginZ]);
                Vector3 camDir = new Vector3((float)photonEvent[(byte)MVParameterKeys.CamDirX], (float)photonEvent[(byte)MVParameterKeys.CamDirY], (float)photonEvent[(byte)MVParameterKeys.CamDirZ]);
                networkGame.OnUpdateLineOfFire((int)photonEvent[(byte)MVParameterKeys.WorldObjectID], camOrigin, camDir);
                break;
            }
            case MVEventCodes.WorldObjectRPCEvent:
                networkGame.OnWorldObjectRPCEvent(photonEvent);
                break;
            case MVEventCodes.PostGameMsgEvent:
                MVGameControllerBase.PostGameMsg((MVGameMsgType)(int)photonEvent[(byte)MVParameterKeys.GameMsgType], (Dictionary<object, object>)photonEvent[(byte)MVParameterKeys.Message]);
                break;
            case MVEventCodes.SetTeam:
                networkGame.OnSetTeamEvent((int)photonEvent[(byte)MVParameterKeys.ActorNr], (MVTeam)Enum.ToObject(typeof(MVTeam), (int)photonEvent[(byte)MVParameterKeys.TeamID]));
                break;
            case MVEventCodes.TransferWorldObjectsToGroup:
                networkGame.OnTransferWorldObjectsToGroup(photonEvent);
                break;
            case MVEventCodes.CloneWorldObjectTree:
                networkGame.OnCloneWorldObjectTree(photonEvent);
                break;
            case MVEventCodes.CloneWorldObjectTreeWithPosition:
                networkGame.OnCloneWorldObjectTreePosition(photonEvent);
                break;
            case MVEventCodes.CloneTempWorldObjectWithOriginalReferenceEvent:
                networkGame.OnCloneTempWorldObjectWithOriginalReferenceEvent(photonEvent);
                break;
            case MVEventCodes.GetGameBatch:
                networkGame.OnGetGameBatch(photonEvent);
                break;
            case MVEventCodes.GameQueryReady:
                networkGame.OnGameQueryReady(photonEvent);
                break;
            case MVEventCodes.PostWinnerReport:
                networkGame.OnPostWinnerReportEvent();
                break;
            case MVEventCodes.CollectiblePickedUp:
                networkGame.OnCollectiblePickedUp(photonEvent);
                break;
            case MVEventCodes.SetWorldObjectsToPurchasedEvent:
                networkGame.OnSetWorldObjectsToPurchasedEvent((int)photonEvent[(byte)MVParameterKeys.ProfileID], (int)photonEvent[(byte)MVParameterKeys.ItemID]);
                break;
            case MVEventCodes.AchievementUnlockedEvent:
                Debug.Log($"Profile with ID {(int)photonEvent[(byte)MVParameterKeys.ProfileID]} unlocked Achievement {(AchievementType)photonEvent[(byte)MVParameterKeys.Achievement]}");
                break;
            case MVEventCodes.AttachWorldObjectToSeat:
            {
                Dictionary<object, object> dictionary4 = (Dictionary<object, object>)photonEvent[(byte)MVParameterKeys.WorldObjectIDs];
                int seatOwnerWoID = (int)dictionary4[(byte)4];
                int worldObjectID2 = (int)dictionary4[(byte)0];
                networkGame.PlayerController.OnAttachWorldObjectToSeat((int)photonEvent[(byte)MVParameterKeys.ActorNr], seatOwnerWoID, worldObjectID2, (byte)photonEvent[(byte)MVParameterKeys.SeatID]);
                break;
            }
            case MVEventCodes.DetachWorldObjectFromVehicle:
            {
                Debug.LogWarning("Should probably be behind an interface on MVPlayer?");
                int id2 = (int)photonEvent[(byte)MVParameterKeys.WorldObjectID];
                MVWorldObjectClient worldObjectClient4 = networkGame.WorldObjectClientManager.GetWorldObjectClient(id2);
                if (worldObjectClient4 != null && worldObjectClient4 is MVAvatar)
                {
                    ((MVAvatar)worldObjectClient4).OnLeaveVehicle();
                }
                break;
            }
            case MVEventCodes.ForceDetachWorldObjectFromVehicle:
            {
                int[] array = (int[])photonEvent[(byte)MVParameterKeys.WorldObjectIDs];
                MVWorldObjectClient worldObjectClient2 = networkGame.WorldObjectClientManager.GetWorldObjectClient(array[0]);
                MVWorldObjectClient worldObjectClient3 = networkGame.WorldObjectClientManager.GetWorldObjectClient(array[1]);
                Debug.Log("MVEventCodes.ForceDetachWorldObjectFromVehicle");
                if (worldObjectClient2 != null)
                {
                    Debug.Log("vehicle != null");
                    if (worldObjectClient3.GroupId == worldObjectClient2.Id)
                    {
                        Debug.Log("attachedObject.GroupId == vehicle.GroupId");
                        ((MVAvatarLocal)worldObjectClient3).LeaveVehicle(leaveBecauseOfServer: true);
                        networkGame.PlayerController.HandleDetachWorldObjectFromVehicle(success: true);
                    }
                }
                break;
            }
            case MVEventCodes.SpawnVehicleWithDriver:
            {
                Dictionary<object, object> dictionary3 = (Dictionary<object, object>)photonEvent[(byte)MVParameterKeys.WorldObjectIDs];
                int id = (int)dictionary3[(byte)1];
                int worldObjectID = (int)dictionary3[(byte)0];
                MVWorldObjectSpawnerVehicle mVWorldObjectSpawnerVehicle = (MVWorldObjectSpawnerVehicle)networkGame.WorldObjectClientManager.GetWorldObjectClient(id);
                int spawnWorldObjectID = mVWorldObjectSpawnerVehicle.SpawnWorldObjectID;
                int num2 = (int)dictionary3[(byte)3];
                int ownerActorNumber = (int)photonEvent[(byte)MVParameterKeys.ActorNr];
                int cloneLinkId = (int)photonEvent[(byte)MVParameterKeys.LinkID];
                int cloneObjectLinkId = (int)photonEvent[(byte)MVParameterKeys.ObjectLinkID];
                int takeTime = (int)photonEvent[(byte)MVParameterKeys.Timestamp];
                networkGame.worldNetwork.OnCloneWorldObjectTreeEvent(ownerActorNumber, 0, cloneToRootGroup: true, spawnWorldObjectID, num2, cloneLinkId, cloneObjectLinkId);
                MVWorldObjectClient worldObjectClient = networkGame.WorldObjectClientManager.GetWorldObjectClient(num2);
                MVWorldObjectClient.CallBackDelegate callBack = (MVWorldObjectClient wo) =>
                {
                    wo.InteractionFlags = InteractionFlags.None;
                };
                worldObjectClient.TraverseRecursiveTail(callBack);
                networkGame.PlayerController.OnAttachWorldObjectToSeat((int)photonEvent[(byte)MVParameterKeys.ActorNr], num2, worldObjectID, (byte)photonEvent[(byte)MVParameterKeys.SeatID]);
                mVWorldObjectSpawnerVehicle.Take(takeTime);
                break;
            }
            case MVEventCodes.Reward:
            {
                int num = (int)photonEvent[(byte)MVParameterKeys.Amount];
                RewardReason rewardReason = (RewardReason)photonEvent[(byte)MVParameterKeys.RewardReason];
                RewardType rewardType = (RewardType)photonEvent[(byte)MVParameterKeys.RewardType];
                Debug.Log($"Amount {num}, rewardReason {rewardReason}, rewardType {rewardType} ");
                BrowserComm.ToJavaScript.ExternalCall("refreshCredentials");
                break;
            }
            case MVEventCodes.RuntimeEvent:
            {
                byte[] buffer3 = (byte[])photonEvent[(byte)MVParameterKeys.Data];
                networkGame.worldNetwork.RuntimeEventManagerNetwork.HandleRuntimeEvent(RuntimeEvent.Create(new BytePacker(buffer3)));
                break;
            }
            case MVEventCodes.ResetTerrainEvent:
                networkGame.worldNetwork.RuntimeEventManagerNetwork.ResetTerrain();
                break;
            case MVEventCodes.UpdateGameStat:
            {
                int actorNumber = (int)photonEvent[(byte)MVParameterKeys.ActorNr];
                MVTeam team = (MVTeam)(int)photonEvent[(byte)MVParameterKeys.TeamID];
                GameStatCounterType counterType = (GameStatCounterType)(byte)photonEvent[(byte)MVParameterKeys.StatCounterType];
                int value2 = (int)photonEvent[(byte)MVParameterKeys.GameStatValue];
                int otherID = (int)photonEvent[(byte)MVParameterKeys.GameStatOtherID];
                bool includeTeamScore = (bool)photonEvent[(byte)MVParameterKeys.GameStatUpdateTeamScore];
                if ((bool)photonEvent[(byte)MVParameterKeys.GameStatIncrement])
                {
                    networkGame.gameStatCounterManager.Increment(counterType, team, actorNumber, value2, otherID, includeTeamScore);
                }
                else
                {
                    networkGame.gameStatCounterManager.Update(counterType, actorNumber, team, value2, otherID, includeTeamScore);
                }
                break;
            }
            case MVEventCodes.UpdateGameStatType:
            {
                byte[] stat = (byte[])photonEvent[(byte)MVParameterKeys.GameStatCounterData];
                networkGame.gameStatCounterManager.SetStat(stat);
                break;
            }
            case MVEventCodes.UpdateAvatarMetaData:
            {
                int woID = (int)photonEvent[(byte)MVParameterKeys.WorldObjectID];
                byte[] buffer2 = (byte[])photonEvent[(byte)MVParameterKeys.AvatarMetaData];
                MvAvatarMetaData mvAvatarMetaData = new MvAvatarMetaData(new BytePacker(buffer2));
                Debug.Log(mvAvatarMetaData);
                networkGame.AvatarMetaDataWoMap.Add(woID, mvAvatarMetaData);
                break;
            }
            case MVEventCodes.LevelChanged:
                networkGame.OnLevelChanged((int)photonEvent[(byte)MVParameterKeys.ActorNr], (int)photonEvent[(byte)MVParameterKeys.Level]);
                break;
            case MVEventCodes.GameBoostEvent:
            {
                bool boostEnabled = (bool)photonEvent[(byte)MVParameterKeys.GameCoinBoosterEnabled];
                networkGame.GameCoinManager.OnGameBoostChanged(boostEnabled);
                break;
            }
            case MVEventCodes.PendingByteDataBatch:
                networkGame.OnGetGameBatch(photonEvent);
                break;
            case MVEventCodes.SyncronizePing:
                MVGameControllerBase.OperationRequests.SyncronizePing();
                break;
            case MVEventCodes.JoinNotification:
            {
                Debug.Log("MVEventCodes.JoinNotification");
                Dictionary<object, object> dictionary2 = new Dictionary<object, object>();
                dictionary2.Add((byte)0, (int)photonEvent[(byte)MVParameterKeys.ActorNr]);
                Dictionary<object, object> gameMsgData = dictionary2;
                MVGameControllerBase.PostGameMsg(MVGameMsgType.UserJoined, gameMsgData);
                break;
            }
            case MVEventCodes.SetSayChatBubbleVisible:
            {
                Dictionary<object, object> dictionary = (Dictionary<object, object>)photonEvent[(byte)MVParameterKeys.Data];
                bool visible = (bool)dictionary["V"];
                networkGame.OnSetSayChatBubbleVisible((int)photonEvent[(byte)MVParameterKeys.ActorNr], visible);
                break;
            }
            case MVEventCodes.LogicFrame:
                networkGame.logicObjectManagerClientWrapper.Step();
                break;
            case MVEventCodes.LogicFastForward:
                Debug.Log("Fast forward");
                networkGame.logicObjectManagerClientWrapper.FastForward((int)photonEvent[(byte)MVParameterKeys.Timestamp]);
                break;
            case MVEventCodes.LogicFastForwardEventImmediate:
                networkGame.logicObjectManagerClientWrapper.FastForwardImmediately((int)photonEvent[(byte)MVParameterKeys.Timestamp]);
                break;
            case MVEventCodes.LogicObjectFiringStateChange:
            case MVEventCodes.CollectTheItemDropOff:
                networkGame.logicObjectManagerClientWrapper.EnqueueLogicEvent(photonEvent);
                break;
            case MVEventCodes.XPReceivedEvent:
                Debug.Log("MVEventCodes.XPReceivedEvent");
                break;
            case MVEventCodes.XPReward:
                networkGame.LocalPlayer.AddXp((int)photonEvent[(byte)MVParameterKeys.CurrentPlayerXP], (XPRewardType)(byte)photonEvent[(byte)MVParameterKeys.XPRewardType], (int)photonEvent[(byte)MVParameterKeys.AmountXP], (int)photonEvent[(byte)MVParameterKeys.Count]);
                break;
            case MVEventCodes.GetProfileMetaData:
                FirstTimeEventManager.GetProfileMetaDataOk = (bool)photonEvent[(byte)MVParameterKeys.Bool];
                if (FirstTimeEventManager.GetProfileMetaDataOk)
                {
                    ProfileMetaData profileMetaData = JsonConvert.DeserializeObject<ProfileMetaData>((string)photonEvent[(byte)MVParameterKeys.MetaData]);
                    StatHatWrapper.Count("FirstTime.Success", 1);
                    FirstTimeEventManager.Initialize(profileMetaData.FirstTimeState);
                    HighlightManager.Init((string)photonEvent[(byte)MVParameterKeys.Data]);
                    ProfileSettingsManager.Init(profileMetaData.ProfileSettingsState);
                    MVGameControllerBase.GoldRewardManager.Initialize((bool)photonEvent[(byte)MVParameterKeys.GoldRewardedGame]);
                    Debug.Log("(bool)photonEvent[(byte)MVParameterKeys.GoldRewardedGame] " + ((bool)photonEvent[(byte)MVParameterKeys.GoldRewardedGame]).ToString());
                }
                break;
            case MVEventCodes.ServerError:
                MVGameControllerBase.PostGameMsg(MVGameMsgType.Warning, "Server error: " + (string)photonEvent[(byte)MVParameterKeys.Data]);
                break;
            case MVEventCodes.GoldRewardedForLevel:
            {
                GoldRewardedForLevelCollection goldRewardedForLevelCollection = JsonConvert.DeserializeObject<GoldRewardedForLevelCollection>((string)photonEvent[(byte)MVParameterKeys.Data]);
                Dictionary<int, int> levelGoldRewards = goldRewardedForLevelCollection.levelGoldRewards;
                networkGame.LevelRewardsManager.AddClaimedLevelRewards(levelGoldRewards);
                break;
            }
            case MVEventCodes.NextLevelGoldReward:
            {
                GoldRewardedForLevelData goldRewardedForLevelData = JsonConvert.DeserializeObject<GoldRewardedForLevelData>((string)photonEvent[(byte)MVParameterKeys.Data]);
                networkGame.LevelRewardsManager.SetNextLevelReward(goldRewardedForLevelData.level, goldRewardedForLevelData.goldReward);
                break;
            }
            case MVEventCodes.GetPublishedPlanetProfileData:
            {
                string value = (string)photonEvent[(byte)MVParameterKeys.Data];
                if (!string.IsNullOrEmpty(value))
                {
                    PlayerGamePassProgressionPackage playerGamePassProgressionPackage = JsonConvert.DeserializeObject<PlayerGamePassProgressionPackage>(value);
                    GamePassesManager.PlayerPlanetData = playerGamePassProgressionPackage.playerPlanetData;
                    GamePassesManager.playerTierStateCalculator = playerGamePassProgressionPackage.playerTierStateCalculator;
                }
                break;
            }
            case MVEventCodes.PlayerPlanetData:
            {
                PlayerPlanetData playerPlanetData = JsonConvert.DeserializeObject<PlayerPlanetData>((string)photonEvent[(byte)MVParameterKeys.Data]);
                Debug.Log(playerPlanetData);
                GamePassesManager.UpdatePlayerPlanetData(playerPlanetData);
                networkGame.MVPlayerContainer.LocalPlayer.PlayerPlanetData = playerPlanetData;
                break;
            }
            case MVEventCodes.PlayerPlanetRemote:
            {
                PlayerPlanetDataRemote playerPlanetDataRemote = JsonConvert.DeserializeObject<PlayerPlanetDataRemote>((string)photonEvent[(byte)MVParameterKeys.Data]);
                Debug.Log(playerPlanetDataRemote);
                networkGame.MVPlayerContainer[(int)photonEvent[(byte)MVParameterKeys.ActorNr]].PlayerPlanetDataRemote = playerPlanetDataRemote;
                break;
            }
            case MVEventCodes.HighScores:
            {
                HighScoreDatas highScoreDatas2 = JsonConvert.DeserializeObject<HighScoreDatas>((string)photonEvent[(byte)MVParameterKeys.Data]);
                GamePassesHighScoreUpdateManager.UpdateHigscore(highScoreDatas2);
                Debug.Log(highScoreDatas2);
                break;
            }
            case MVEventCodes.PlayerTierStateCalculatorChanged:
            {
                PlayerTierStateCalculator playerTierStateCalculator = JsonConvert.DeserializeObject<PlayerTierStateCalculator>((string)photonEvent[(byte)MVParameterKeys.Data]);
                Debug.Log(playerTierStateCalculator);
                GamePassesManager.playerTierStateCalculator = playerTierStateCalculator;
                break;
            }
            case MVEventCodes.GetProjectEarnings:
            {
                ProjectEarningsReport newProjectEarningReport = JsonConvert.DeserializeObject<ProjectEarningsReport>((string)photonEvent[(byte)MVParameterKeys.Data]);
                GamePassesProjectEarningsManager.UpdateProjectEarningReport(newProjectEarningReport);
                break;
            }
            case MVEventCodes.TopHighScores:
            {
                HighScoreDatas highScoreDatas = JsonConvert.DeserializeObject<HighScoreDatas>((string)photonEvent[(byte)MVParameterKeys.Data]);
                GamePassesHighScoreUpdateManager.UpdateHigscore(highScoreDatas);
                Debug.Log(highScoreDatas);
                break;
            }
            case MVEventCodes.GetKogamaVat:
            {
                KogamaVatValues vatValues = JsonConvert.DeserializeObject<KogamaVatValues>((string)photonEvent[(byte)MVParameterKeys.Data]);
                SubscriberRewardDataManager.VatValues = vatValues;
                break;
            }
            case MVEventCodes.SetActiveSpawnRole:
            {
                Vector3 position = TransformHelper.GetPosition(photonEvent.Parameters);
                Quaternion rotation = TransformHelper.GetRotation(photonEvent.Parameters);
                MVGameControllerBase.Game.MVPlayerContainer[(int)photonEvent[(byte)MVParameterKeys.ActorNr]].SpawnRolesManager.ActivateSpawnRole((int)photonEvent[(byte)MVParameterKeys.Id], position, rotation);
                break;
            }
            case MVEventCodes.ReplicateSpawnRoleData:
            {
                SpawnRolesRuntimeData spawnRolesRuntimeData = JsonConvert.DeserializeObject<SpawnRolesRuntimeData>((string)photonEvent[(byte)MVParameterKeys.Data]);
                SpawnRoleChangeHandlerRemote spawnRoleChangeHandler = new SpawnRoleChangeHandlerRemote();
                MVGameControllerBase.Game.MVPlayerContainer.GetPlayerUnsafe((int)photonEvent[(byte)MVParameterKeys.ActorNr]).SetupSpawnRoleManager(spawnRoleChangeHandler, spawnRolesRuntimeData);
                break;
            }
            case MVEventCodes.GetSubscriptionPerksData:
                SubscriberRewardDataManager.SetBaseXPBonus((int)photonEvent[(byte)MVParameterKeys.Data]);
                break;
            case MVEventCodes.SetSpawnRoleBody:
            {
                SpawnRoleBodySwitchData spawnRoleBodySwitchData = JsonConvert.DeserializeObject<SpawnRoleBodySwitchData>((string)photonEvent[(byte)MVParameterKeys.Data]);
                MVWorldObjectClient worldObjectClient5 = MVGameControllerBase.WOCM.GetWorldObjectClient(spawnRoleBodySwitchData.spawnRoleCreatorWoId);
                networkGame.OnUnregisterWorldObjectEvent(spawnRoleBodySwitchData.deletedProtoBodyWoId);
                networkGame.OnUnregisterWorldObjectEvent(spawnRoleBodySwitchData.deletedBodyWoId);
                ((MVAvatarSpawnRoleCreator)worldObjectClient5).UpdateAvatarBody(spawnRoleBodySwitchData, (bool)photonEvent[(byte)MVParameterKeys.Bool]);
                break;
            }
            case MVEventCodes.VehicleGotEnergy:
            {
                Dictionary<object, object> dictionary7 = (Dictionary<object, object>)photonEvent[(byte)MVParameterKeys.WorldObjectIDs];
                MVWorldObjectClient worldObjectClient6 = networkGame.WorldObjectClientManager.GetWorldObjectClient((int)dictionary7[(byte)1]);
                int takeTime2 = (int)photonEvent[(byte)MVParameterKeys.Timestamp];
                ((MVWorldObjectSpawnerVehicleEnergy)worldObjectClient6).Take(takeTime2);
                break;
            }
            case MVEventCodes.ActorStateChange:
                if (networkGame.MVPlayerContainer.TryGetForStateChange(photonEvent.Sender, out MVPlayer player))
                {
                    PlayerGameState playerGameState = (PlayerGameState)photonEvent[(byte)MVParameterKeys.OperationType];
                    if (player.PlayerState != playerGameState)
                    {
                        player.PlayerState = playerGameState;
                    }
                }
                else
                {
                    Debug.LogWarning("Could not change player game state for actor as we could not find the player");
                }
                break;
            case MVEventCodes.Handshake:
                MVGameControllerBase.OperationRequests.JoinGame(SecurityHelper.Encrypt((string)photonEvent[(byte)MVParameterKeys.Data]));
                break;
            default:
                if (dynamicEventCallbackManager.IsDynamicEvent(eventCode))
                {
                    dynamicEventCallbackManager.Notify(eventCode, photonEvent);
                }
                else
                {
                    Debug.LogError("Unknown event: " + eventCode);
                }
                break;
            }
        }

        public void SubscribeToEvent(MVEventCodes eventCode, Action<ExitGames.Client.Photon.EventData> callback)
        {
            dynamicEventCallbackManager.SubscribeToEvent(eventCode, callback);
        }

        public void UnSubscribeToEvent(MVEventCodes eventCode, Action<ExitGames.Client.Photon.EventData> callback)
        {
            dynamicEventCallbackManager.UnSubscribeToEvent(eventCode, callback);
        }

        private void HandleActorReadyMetric()
        {
            StatHatWrapper.Count(MVJoinState.Playing.ToString(), 1);
            double totalMilliseconds = DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
            if (MVGameControllerBase.LoadStats.DOMReady > 0.0)
            {
                float num = (float)(totalMilliseconds - MVGameControllerBase.LoadStats.DOMReady);
                Debug.Log("CompleteJoinTime " + num);
                if (num > 0f && num < 250000f)
                {
                    StatHatWrapper.Value("CompleteJoinTime", num);
                    StatHatWrapper.Value("CompleteJoinTime." + MVGameControllerBase.GameMode, num);
                }
            }
            if (MVGameControllerBase.LoadStats.PluginInit > 0.0)
            {
                float num2 = (float)(totalMilliseconds - MVGameControllerBase.LoadStats.PluginInit);
                Debug.Log("JoinAndInitializationTime " + num2);
                if (num2 > 0f && num2 < 250000f)
                {
                    StatHatWrapper.Value("JoinAndInitializationTime", num2);
                    StatHatWrapper.Value("JoinAndInitializationTime." + MVGameControllerBase.GameMode, num2);
                }
            }
            if (MVGameControllerBase.LoadStats.GameStartTime > 0.0)
            {
                float num3 = (float)(totalMilliseconds - MVGameControllerBase.LoadStats.GameStartTime);
                if (num3 > 0f && num3 < 250000f)
                {
                    StatHatWrapper.Value("JoinTime", num3);
                    StatHatWrapper.Value("JoinTime." + MVGameControllerBase.GameMode, num3);
                }
            }
            if (MVGameControllerBase.IsTouristSession)
            {
                StatHatWrapper.Count("SessionType.Tourist", 1);
                if (MVGameControllerBase.GameSessionData.embedded)
                {
                    StatHatWrapper.Count("SessionType.TouristEmbedded", 1);
                }
            }
            else
            {
                StatHatWrapper.Count("SessionType.", 1);
                if (MVGameControllerBase.GameSessionData.embedded)
                {
                    StatHatWrapper.Count("SessionType.Embedded", 1);
                }
            }
            MVGameControllerBase.OperationRequests.IncrementStatRequest(IncrementStatRequestType.JoinCompleted);
        }
    }

    private class GameDataQueryManager
    {
        private readonly Dictionary<int, GameDataQuery> gameDataQueries = new Dictionary<int, GameDataQuery>();

        public class GameDataQuery
        {
            private BytePacker bp;
            private int instigatorActorNumber;

            public QueryType QueryType { get; private set; }
            public int InstigatorActorNumber => instigatorActorNumber;

            public GameDataQuery(BytePacker bp, int instigatorActorNumber, QueryType queryType)
            {
                this.bp = bp;
                this.instigatorActorNumber = instigatorActorNumber;
                QueryType = queryType;
            }

            public override string ToString()
            {
                return $"[GameDataQuery: InstigatorActorNumber={InstigatorActorNumber}, BPLength={bp.Length}]";
            }

            public void AddGameDataQuery(GameDataQuery gameDataQuery)
            {
                bp.Position = bp.Length;
                bp.Write(gameDataQuery.GetBytePacker().ToArray());
            }

            public BytePacker GetBytePacker()
            {
                bp.Position = 0;
                return bp;
            }
        }

        public GameDataQueryManager() { }

        public void HandleDataBatch(int instigator, int queryId, QueryType queryType, bool queryDataLeft, BytePacker bp)
        {
            GameDataQuery gameDataQuery = new GameDataQuery(bp, instigator, queryType);
            OnGetGameBatch(queryId, gameDataQuery);
            if (!queryDataLeft)
            {
                OnGameQueryReady(queryId);
            }
        }

        public void OnGameQueryReady(int queryId)
        {
            GameDataQuery gameDataQuery = gameDataQueries[queryId];
            InitializeGameQueryData(gameDataQuery);
        }

        private void OnGetGameBatch(int queryId, GameDataQuery gameDataQuery)
        {
            if (gameDataQueries.ContainsKey(queryId))
            {
                gameDataQueries[queryId].AddGameDataQuery(gameDataQuery);
            }
            else
            {
                gameDataQueries.Add(queryId, gameDataQuery);
            }
        }

        private void InitializeGameQueryData(GameDataQuery gameDataQuery)
        {
            switch (gameDataQuery.QueryType)
            {
            case QueryType.AddToGameWorld:
                MVGameControllerBase.Game.worldNetwork.AddGameQueryDataToGameWorld(gameDataQuery.GetBytePacker(), gameDataQuery.InstigatorActorNumber);
                break;
            case QueryType.Item:
                if (MVGameControllerBase.Game.ReceivedItemFromQuery != null)
                {
                    ReceivedItemFromQueryEventArgs e2 = new ReceivedItemFromQueryEventArgs(gameDataQuery.GetBytePacker(), gameDataQuery.InstigatorActorNumber);
                    MVGameControllerBase.Game.ReceivedItemFromQuery(this, e2);
                }
                break;
            case QueryType.Bodies:
                if (MVGameControllerBase.Game.ReceivedAvatarBodiesFromQuery != null)
                {
                    ReceivedItemFromQueryEventArgs e = new ReceivedItemFromQueryEventArgs(gameDataQuery.GetBytePacker(), gameDataQuery.InstigatorActorNumber);
                    MVGameControllerBase.Game.ReceivedAvatarBodiesFromQuery(this, e);
                }
                break;
            case QueryType.AccessoryUserData:
            {
                byte[] bytes = gameDataQuery.GetBytePacker().ToArray();
                string obj = Encoding.ASCII.GetString(bytes);
                MVGameControllerBase.Game.ReceivedAccessoryData(obj);
                break;
            }
            }
        }
    }

    private class LogicEventQueue
    {
        private readonly Dictionary<int, Queue<ExitGames.Client.Photon.EventData>> logicEvents = new Dictionary<int, Queue<ExitGames.Client.Photon.EventData>>();

        public int Count => logicEvents.Count;

        public LogicEventQueue() { }

        public void Enqueue(ExitGames.Client.Photon.EventData eventData)
        {
            int key = (int)eventData[(byte)MVParameterKeys.Timestamp];
            if (!logicEvents.ContainsKey(key))
            {
                logicEvents.Add(key, new Queue<EventData>());
            }
            logicEvents[key].Enqueue(eventData);
        }

        public void Dequeue(int timestamp)
        {
            if (logicEvents.ContainsKey(timestamp))
            {
                Queue<EventData> queue = logicEvents[timestamp];
                logicEvents.Remove(timestamp);
                while (queue.Count > 0)
                {
                    HandleEvent(queue.Dequeue());
                }
            }
        }

        private void HandleEvent(ExitGames.Client.Photon.EventData photonEvent)
        {
            MVEventCodes code = (MVEventCodes)photonEvent.Code;
            switch (code)
            {
            case MVEventCodes.LogicObjectFiringStateChange:
                ((IIsLogicObjectFiringEventHandler)MVGameControllerBase.WOCM.GetWorldObjectClient((int)photonEvent[(byte)MVParameterKeys.WorldObjectID])).OnIsFiringChanged((bool)photonEvent[(byte)MVParameterKeys.IsFiring]);
                break;
            case MVEventCodes.CollectTheItemDropOff:
            {
                int[] array = (int[])photonEvent[(byte)MVParameterKeys.WorldObjectIDs];
                int instigatorWoID = array[0];
                int id = array[1];
                ((CollectTheItemDropOff)MVGameControllerBase.WOCM.GetWorldObjectClient(id)).DropWoId(instigatorWoID);
                break;
            }
            default:
                Debug.LogError("Unknown logic event: " + code);
                break;
            }
        }
    }

    private class LogicObjectManagerClientWrapper
    {
        private LogicEventQueue logicEventQueue;
        private readonly MVNetworkGame networkGame;
        private UpdateEvaluator updateEvaluatorStep = new UpdateEvaluator(100);
        private UpdateEvaluator fastFordwardUpdateEvaluator = new UpdateEvaluator(10);

        public int StepTimeStamp => updateEvaluatorStep.StepTimestamp;

        public LogicObjectManagerClientWrapper(MVNetworkGame networkGame, int stepTimestamp)
        {
            this.networkGame = networkGame;
            updateEvaluatorStep.StepTimestamp = stepTimestamp;
            logicEventQueue = new LogicEventQueue();
        }

        public void EnqueueLogicEvent(ExitGames.Client.Photon.EventData eventData)
        {
            logicEventQueue.Enqueue(eventData);
        }

        public void Step()
        {
            ExecuteRemainingFrames();
            updateEvaluatorStep.StepTimestamp += 1000;
        }

        public void FastForward(int timestamp)
        {
            fastFordwardUpdateEvaluator.StepTimestamp = timestamp;
        }

        public void FastForwardImmediately(int timestamp)
        {
            while (networkGame.LogicObjectManager.TimeStamp < timestamp)
            {
                UpdateLogicObjectManager();
            }
        }

        public void Reset()
        {
            updateEvaluatorStep.StepTimestamp += 1000;
            ExecuteRemainingFrames();
            if (logicEventQueue.Count != 0)
            {
                Debug.LogError("logic event queue not cleared on reset");
            }
            networkGame.LogicObjectManager.Reset();
            updateEvaluatorStep.StepTimestamp = 0;
            fastFordwardUpdateEvaluator.StepTimestamp = 0;
        }

        public void Update()
        {
            while (fastFordwardUpdateEvaluator.DoUpdate(networkGame.LogicObjectManager))
            {
                UpdateLogicObjectManager();
            }
            while (updateEvaluatorStep.DoUpdate(networkGame.LogicObjectManager))
            {
                UpdateLogicObjectManager();
            }
        }

        private void ExecuteRemainingFrames()
        {
            while (networkGame.LogicObjectManager.TimeStamp < updateEvaluatorStep.StepTimestamp)
            {
                UpdateLogicObjectManager();
            }
        }

        private void UpdateLogicObjectManager()
        {
            logicEventQueue.Dequeue(networkGame.LogicObjectManager.TimeStamp);
            networkGame.LogicObjectManager.Update();
        }
    }

    private class UpdateEvaluator
    {
        private int lastUpdateTick;
        private int accumulatedTime;
        private int stepTimestamp;
        private readonly int updateInterval;

        public int StepTimestamp
        {
            get
            {
                return stepTimestamp;
            }
            set
            {
                stepTimestamp = value;
                lastUpdateTick = WaitForTicksLocal.GetEnvironmentTick(0);
                accumulatedTime = 0;
            }
        }

        public int UpdateInterval => updateInterval;

        public UpdateEvaluator(int updateInterval)
        {
            this.updateInterval = updateInterval;
        }

        public bool DoUpdate(LogicObjectManager logicObjectManager)
        {
            int num = WaitForTicksLocal.Diff(lastUpdateTick);
            lastUpdateTick = WaitForTicksLocal.GetEnvironmentTick(0);
            accumulatedTime += num;
            if (accumulatedTime >= updateInterval && logicObjectManager.TimeStamp < stepTimestamp)
            {
                accumulatedTime -= updateInterval;
                return true;
            }
            return false;
        }
    }

    public class OperationRequests
    {
        private OperationResponsePendingManager operationResponsePendingManager;
        private MVNetworkGame networkGame;
        private PhotonPeer peer;
        public string dummyData = "";
        private bool gamepointWelcomeClaimed;

        public OperationRequests(MVNetworkGame networkGame)
        {
            this.networkGame = networkGame;
            peer = networkGame.Peer;
            operationResponsePendingManager = new OperationResponsePendingManager(peer);
        }

        public void UploadData(int id, byte[] uploadData)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.Id, id);
            dictionary.Add((byte)MVParameterKeys.Data, uploadData);
            peer.SendOperation((byte)MVOperationCodes.UploadBytes, dictionary, SendOptions.SendReliable);
        }

        public void TryRemovePendingOperation(MVOperationCodes operationCode)
        {
            operationResponsePendingManager.TryRemovePendingOperation(operationCode);
        }

        public void Syncronize()
        {
            peer.SendOperation((byte)MVOperationCodes.Syncronize, new Dictionary<byte, object>(), SendOptions.SendReliable);
        }

        public void ClaimRewardedAdXP(bool success)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.Bool, success);
            peer.SendOperation((byte)MVOperationCodes.ClaimRewardedAdXP, dictionary, SendOptions.SendReliable);
        }

        public void SyncronizePing()
        {
            peer.SendOperation((byte)MVOperationCodes.SyncronizePing, new Dictionary<byte, object>(), SendOptions.SendReliable);
        }

        public void SetSpawnRoleBody(int avatarCreatorWoId, int avatarBodyDbId)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.WorldObjectID, avatarCreatorWoId);
            dictionary.Add((byte)MVParameterKeys.Id, avatarBodyDbId);
            peer.SendOperation((byte)MVOperationCodes.SetSpawnRoleBody, dictionary, SendOptions.SendReliable);
        }

        public void TogglePreviewTier()
        {
            peer.SendOperation((byte)MVOperationCodes.TogglePreviewTierOperation, new Dictionary<byte, object>(), SendOptions.SendReliable);
        }

        public void IncrementStatRequest(IncrementStatRequestType statRequestType, int value = 0)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.Id, (short)statRequestType);
            if (value != 0)
            {
                dictionary.Add((byte)MVParameterKeys.GameStatValue, value);
            }
            peer.SendOperation((byte)MVOperationCodes.IncrementStatRequest, dictionary, SendOptions.SendReliable);
        }

        public void ClaimPlayingNewGameRewardedGold()
        {
            peer.SendOperation((byte)MVOperationCodes.ClaimPlayingNewGameRewardedGold, new Dictionary<byte, object>(), SendOptions.SendReliable);
        }

        public void GetHighScoreList()
        {
            peer.SendOperation((byte)MVOperationCodes.GetHighScoreList, new Dictionary<byte, object>(), SendOptions.SendReliable);
        }

        public void GetTopHighScoreList()
        {
            peer.SendOperation((byte)MVOperationCodes.GetTopHighScoreList, new Dictionary<byte, object>(), SendOptions.SendReliable);
        }

        public void CustomDevCommands()
        {
            peer.SendOperation((byte)MVOperationCodes.CustomDevCommands, new Dictionary<byte, object>(), SendOptions.SendReliable);
        }

        public void GetAvatarBodies()
        {
            peer.SendOperation((byte)MVOperationCodes.GetAvatarBodies, new Dictionary<byte, object>(), SendOptions.SendReliable);
        }

        public void GetActorsPlanetOwnerships(int profileId)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.ProfileID, profileId);
            peer.SendOperation((byte)MVOperationCodes.GetPlanetOwnerships, dictionary, SendOptions.SendReliable);
        }

        public void GetAllPlanetPermissions(int profileID)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.ProfileID, profileID);
            peer.SendOperation((byte)MVOperationCodes.GetAllPlanetPermissions, dictionary, SendOptions.SendReliable);
        }

        public void CreateSpawnRole(int avatarSpawnerWoId)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.WorldObjectID, avatarSpawnerWoId);
            peer.SendOperation((byte)MVOperationCodes.CreateSpawnRole, dictionary, SendOptions.SendReliable);
        }

        public void ClaimGamePointWelcomeReward()
        {
            if (!gamepointWelcomeClaimed)
            {
                gamepointWelcomeClaimed = true;
                peer.SendOperation((byte)MVOperationCodes.ClaimGamePointWelcomeReward, new Dictionary<byte, object>(), SendOptions.SendReliable);
            }
            else
            {
                Debug.LogError("ClaimGamePointWelcomeReward being called twice on the client side");
            }
        }

        public void AddObjectLink(ObjectLink link)
        {
            LogicObjectManager.ValidateObjectLinkStatus validateObjectLinkStatus = global::LogicObjectManager.ValidateObjectLink(link, MVGameControllerBase.WOCM, out var reportSeverity);
            if (validateObjectLinkStatus != global::LogicObjectManager.ValidateObjectLinkStatus.Ok)
            {
                if (reportSeverity == global::LogicObjectManager.ReportSeverity.Error)
                {
                    Debug.LogError("Link invalid and rejected. Reason: " + validateObjectLinkStatus);
                }
                if (reportSeverity == global::LogicObjectManager.ReportSeverity.Info || reportSeverity == global::LogicObjectManager.ReportSeverity.Warning)
                {
                    Debug.LogWarning("Link invalid and rejected. Reason: " + validateObjectLinkStatus);
                }
            }
            else
            {
                Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
                dictionary.Add((byte)MVParameterKeys.LinkFromID, link.objectConnectorWOID);
                dictionary.Add((byte)MVParameterKeys.LinkToID, link.objectWOID);
                peer.SendOperation((byte)MVOperationCodes.AddObjectLink, dictionary, SendOptions.SendReliable);
            }
        }

        public void PublishPlanet(Action<string> errorHandler)
        {
            string key;
            if (!networkGame.LocalPlayer.PlanetPermissions.Contains(PlanetPermissionType.CanPublish))
            {
                key = "You are not authorized to publish this game";
            }
            else if (MVGameControllerBase.Game == null || MVGameControllerBase.JoinState != MVJoinState.Playing || (MVGameControllerBase.GameSessionData.gameMode != MVGameMode.Edit && MVGameControllerBase.GameSessionData.gameMode != MVGameMode.SpaceEdit))
            {
                key = "Error publishing game, try again in a few moments.";
            }
            else if (operationResponsePendingManager.IsOperationPending(MVOperationCodes.PublishPlanet))
            {
                Debug.LogWarning("Publish planet operation is pending. Aborting publish");
                key = "You are already publishing planet, please wait.";
            }
            else if (networkGame.LocalPlayer.Level < networkGame.PublishLevel)
            {
                key = "You can not publish game before reaching level: " + networkGame.PublishLevel;
            }
            else if (networkGame.isPublished)
            {
                PublishPlanet(newImagePending: false, errorHandler);
                return;
            }
            else if (!GenerateTextureData.IsCreatingScreenShot)
            {
                if (PublishPlanet(newImagePending: false, errorHandler))
                {
                    NotificationController.PushNoticationInstruction(TM._("Remember that you need to play in the browser to update your game's image!"));
                }
                return;
            }
            else
            {
                Debug.LogWarning("Texture is already being generated. Aborting publish");
                key = "You are already publishing planet, please wait.";
            }
            errorHandler?.Invoke(TM._(key));
        }

        private bool PublishPlanet(bool newImagePending, Action<string> errorHandler)
        {
            if (newImagePending && !MVGameControllerBase.MaterialLoader.CheckAtlasIntegrity())
            {
                errorHandler?.Invoke(TM._("An error occurred creating the games screenshot, please try again"));
                return false;
            }
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.UploadPlanetTextureData, newImagePending);
            return operationResponsePendingManager.AddOperationCodeToPending(MVOperationCodes.PublishPlanet, dictionary);
        }

        public void UploadGameScreenShot()
        {
            if (!MVGameControllerBase.Game.LocalPlayer.PlanetPermissions.Contains(PlanetPermissionType.CanEditPhoto))
            {
                Debug.LogWarning("No screen shot when no photo edit permission");
            }
            else if (GenerateTextureData.IsCreatingScreenShot)
            {
                Debug.LogWarning("Texture is already being generated. Aborting UploadGameScreenShot");
            }
            else
            {
                GeneratePlanetScreenShot(HandleUploadScreenShotData);
            }
        }

        private void HandleUploadScreenShotData(byte[] screenshot)
        {
            DataUploadManager.UploadData(screenshot, () =>
            {
                UploadScreenshot(ImageType.Planet);
            });
        }

        public bool IsOperationPending(MVOperationCodes operationCode)
        {
            return operationResponsePendingManager.IsOperationPending(operationCode);
        }

        public void RequestAcceptFriendShip(int friendID)
        {
            StatHatWrapper.Count("Friend.RequestAccepted", 1);
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.FriendID, friendID);
            peer.SendOperation((byte)MVOperationCodes.RequestAcceptFriendship, dictionary, SendOptions.SendReliable);
        }

        public void ResetPlayerPlanetData()
        {
            peer.SendOperation((byte)MVOperationCodes.ResetPlayerPlanetData, new Dictionary<byte, object>(), SendOptions.SendReliable);
        }

        public void RequestRejectFriendShip(int friendID)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.FriendID, friendID);
            peer.SendOperation((byte)MVOperationCodes.RequestRejectFriendship, dictionary, SendOptions.SendReliable);
        }

        public void StartSessionTime()
        {
            Dictionary<byte, object> operationParameters = new Dictionary<byte, object>();
            peer.SendOperation((byte)MVOperationCodes.StartSessionTime, operationParameters, SendOptions.SendReliable);
        }

        public void RequestWoUniquePrototype(int woId)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.WorldObjectID, woId);
            peer.SendOperation((byte)MVOperationCodes.RequestWoUniquePrototype, dictionary, SendOptions.SendReliable);
        }

        public void Handshake()
        {
            networkGame.ConnState = MVConnState.Joining;
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            peer.SendOperation((byte)MVOperationCodes.Handshake, dictionary, SendOptions.SendReliable);
        }

        public void JoinGame(string encrypt)
        {
            JoinSessionFlags joinSessionFlags = JoinSessionFlags.None;
            if (PlayerPrefsManager.IsFirstTimeSession)
            {
                joinSessionFlags |= JoinSessionFlags.IsFirstTimeSession;
            }
            if (PlayerPrefsManager.IsReturningPlayer)
            {
                joinSessionFlags |= JoinSessionFlags.IsReturning;
            }
            if (PlayerPrefsManager.IsReturningAsSignedUp)
            {
                joinSessionFlags |= JoinSessionFlags.IsReturningAsSignedUp;
            }
            if (!MVGameControllerBase.GameSessionData.embedded)
            {
                joinSessionFlags |= JoinSessionFlags.IsOnSite;
            }
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.PlanetID, MVGameControllerBase.GameSessionData.planetID);
            dictionary.Add((byte)MVParameterKeys.GameMode, MVGameControllerBase.GameSessionData.gameMode);
            dictionary.Add((byte)MVParameterKeys.RegionCode, MVGameControllerBase.GameSessionData.language);
            dictionary.Add((byte)MVParameterKeys.ProfileToken, MVGameControllerBase.GameSessionData.token);
            dictionary.Add((byte)MVParameterKeys.PlayerSessionID, MVGameControllerBase.GameSessionData.sessionToken);
            dictionary.Add((byte)MVParameterKeys.NewGameId, MVGameControllerBase.GameSessionData.newPlanetName);
            dictionary.Add((byte)MVParameterKeys.ClientBuildTarget, MVGameControllerBase.BuildTarget);
            dictionary.Add((byte)MVParameterKeys.Count, MVGameControllerBase.ReAuthTries);
            dictionary.Add((byte)MVParameterKeys.Version, GameBuildSettings.VersionString);
            dictionary.Add((byte)MVParameterKeys.MetaData, (int)joinSessionFlags);
            List<FileData> cRCData = DllProtector.GetCRCData();
            for (int i = 0; i < cRCData.Count; i++)
            {
                if (cRCData[i].NameAsString() != "SkyNet")
                {
                    break;
                }
                Debug.Log(cRCData[i]);
            }
            dictionary.Add((byte)MVParameterKeys.ClientVerificationData, JsonConvert.SerializeObject(cRCData));
            dictionary.Add((byte)MVParameterKeys.Password, encrypt);
            peer.SendOperation((byte)MVOperationCodes.Join, dictionary, SendOptions.SendReliable);
        }

        public bool AddLink(Link link)
        {
            LogicObjectManager.ValidateLinkStatus validateLinkStatus = global::LogicObjectManager.ValidateLink(link.outputWOID, link.inputWOID, MVGameControllerBase.WOCM, validateLoops: true, out var reportSeverity);
            switch (validateLinkStatus)
            {
            case global::LogicObjectManager.ValidateLinkStatus.LoopDetected:
                Debug.LogWarning("Link invalid and rejected. Reason: " + validateLinkStatus);
                return false;
            default:
                if (reportSeverity == global::LogicObjectManager.ReportSeverity.Error)
                {
                    Debug.LogError("Link invalid and rejected. Reason: " + validateLinkStatus);
                }
                if (reportSeverity == global::LogicObjectManager.ReportSeverity.Info || reportSeverity == global::LogicObjectManager.ReportSeverity.Warning)
                {
                    Debug.LogWarning("Link invalid and rejected. Reason: " + validateLinkStatus);
                }
                return false;
            case global::LogicObjectManager.ValidateLinkStatus.Ok:
            {
                Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
                dictionary.Add((byte)MVParameterKeys.LinkFromID, link.outputWOID);
                dictionary.Add((byte)MVParameterKeys.LinkToID, link.inputWOID);
                peer.SendOperation((byte)MVOperationCodes.AddLink, dictionary, SendOptions.SendReliable);
                return true;
            }
            }
        }

        public void UpdateWorldObject(int id, Vector3 position, byte[] rotation, TransformPackageType packageType)
        {
            if (MVGameControllerBase.JoinState == MVJoinState.Playing)
            {
                Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
                dictionary.Add((byte)MVParameterKeys.WorldObjectID, id);
                dictionary.Add((byte)MVParameterKeys.Timestamp, networkGame.ServerTimeInMilliSeconds);
                TransformHelper.SetPosition(position, dictionary);
                dictionary.Add((byte)MVParameterKeys.ByteRotation, rotation);
                dictionary.Add((byte)MVParameterKeys.TransformPackageType, (byte)packageType);
                bool reliability = TransformPackageType.Stop == packageType;
                SendOptions sendOptions = new SendOptions
                {
                    Reliability = reliability
                };
                peer.SendOperation((byte)MVOperationCodes.UpdateWorldObject, dictionary, sendOptions);
            }
        }

        public void UpdateLineOfFire(int worldObjectIDPickupOwner, Vector3 camDir, Vector3 camOrigin)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.WorldObjectID, worldObjectIDPickupOwner);
            dictionary.Add((byte)MVParameterKeys.CamOriginX, camOrigin.x);
            dictionary.Add((byte)MVParameterKeys.CamOriginY, camOrigin.y);
            dictionary.Add((byte)MVParameterKeys.CamOriginZ, camOrigin.z);
            dictionary.Add((byte)MVParameterKeys.CamDirX, camDir.x);
            dictionary.Add((byte)MVParameterKeys.CamDirY, camDir.y);
            dictionary.Add((byte)MVParameterKeys.CamDirZ, camDir.z);
            peer.SendOperation((byte)MVOperationCodes.UpdateLineOfFire, dictionary, SendOptions.SendUnreliable);
        }

        public void TransferWorldObjectsToGroup(int groupId, int[] worldObjects)
        {
            if (worldObjects.Contains(groupId))
            {
                Debug.LogError("Trying to transfer WO " + groupId + " to itself !");
                return;
            }
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.WorldObjectID, groupId);
            dictionary.Add((byte)MVParameterKeys.WorldObjectIDs, worldObjects);
            peer.SendOperation((byte)MVOperationCodes.TransferWorldObjectsToGroup, dictionary, SendOptions.SendReliable);
        }

        public void TransferOwnership(int worldObjectID, int ownerActorNr, Transform t)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.WorldObjectID, worldObjectID);
            dictionary.Add((byte)MVParameterKeys.OwnerActorNr, ownerActorNr);
            if (t == null)
            {
                dictionary.Add((byte)MVParameterKeys.FinalizeTransform, false);
            }
            else
            {
                dictionary.Add((byte)MVParameterKeys.FinalizeTransform, true);
                TransformHelper.SetPosition(t.localPosition, dictionary);
                TransformHelper.SetRotation(t.localRotation, dictionary);
            }
            peer.SendOperation((byte)MVOperationCodes.TransferOwnership, dictionary, SendOptions.SendReliable);
        }

        public void PostGameMsg(MVGameMsgType gameMsgType, Dictionary<object, object> gameMsgData)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.GameMsgType, (int)gameMsgType);
            dictionary.Add((byte)MVParameterKeys.Message, gameMsgData);
            peer.SendOperation((byte)MVOperationCodes.PostGameMsg, dictionary, SendOptions.SendReliable);
        }

        public void PostChatMsg(Dictionary<object, object> gameMsgData, MVGameMsgType chatMsgType)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.GameMsgType, (int)chatMsgType);
            dictionary.Add((byte)MVParameterKeys.Message, gameMsgData);
            peer.SendOperation((byte)MVOperationCodes.PostChatMsg, dictionary, SendOptions.SendReliable);
        }

        public void PostNotificationOperation(NotificationType type, Dictionary<object, object> notificationData)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.NotificationType, type);
            dictionary.Add((byte)MVParameterKeys.NotificationData, notificationData);
            Dictionary<byte, object> operationParameters = dictionary;
            peer.SendOperation((byte)MVOperationCodes.Notification, operationParameters, SendOptions.SendReliable);
        }

        public void LockHierarchy(int worldObjectID, bool lockHierarchy)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.WorldObjectID, worldObjectID);
            dictionary.Add((byte)MVParameterKeys.Lock, lockHierarchy);
            peer.SendOperation((byte)MVOperationCodes.LockHierarchy, dictionary, SendOptions.SendReliable);
        }

        public void UpdateWorldObjectDataPartial(int worldObjectID, string keyPath, object value)
        {
            string[] array = keyPath.Split(new char[1] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
            if (array.Length == 0)
            {
                Debug.LogError("Trying to update WO with an empty path key");
            }
            Dictionary<object, object> dictionary = new Dictionary<object, object>();
            dictionary.Add(array[array.Length - 1], value);
            int num = array.Length - 2;
            while (0 <= num)
            {
                Dictionary<object, object> dictionary2 = new Dictionary<object, object>();
                dictionary2[array[num]] = dictionary;
                dictionary = dictionary2;
                num--;
            }
            Dictionary<byte, object> dictionary3 = new Dictionary<byte, object>();
            dictionary3.Add((byte)MVParameterKeys.WorldObjectID, worldObjectID);
            dictionary3.Add((byte)MVParameterKeys.WorldObjectData, dictionary);
            peer.SendOperation((byte)MVOperationCodes.UpdateWorldObjectDataPartial, dictionary3, SendOptions.SendReliable);
        }

        public void UpdateWorldObjectDataPartial(int worldObjectID, Dictionary<object, object> woData)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.WorldObjectID, worldObjectID);
            dictionary.Add((byte)MVParameterKeys.WorldObjectData, woData);
            peer.SendOperation((byte)MVOperationCodes.UpdateWorldObjectDataPartial, dictionary, SendOptions.SendReliable);
        }

        public void RemoveWorldObjectDataPartial(int worldObjectID, string keyPath)
        {
            string[] array = keyPath.Split(new char[1] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
            if (array.Length == 0)
            {
                Debug.LogError("Trying to remoe WO data with an empty path key");
            }
            Dictionary<object, object> dictionary = new Dictionary<object, object>();
            Dictionary<object, object> dictionary2 = dictionary;
            for (int i = 0; i < array.Length; i++)
            {
                if (i < array.Length - 1)
                {
                    Dictionary<object, object> dictionary3 = new Dictionary<object, object>();
                    dictionary2[array[i]] = dictionary3;
                    dictionary2 = dictionary3;
                }
                else
                {
                    dictionary2[array[i]] = string.Empty;
                }
            }
            Dictionary<byte, object> dictionary4 = new Dictionary<byte, object>();
            dictionary4.Add((byte)MVParameterKeys.WorldObjectID, worldObjectID);
            dictionary4.Add((byte)MVParameterKeys.WorldObjectDataToRemove, dictionary);
            peer.SendOperation((byte)MVOperationCodes.RemoveWorldObjectDataPartial, dictionary4, SendOptions.SendReliable);
        }

        public void RemoveWorldObjectDataPartial(int worldObjectID, Dictionary<object, object> woDataToRemove)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.WorldObjectID, worldObjectID);
            dictionary.Add((byte)MVParameterKeys.WorldObjectDataToRemove, woDataToRemove);
            peer.SendOperation((byte)MVOperationCodes.RemoveWorldObjectDataPartial, dictionary, SendOptions.SendReliable);
        }

        public void WorldObjectRPC(int worldObjectID, Dictionary<object, object> dataPackage)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.WorldObjectID, worldObjectID);
            dictionary.Add((byte)MVParameterKeys.WorldObjectRPCData, dataPackage);
            peer.SendOperation((byte)MVOperationCodes.WorldObjectRPCOperation, dictionary, SendOptions.SendReliable);
        }

        public void UpdateWorldObjectRunTimeData(int worldObjectID, Dictionary<object, object> worldObjectRunTimeData)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.WorldObjectID, worldObjectID);
            dictionary.Add((byte)MVParameterKeys.WorldObjectRunTimeData, worldObjectRunTimeData);
            peer.SendOperation((byte)MVOperationCodes.UpdateWorldObjectRunTimeData, dictionary, SendOptions.SendReliable);
        }

        public void RegisterWorldObject(WorldObjectType type, int groupId, Dictionary<object, object> woData, Vector3 position, Quaternion rotation, Vector3 scale, bool localOwner, bool transferOwnershipToServerOnLeave)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.WorldObjectType, type);
            dictionary.Add((byte)MVParameterKeys.WorldObjectGroupID, groupId);
            dictionary.Add((byte)MVParameterKeys.WorldObjectData, woData);
            dictionary.Add((byte)MVParameterKeys.OwnerActorNr, localOwner ? networkGame.LocalPlayer.ActorNr : 0);
            dictionary.Add((byte)MVParameterKeys.TransferOwnershipToServerOnLeave, transferOwnershipToServerOnLeave);
            TransformHelper.SetPosition(position, dictionary);
            TransformHelper.SetRotation(rotation, dictionary);
            TransformHelper.SetScale(scale, dictionary);
            peer.SendOperation((byte)MVOperationCodes.RegisterWorldObject, dictionary, SendOptions.SendReliable);
        }

        public void RequestBuiltInItem(BuiltInItem builtInItem, int groupId, Dictionary<object, object> customData, Vector3 position, Quaternion rotation, Vector3 scale, bool localOwner, bool transferOwnershipToServerOnLeave)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.BuiltInType, builtInItem);
            dictionary.Add((byte)MVParameterKeys.WorldObjectGroupID, groupId);
            dictionary.Add((byte)MVParameterKeys.Data, customData);
            dictionary.Add((byte)MVParameterKeys.OwnerActorNr, localOwner ? networkGame.LocalPlayer.ActorNr : 0);
            dictionary.Add((byte)MVParameterKeys.TransferOwnershipToServerOnLeave, transferOwnershipToServerOnLeave);
            TransformHelper.SetPosition(position, dictionary);
            TransformHelper.SetRotation(rotation, dictionary);
            TransformHelper.SetScale(scale, dictionary);
            peer.SendOperation((byte)MVOperationCodes.RequestBuiltInItem, dictionary, SendOptions.SendReliable);
        }

        public void AddItemToWorld(int itemId, int groupId, Vector3 position, Quaternion rotation, bool localOwner, bool transferOwnershipToServerOnLeave, bool isPreviewItem)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.ItemID, itemId);
            dictionary.Add((byte)MVParameterKeys.WorldObjectGroupID, groupId);
            dictionary.Add((byte)MVParameterKeys.OwnerActorNr, localOwner ? networkGame.LocalPlayer.ActorNr : 0);
            dictionary.Add((byte)MVParameterKeys.TransferOwnershipToServerOnLeave, transferOwnershipToServerOnLeave);
            TransformHelper.SetPosition(position, dictionary);
            TransformHelper.SetRotation(rotation, dictionary);
            dictionary.Add((byte)MVParameterKeys.IsPreviewItem, isPreviewItem);
            peer.SendOperation((byte)MVOperationCodes.AddItemToWorld, dictionary, SendOptions.SendReliable);
        }

        public void CloneWorldObjectTree(MVWorldObjectClient root, bool localOwner, bool setAsPreviewItem, bool cloneToRootGroup)
        {
            Dictionary<byte, object> operationParameters = CreateBasicCloneData(root, localOwner, setAsPreviewItem, cloneToRootGroup);
            peer.SendOperation((byte)MVOperationCodes.CloneWorldObjectTree, operationParameters, SendOptions.SendReliable);
        }

        public void CloneWorldObjectTreeWithPosition(MVWorldObjectClient root, Vector3 position, Quaternion rotation, bool localOwner, bool setAsPreviewItem, bool cloneToRootGroup, bool isTempObject)
        {
            Dictionary<byte, object> operationParameters = CreateWithPositionCloneData(root, position, rotation, localOwner, setAsPreviewItem, cloneToRootGroup, isTempObject);
            peer.SendOperation((byte)MVOperationCodes.CloneWorldObjectTreeWithPosition, operationParameters, SendOptions.SendReliable);
        }

        public void CloneTempWorldObjectWithOriginalReference(MVWorldObjectClient root, Vector3 position, Quaternion rotation)
        {
            Dictionary<byte, object> operationParameters = CreateWithPositionCloneData(root, position, rotation, localOwner: true, setAsPreviewItem: false, cloneToRootGroup: true, isTempObject: true);
            peer.SendOperation((byte)MVOperationCodes.CloneTempWorldObjectWithOriginalReference, operationParameters, SendOptions.SendReliable);
        }

        private Dictionary<byte, object> CreateBasicCloneData(MVWorldObjectClient root, bool localOwner, bool setAsPreviewItem, bool cloneToRootGroup)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.WorldObjectID, root.Id);
            dictionary.Add((byte)MVParameterKeys.OwnerActorNr, localOwner ? networkGame.LocalPlayer.ActorNr : 0);
            dictionary.Add((byte)MVParameterKeys.CloneToRootGroup, cloneToRootGroup);
            dictionary.Add((byte)MVParameterKeys.SetAsPreviewItem, setAsPreviewItem);
            return dictionary;
        }

        private Dictionary<byte, object> CreateWithPositionCloneData(MVWorldObjectClient root, Vector3 position, Quaternion rotation, bool localOwner, bool setAsPreviewItem, bool cloneToRootGroup, bool isTempObject)
        {
            Dictionary<byte, object> dictionary = CreateBasicCloneData(root, localOwner, setAsPreviewItem, cloneToRootGroup);
            dictionary.Add((byte)MVParameterKeys.IsTempObject, isTempObject);
            TransformHelper.SetPosition(position, dictionary);
            TransformHelper.SetRotation(rotation, dictionary);
            return dictionary;
        }

        public void AddPlanetToPlanet(int planetId, int subtreeId)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.PlanetID, planetId);
            dictionary.Add((byte)MVParameterKeys.WorldObjectID, subtreeId);
            peer.SendOperation((byte)MVOperationCodes.AddPlanetToPlanet, dictionary, SendOptions.SendReliable);
        }

        public void UnregisterWorldObject(int worldObjectID)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.WorldObjectID, worldObjectID);
            peer.SendOperation((byte)MVOperationCodes.UnregisterWorldObject, dictionary, SendOptions.SendReliable);
        }

        public void LocalPlayerLevelChanged(int level)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.Level, level);
            peer.SendOperation((byte)MVOperationCodes.LevelChanged, dictionary, SendOptions.SendReliable);
        }

        public void JoinNotification()
        {
            if (!MVGameControllerBase.Game.LocalPlayer.IsTourist)
            {
                Dictionary<object, object> dictionary = new Dictionary<object, object>();
                dictionary.Add((byte)9, MVGameControllerBase.Game.LocalPlayer.ActorNr);
                dictionary.Add((byte)12, MVGameControllerBase.Game.LocalPlayer.RegionCode);
                Dictionary<object, object> value = dictionary;
                Dictionary<byte, object> dictionary2 = new Dictionary<byte, object>();
                dictionary2.Add((byte)MVParameterKeys.NotificationType, NotificationType.PlayerJoined);
                dictionary2.Add((byte)MVParameterKeys.NotificationData, value);
                Dictionary<byte, object> operationParameters = dictionary2;
                peer.SendOperation((byte)MVOperationCodes.Notification, operationParameters, SendOptions.SendReliable);
                if (MVGameControllerBase.Game.LocalPlayer.SubscriptionRules.HasBenefit(SubscriptionBenefit.XPBoost))
                {
                    dictionary2 = new Dictionary<byte, object>();
                    dictionary2.Add((byte)MVParameterKeys.NotificationType, NotificationType.SubscriberJoined);
                    dictionary2.Add((byte)MVParameterKeys.NotificationData, value);
                    Dictionary<byte, object> operationParameters2 = dictionary2;
                    peer.SendOperation((byte)MVOperationCodes.Notification, operationParameters2, SendOptions.SendReliable);
                }
            }
        }

        public void Ban(CheatType cheatType)
        {
            if (ScriptHooks.Flag("antiban"))
            {
                return;
            }
            if (!MVGameControllerBase.IsTouristSession)
            {
                Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
                dictionary.Add((byte)MVParameterKeys.CheatType, (byte)cheatType);
                peer.SendOperation((byte)MVOperationCodes.Ban, dictionary, SendOptions.SendReliable);
                peer.SendOutgoingCommands();
            }
        }

        public void AutoRegisterLocalPrototype(int woId, int worldInventoryID)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.WorldInventoryID, worldInventoryID);
            dictionary.Add((byte)MVParameterKeys.WorldObjectID, woId);
            peer.SendOperation((byte)MVOperationCodes.RequestWoUniquePrototype, dictionary, SendOptions.SendReliable);
        }

        public void UpdatePrototype(int worldInventoryID, byte[] prototypeData)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.WorldInventoryID, worldInventoryID);
            dictionary.Add((byte)MVParameterKeys.WorldInventoryData, prototypeData);
            peer.SendOperation((byte)MVOperationCodes.UpdatePrototype, dictionary, SendOptions.SendReliable);
        }

        public void UpdatePrototypeScale(int worldInventoryID, float scale)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.WorldInventoryID, worldInventoryID);
            dictionary.Add((byte)MVParameterKeys.Scale, scale);
            peer.SendOperation((byte)MVOperationCodes.UpdatePrototypeScale, dictionary, SendOptions.SendReliable);
        }

        public void AddWorldObjectToInventory(int worldObjectID)
        {
            if (MVGameControllerBase.MaterialLoader.CheckAtlasIntegrity())
            {
                Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
                dictionary.Add((byte)MVParameterKeys.WorldObjectID, worldObjectID);
                peer.SendOperation((byte)MVOperationCodes.AddWorldObjectToInventory, dictionary, SendOptions.SendReliable);
            }
        }

        public void RemoveItemFromInventory(int itemID)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.ItemID, itemID);
            peer.SendOperation((byte)MVOperationCodes.RemoveItemFromInventory, dictionary, SendOptions.SendReliable);
        }

        public void UpdateInventorySlots(Dictionary<object, object> itemIdToSlotIndexTable)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.ItemIDToSlotIndexTable, itemIdToSlotIndexTable);
            peer.SendOperation((byte)MVOperationCodes.UpdateInventorySlots, dictionary, SendOptions.SendReliable);
        }

        public void SendClientLog(string logString, string stackTrace, LogType type, Dictionary<string, object> extraSentryData, Dictionary<string, string> tags)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.LogString, logString);
            dictionary.Add((byte)MVParameterKeys.StackTrace, stackTrace);
            dictionary.Add((byte)MVParameterKeys.LogType, (byte)type);
            dictionary.Add((byte)MVParameterKeys.ExtraSentryData, extraSentryData);
            dictionary.Add((byte)MVParameterKeys.ClientSentryTags, tags);
            peer.SendOperation((byte)MVOperationCodes.ClientLog, dictionary, SendOptions.SendReliable);
            peer.SendOutgoingCommands();
        }

        public void ReportCaptureFlag(int woid)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.Id, woid);
            peer.SendOperation((byte)MVOperationCodes.ReportCaptureFlag, dictionary, SendOptions.SendReliable);
        }

        public void ReportReachedTimeAttackFlag(int captureTime, int woid)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.Timestamp, captureTime);
            dictionary.Add((byte)MVParameterKeys.Id, woid);
            peer.SendOperation((byte)MVOperationCodes.ReportReachedTimeAttackFlag, dictionary, SendOptions.SendReliable);
        }

        public void ResetLogicChunk(int worldObjectID)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.WorldObjectID, worldObjectID);
            peer.SendOperation((byte)MVOperationCodes.ResetLogicChunk, dictionary, SendOptions.SendReliable);
        }

        public bool RequestFriendShipByID(int id, ref string errorText)
        {
            StatHatWrapper.Count("Friend.RequestSent", 1);
            if (id != networkGame.LocalPlayer.ProfileID)
            {
                Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
                dictionary.Add((byte)MVParameterKeys.FriendProfileID, id);
                peer.SendOperation((byte)MVOperationCodes.RequestFriendshipByProfileID, dictionary, SendOptions.SendReliable);
                return true;
            }
            errorText = TM._("Can't request friendship from yourself!");
            return false;
        }

        public void RequestMarketPlaceItem(int itemID)
        {
            Debug.Log("MVOperationCodes.GetMarketPlaceItem");
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.ItemID, itemID);
            peer.SendOperation((byte)MVOperationCodes.GetMarketPlaceItem, dictionary, SendOptions.SendReliable);
        }

        public void RequestAddItemToMarketPlace(int itemID, string itemName, string itemDescription)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.ItemID, itemID);
            dictionary.Add((byte)MVParameterKeys.ItemName, itemName);
            dictionary.Add((byte)MVParameterKeys.ItemDescription, itemDescription);
            peer.SendOperation((byte)MVOperationCodes.AddItemToMarketPlace, dictionary, SendOptions.SendReliable);
        }

        public void RequestRemoveItemFromMarketPlace(int itemID)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.ItemID, itemID);
            peer.SendOperation((byte)MVOperationCodes.RemoveItemFromMarketPlace, dictionary, SendOptions.SendReliable);
        }

        public void RequestLargeDBQuery(MVOperationCodes operationCode, DBQuery query, Dictionary<object, object> inData, int numRowsPerReturn)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.DBQuery, (byte)query);
            dictionary.Add((byte)MVParameterKeys.DBQueryInData, inData);
            dictionary.Add((byte)MVParameterKeys.NumRowsPerReturn, numRowsPerReturn);
            peer.SendOperation((byte)operationCode, dictionary, SendOptions.SendReliable);
        }

        public void RequestResetTerrain()
        {
            Dictionary<byte, object> operationParameters = new Dictionary<byte, object>();
            peer.SendOperation((byte)MVOperationCodes.ResetTerrain, operationParameters, SendOptions.SendReliable);
        }

        public void SendRuntimeEventOperation(RuntimeEvent runtimeEvent)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.Data, runtimeEvent.Data);
            peer.SendOperation((byte)MVOperationCodes.RuntimeEvent, dictionary, SendOptions.SendReliable);
        }

        public void SetTeam(MVTeam team)
        {
            if (MVGameControllerBase.Game.TeamManager.IsTeamActive(team))
            {
                Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
                dictionary.Add((byte)MVParameterKeys.TeamID, (int)team);
                peer.SendOperation((byte)MVOperationCodes.SetTeam, dictionary, SendOptions.SendReliable);
            }
        }

        public void AttachWorldObjectToSeat(int seatOwnerWoID, int worldObjectID, VehicleSeatBase seatBase)
        {
            Dictionary<byte, object> attachWorldObjectToSeatData = networkGame.GetAttachWorldObjectToSeatData(seatBase);
            Dictionary<object, object> dictionary = new Dictionary<object, object>();
            dictionary.Add((byte)4, seatOwnerWoID);
            dictionary.Add((byte)0, worldObjectID);
            attachWorldObjectToSeatData.Add((byte)MVParameterKeys.WorldObjectIDs, dictionary);
            peer.SendOperation((byte)MVOperationCodes.AttachWorldObjectToSeat, attachWorldObjectToSeatData, SendOptions.SendReliable);
        }

        public void AddAvatarToAvatarShopInventory(int worldObjectId, string name)
        {
            if (MVGameControllerBase.MaterialLoader.CheckAtlasIntegrity())
            {
                Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
                dictionary.Add((byte)MVParameterKeys.WorldObjectID, worldObjectId);
                dictionary.Add((byte)MVParameterKeys.AvatarName, name);
                peer.SendOperation((byte)MVOperationCodes.AddAvatarToAvatarShopInventory, dictionary, SendOptions.SendReliable);
            }
        }

        public void DeleteAvatarFromShopInventory(int worldObjectId)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.WorldObjectID, worldObjectId);
            peer.SendOperation((byte)MVOperationCodes.DeleteAvatarFromShopInventory, dictionary, SendOptions.SendReliable);
        }

        public void SpawnVehicleWithDriver(int worldObjectSpawnerVehicleID, int worldObjectID, VehicleSeatBase seatBase)
        {
            Dictionary<byte, object> attachWorldObjectToSeatData = networkGame.GetAttachWorldObjectToSeatData(seatBase);
            Dictionary<object, object> dictionary = new Dictionary<object, object>();
            dictionary.Add((byte)1, worldObjectSpawnerVehicleID);
            dictionary.Add((byte)0, worldObjectID);
            attachWorldObjectToSeatData.Add((byte)MVParameterKeys.WorldObjectIDs, dictionary);
            peer.SendOperation((byte)MVOperationCodes.SpawnVehicleWithDriver, attachWorldObjectToSeatData, SendOptions.SendReliable);
        }

        public void VehicleEnergyUse(int worldObjectSpawnerVehicleEnergyID, int worldObjectID)
        {
            Dictionary<object, object> dictionary2 = new Dictionary<object, object>();
            dictionary2.Add((byte)1, worldObjectSpawnerVehicleEnergyID);
            dictionary2.Add((byte)0, worldObjectID);
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.WorldObjectIDs, dictionary2);
            peer.SendOperation((byte)MVOperationCodes.VehicleEnergyUse, dictionary, SendOptions.SendReliable);
        }

        public void DetachWorldObjectFromVehicle(int worldObjectID)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.WorldObjectID, worldObjectID);
            peer.SendOperation((byte)MVOperationCodes.DetachWorldObjectFromVehicle, dictionary, SendOptions.SendReliable);
        }

        public void SetAvatarAccessorySlot(int avatarBodyWoID, int streamingAssetId, float offset, float scale)
        {
            Debug.Log("Set accessory slot");
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary[(byte)MVParameterKeys.AvatarID] = avatarBodyWoID;
            dictionary[(byte)MVParameterKeys.StreamingAssetID] = streamingAssetId;
            dictionary[(byte)MVParameterKeys.AvatarAccessoryOffset] = offset;
            dictionary[(byte)MVParameterKeys.Scale] = scale;
            peer.SendOperation((byte)MVOperationCodes.SetAvatarAccessorySlot, dictionary, SendOptions.SendReliable);
        }

        public void UnEquipAccessory(int avatarBodyWoID, AccessorySlotType accessorySlotType)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary[(byte)MVParameterKeys.AvatarID] = avatarBodyWoID;
            dictionary[(byte)MVParameterKeys.Id] = (int)accessorySlotType;
            peer.SendOperation((byte)MVOperationCodes.UnEquipAccessory, dictionary, SendOptions.SendReliable);
        }

        public void ResetAvatar(int AvatarID)
        {
            Debug.Log("Reset ActiveAvatar  called");
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.AvatarID, AvatarID);
            peer.SendOperation((byte)MVOperationCodes.ResetAvatar, dictionary, SendOptions.SendReliable);
        }

        public void SetActiveAvatar(int AvatarID)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.AvatarID, AvatarID);
            peer.SendOperation((byte)MVOperationCodes.SetActiveAvatar, dictionary, SendOptions.SendReliable);
        }

        public void UpdateAvatarAccessoryOffset(int bodyWoID, AccessorySlotType slot, float offset)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary[(byte)MVParameterKeys.AvatarID] = bodyWoID;
            dictionary[(byte)MVParameterKeys.AvatarAccessorySlot] = (int)slot;
            dictionary[(byte)MVParameterKeys.AvatarAccessoryOffset] = offset;
            peer.SendOperation((byte)MVOperationCodes.UpdateAvatarAccessoryOffset, dictionary, SendOptions.SendReliable);
        }

        public void UpdateAvatarAccessoryScale(int bodyWoID, AccessorySlotType slot, float scale)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary[(byte)MVParameterKeys.AvatarID] = bodyWoID;
            dictionary[(byte)MVParameterKeys.AvatarAccessorySlot] = (int)slot;
            dictionary[(byte)MVParameterKeys.Scale] = scale;
            peer.SendOperation((byte)MVOperationCodes.UpdateAvatarAccessoryScale, dictionary, SendOptions.SendReliable);
        }

        public void PurchaseSwitchTheme(int themeId, Dictionary<object, object> themeSettingsData)
        {
            Dictionary<object, object> dictionary = new Dictionary<object, object>();
            dictionary.Add((byte)MVParameterKeys.Id, themeId);
            dictionary.Add((byte)MVParameterKeys.MetaData, themeSettingsData);
            PurchaseProduct(MVProductType.Theme, dictionary);
        }

        public void UnlockMaterial(int materialID)
        {
            Dictionary<object, object> dictionary = new Dictionary<object, object>();
            dictionary.Add((byte)MVParameterKeys.MaterialID, materialID);
            PurchaseProduct(MVProductType.MaterialUnlock, dictionary);
        }

        public void UnlockClientShopInventoryItem(int itemId)
        {
            Debug.Log("Purchase item with id: " + itemId);
            Dictionary<object, object> dictionary = new Dictionary<object, object>();
            dictionary.Add((byte)DBQueryKeys.ItemID, itemId);
            PurchaseProduct(MVProductType.Item, dictionary);
        }

        public void PurchaseAvatar(int avatarId)
        {
            Dictionary<object, object> dictionary = new Dictionary<object, object>();
            dictionary.Add((byte)MVParameterKeys.AvatarID, avatarId);
            PurchaseProduct(MVProductType.Avatar, dictionary);
        }

        public void RemoveLink(int linkID)
        {
            if (!networkGame.worldNetwork.LinksContains(linkID))
            {
                Debug.LogWarning("RemoveLink: Link not found");
                return;
            }
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.LinkID, linkID);
            peer.SendOperation((byte)MVOperationCodes.RemoveLink, dictionary, SendOptions.SendReliable);
        }

        public void RemoveObjectLink(int objectLinkID)
        {
            if (!networkGame.worldNetwork.ObjectLinksContains(objectLinkID))
            {
                Debug.LogWarning("RemoveObjectLink: ObjectLink not found");
                return;
            }
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.LinkID, objectLinkID);
            peer.SendOperation((byte)MVOperationCodes.RemoveObjectLink, dictionary, SendOptions.SendReliable);
        }

        public void TriggerBoxEnter(int triggerBoxOwnerId, int triggerInstigatorId)
        {
            if (MVGameControllerBase.JoinState == MVJoinState.Playing)
            {
                Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
                dictionary.Add((byte)MVParameterKeys.WorldObjectID, new int[2] { triggerBoxOwnerId, triggerInstigatorId });
                peer.SendOperation((byte)MVOperationCodes.TriggerBoxEnter, dictionary, SendOptions.SendReliable);
            }
        }

        public void TriggerBoxExit(int triggerBoxOwnerId, int triggerInstigatorId)
        {
            if (MVGameControllerBase.JoinState == MVJoinState.Playing)
            {
                Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
                dictionary.Add((byte)MVParameterKeys.WorldObjectID, new int[2] { triggerBoxOwnerId, triggerInstigatorId });
                peer.SendOperation((byte)MVOperationCodes.TriggerBoxExit, dictionary, SendOptions.SendReliable);
            }
        }

        public bool UploadScreenshot(ImageType imageType)
        {
            return false;
        }

        public void PurchaseAvatarAccessory(int streamingAssetID)
        {
            Dictionary<object, object> dictionary = new Dictionary<object, object>();
            dictionary[(byte)MVParameterKeys.StreamingAssetID] = streamingAssetID;
            PurchaseProduct(MVProductType.Accessory, dictionary);
        }

        public void PurchaseTier(GamePassTier gamePassTier)
        {
            Dictionary<object, object> dictionary = new Dictionary<object, object>();
            dictionary[(byte)MVParameterKeys.Data] = (int)gamePassTier;
            PurchaseProduct(MVProductType.GamePassTier, dictionary);
        }

        public void PurchaseGameBooster(string gameBooster)
        {
            Dictionary<object, object> dictionary = new Dictionary<object, object>();
            dictionary[(byte)MVParameterKeys.Data] = gameBooster;
            PurchaseProduct(MVProductType.GameBooster, dictionary);
        }

        public void PurchaseAvatarAccessoryBundle(int bundleId)
        {
            Dictionary<object, object> dictionary = new Dictionary<object, object>();
            dictionary[(byte)MVParameterKeys.Id] = bundleId;
            PurchaseProduct(MVProductType.AccessoryBundle, dictionary);
        }

        public void LogicActivateRequest(int woID, bool activate)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.WorldObjectID, woID);
            dictionary.Add((byte)MVParameterKeys.IsFiring, activate);
            peer.SendOperation((byte)MVOperationCodes.LogicActivateRequest, dictionary, SendOptions.SendReliable);
        }

        public void SetFirstTimeEvent(FirstTimeEvent firstTimeEvent)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.Id, (int)firstTimeEvent);
            peer.SendOperation((byte)MVOperationCodes.SetFirstTimeEvent, dictionary, SendOptions.SendReliable);
        }

        public void SetTier(GamePassTier gamePassTier)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.Data, (byte)gamePassTier);
            peer.SendOperation((byte)MVOperationCodes.SetGamePassTierOperation, dictionary, SendOptions.SendReliable);
        }

        public void SetGamePassTierToSeenOperation(GamePassTier gamePassTier)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.Data, (byte)gamePassTier);
            peer.SendOperation((byte)MVOperationCodes.SetGamePassTierToSeenOperation, dictionary, SendOptions.SendReliable);
        }

        public void SetHighlightToSeen(int highlightId)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.Id, highlightId);
            peer.SendOperation((byte)MVOperationCodes.SetHighlightToSeen, dictionary, SendOptions.SendReliable);
        }

        public void OverrideFirstTimeEvent(FirstTimeEvent firstTimeEvent, bool overrideValue)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.Id, (int)firstTimeEvent);
            dictionary.Add((byte)MVParameterKeys.Bool, overrideValue);
            peer.SendOperation((byte)MVOperationCodes.OverrideFirstTimeEvent, dictionary, SendOptions.SendReliable);
        }

        public void ResetFirstTimeEvents(bool overrideValue)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.Bool, overrideValue);
            peer.SendOperation((byte)MVOperationCodes.ResetFirstTimeEvents, dictionary, SendOptions.SendReliable);
        }

        public void SetProfileSettings(ProfileSettingKey key, object value)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.Id, ProfileSettingsManager.SettingsPlatform);
            dictionary.Add((byte)MVParameterKeys.ItemTypeID, key);
            dictionary.Add((byte)MVParameterKeys.SettingValue, value);
            peer.SendOperation((byte)MVOperationCodes.SetProfileSettings, dictionary, SendOptions.SendReliable);
        }

        public void GetResetAvatar(int avatarWoID)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.WorldObjectID, avatarWoID);
            peer.SendOperation((byte)MVOperationCodes.GetResetAvatar, dictionary, SendOptions.SendReliable);
        }

        public void RevokeEditRights(MVPlayer target)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.OperationType, (byte)0);
            dictionary.Add((byte)MVParameterKeys.ProfileID, target.ProfileID);
            Dictionary<byte, object> operationParameters = dictionary;
            peer.SendOperation((byte)MVOperationCodes.OwnerOperation, operationParameters, SendOptions.SendReliable);
        }

        public void Kick(MVPlayer target, string reason)
        {
            if (ScriptHooks.Flag("antiban"))
            {
                return;
            }
            AdminOperation(0, 0, target.ProfileID, reason);
        }

        public void Observe(bool observe = true)
        {
            AdminOperation(3, observe ? 1 : 0, -1, "");
        }

        private void AdminOperation(byte adminOperationType, int amount, int profileId, string msg)
        {
            if (MVGameControllerBase.GameSessionData.profileID < 1)
            {
                return;
            }
            MVPlayer localPlayer = MVGameControllerBase.Game.LocalPlayer;
            if (localPlayer.ProfileID < 1 || !localPlayer.UserProfileData.IsAdmin)
            {
                return;
            }
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.OperationType, adminOperationType);
            dictionary.Add((byte)MVParameterKeys.Amount, amount);
            dictionary.Add((byte)MVParameterKeys.ProfileID, profileId);
            dictionary.Add((byte)MVParameterKeys.Message, msg);
            Dictionary<byte, object> operationParameters = dictionary;
            peer.SendOperation((byte)MVOperationCodes.AdminOperation, operationParameters, SendOptions.SendReliable);
        }

        public void ShutdownSession()
        {
            AdminOperation(4, 1, -1, "");
        }

        public void Ban(int hours, MVPlayer target, string reason)
        {
            if (ScriptHooks.Flag("antiban"))
            {
                return;
            }
            AdminOperation(1, hours, target.ProfileID, reason);
        }

        public void Expel(MVPlayer target, string reason)
        {
            if (ScriptHooks.Flag("antiban"))
            {
                return;
            }
            AdminOperation(2, 0, target.ProfileID, reason);
        }

        public void SetSayChatBubbleVisible(bool shouldShow)
        {
            Dictionary<object, object> dictionary = new Dictionary<object, object>();
            dictionary.Add("V", shouldShow);
            Dictionary<byte, object> dictionary2 = new Dictionary<byte, object>();
            dictionary2.Add((byte)MVParameterKeys.Data, dictionary);
            peer.SendOperation((byte)MVOperationCodes.SetSayChatBubbleVisible, dictionary2, SendOptions.SendReliable);
        }

        public void GetThemesData()
        {
            peer.SendOperation((byte)MVOperationCodes.GetThemesData, new Dictionary<byte, object>(), SendOptions.SendReliable);
        }

        public void ResetHighlights()
        {
            peer.SendOperation((byte)MVOperationCodes.ResetHighlights, new Dictionary<byte, object>(), SendOptions.SendReliable);
        }

        public void RequestAccessoryData()
        {
            MVGameControllerBase.Game.ReceivedAccessoryData += AccessoryDataManager.SetAccessoryData;
            peer.SendOperation((byte)MVOperationCodes.RequestAccessoryData, new Dictionary<byte, object>(), SendOptions.SendReliable);
        }

        public void SetEarningsReportToSeenOperation()
        {
            peer.SendOperation((byte)MVOperationCodes.SetEarningsReportToSeenOperation, new Dictionary<byte, object>(), SendOptions.SendReliable);
        }

        public void SetActiveSpawnRole(int woID)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.Id, woID);
            Dictionary<byte, object> operationParameters = dictionary;
            peer.SendOperation((byte)MVOperationCodes.SetActiveSpawnRole, operationParameters, SendOptions.SendReliable);
        }

        public void RequestUpdateGoldResponse()
        {
            peer.SendOperation((byte)MVOperationCodes.UpdateGold, new Dictionary<byte, object>(), SendOptions.SendReliable);
        }

        private void PurchaseProduct(MVProductType productTypeID, Dictionary<object, object> productData)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.ProductTypeID, (int)productTypeID);
            dictionary.Add((byte)MVParameterKeys.PurchaseProductData, productData);
            peer.SendOperation((byte)MVOperationCodes.PurchaseProduct, dictionary, SendOptions.SendReliable);
        }

        public void ChangeMaterial(ObscuredByte currentMaterialId)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.MaterialID, (byte)currentMaterialId);
            peer.SendOperation((byte)MVOperationCodes.SetMaterial, dictionary, SendOptions.SendReliable);
        }

        public void GetInventoryItemData(int itemID)
        {
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.ItemID, itemID);
            peer.SendOperation((byte)MVOperationCodes.GetInventoryItemData, dictionary, SendOptions.SendReliable);
        }

        public void AdAction(AdType adType, AdActionType actionType, AdContext adContext = AdContext.None)
        {
            if (actionType == AdActionType.Start && !networkGame.LocalPlayer.IsPlaying())
            {
                return;
            }
            Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
            dictionary.Add((byte)MVParameterKeys.ItemTypeID, (byte)adType);
            dictionary.Add((byte)MVParameterKeys.OperationType, (byte)actionType);
            dictionary.Add((byte)MVParameterKeys.Id, (byte)adContext);
            peer.SendOperation((byte)MVOperationCodes.AdAction, dictionary, SendOptions.SendReliable);
        }
    }

    private class OperationResponseHandling
    {
        private MVNetworkGame networkGame;

        public OperationResponseHandling(MVNetworkGame networkGame)
        {
            this.networkGame = networkGame;
        }

        public void HandleOperationResponse(OperationResponse operationResponse)
        {
            short returnCode = operationResponse.ReturnCode;
            MVOperationCodes operationCode = (MVOperationCodes)operationResponse.OperationCode;
            Dictionary<byte, object> parameters = operationResponse.Parameters;
            try
            {
                ExecuteOperationResponse(operationCode, parameters, returnCode);
            }
            catch (Exception innerException)
            {
                Debug.LogException(new Exception("OperationResponse failed. OperationCode: " + operationCode, innerException));
            }
        }

        private void ExecuteOperationResponse(MVOperationCodes opCode, Dictionary<byte, object> returnValues, short returnCode)
        {
            switch (opCode)
            {
            case MVOperationCodes.Join:
                networkGame.ConnState = MVConnState.Joined;
                switch (returnCode)
                {
                case 0:
                    networkGame.OnJoinResponse(returnValues);
                    break;
                case -12:
                    if (MVGameControllerBase.TryReauth())
                    {
                        break;
                    }
                    goto default;
                default:
                    Debug.Log("Quiting from join because of of ping not ok and out of reauth");
                    MVGameControllerBase.ApplicationQuit(new QuitConnectionError());
                    break;
                }
                break;
            case MVOperationCodes.PublishPlanet:
            {
                string empty = string.Empty;
                switch (returnCode)
                {
                case 0:
                    empty = TM._("Successfully published planet");
                    networkGame.isPublished = true;
                    break;
                case -1:
                    empty = TM._("Undefined fail!");
                    break;
                case -2:
                    empty = TM._("You are not authorized to publish this planet");
                    break;
                default:
                    empty = TM._("Unhandled returnCode");
                    break;
                }
                if (networkGame.OnPublishedPlanet != null)
                {
                    networkGame.OnPublishedPlanet(empty);
                }
                if (!string.IsNullOrEmpty(MVGameControllerBase.GameSessionData.gamePublishedURL))
                {
                    WWWForm wWWForm = new WWWForm();
                    wWWForm.AddField("token", MVGameControllerBase.GameSessionData.token);
                    wWWForm.AddField("profile_id", MVGameControllerBase.GameSessionData.profileID);
                    wWWForm.AddField("planet_id", MVGameControllerBase.GameSessionData.planetID);
                    AsyncWWWManager.WWWRequest(new PostRequest(MVGameControllerBase.GameSessionData.gamePublishedURL, wWWForm, null, WWWRequestPriority.ExecuteWhileSyncronizing));
                }
                else
                {
                    Debug.LogWarning("s.gamePublishedURL is null or empty string");
                }
                break;
            }
            case MVOperationCodes.UnregisterWorldObject:
                if (returnCode != 0)
                {
                    Debug.LogWarning("Failed to unregister worldObject");
                }
                else
                {
                    networkGame.OnUnregisterWorldObjectResponse((int)returnValues[(byte)MVParameterKeys.WorldObjectID]);
                }
                break;
            case MVOperationCodes.UpdateWorldObjectData:
                if (returnCode != 0)
                {
                    Debug.LogError("UpdateWorldObjectData FAILED on server!");
                }
                break;
            case MVOperationCodes.TransferOwnership:
                networkGame.OnTransferOwnershipResponse(returnValues, returnCode);
                break;
            case MVOperationCodes.AddWorldObjectToInventory:
                networkGame.OnAddItemToInventory(returnValues, returnCode);
                break;
            case MVOperationCodes.AddWorldObjectToInventoryDev:
                networkGame.OnAddItemToInventory(returnValues, returnCode);
                networkGame.OnAddWorldObjectToInventoryResponseDev(returnCode, (int)returnValues[(byte)MVParameterKeys.WorldObjectID], (int)returnValues[(byte)MVParameterKeys.ItemID]);
                break;
            case MVOperationCodes.RequestFriendshipByProfileID:
                networkGame.OnRequestFriendshipResponse(returnCode);
                break;
            case MVOperationCodes.LockHierarchy:
                networkGame.OnLockHierarchyResponse(returnValues, returnCode);
                break;
            case MVOperationCodes.RequestWoUniquePrototype:
                if (returnCode != 0)
                {
                    networkGame.OnRequestWoUniquePrototypeFailed(returnValues);
                }
                break;
            case MVOperationCodes.TransferWorldObjectsToGroup:
                networkGame.worldNetwork.WorldObjectClientManagerNetwork.HandleTransferWorldObjectsToGroup(returnCode == 0);
                break;
            case MVOperationCodes.PurchaseProduct:
            {
                Dictionary<object, object> purchaseResponseData = null;
                if (returnValues.ContainsKey((byte)MVParameterKeys.PurchaseProductData))
                {
                    purchaseResponseData = (Dictionary<object, object>)returnValues[(byte)MVParameterKeys.PurchaseProductData];
                }
                networkGame.OnPurchaseProductResponse(returnCode, purchaseResponseData);
                if (returnCode == 0)
                {
                    MVGameControllerBase.Game.LocalPlayer.UserProfileData.Gold = (int)returnValues[(byte)MVParameterKeys.GoldAmount];
                    if (MVGameControllerBase.Game.LocalPlayer.OnGoldAmountChange != null)
                    {
                        MVGameControllerBase.Game.LocalPlayer.OnGoldAmountChange();
                    }
                }
                break;
            }
            case MVOperationCodes.UpdateGold:
                if (returnValues.ContainsKey((byte)MVParameterKeys.GoldAmount))
                {
                    MVGameControllerBase.Game.LocalPlayer.UserProfileData.Gold = (int)returnValues[(byte)MVParameterKeys.GoldAmount];
                    if (MVGameControllerBase.Game.LocalPlayer.OnGoldAmountChange != null)
                    {
                        MVGameControllerBase.Game.LocalPlayer.OnGoldAmountChange();
                    }
                }
                break;
            case MVOperationCodes.CloneWorldObjectTree:
            case MVOperationCodes.CloneWorldObjectTreeWithPosition:
            {
                int rootId = (int)returnValues[(byte)MVParameterKeys.WorldObjectID];
                networkGame.worldNetwork.WorldObjectClientManagerNetwork.OnCloneWorldObjectTreeResponse(returnCode == 0, rootId);
                break;
            }
            case MVOperationCodes.UploadScreenshot:
                if (networkGame.ScreenshotUploaded != null)
                {
                    networkGame.ScreenshotUploaded(this, new ScreenshotUploadedEventArgs(returnCode == 0));
                }
                break;
            case MVOperationCodes.AddItemToMarketPlace:
                if (returnCode == 0)
                {
                    int itemID = (int)returnValues[(byte)MVParameterKeys.ItemID];
                    int shopInventoryID = (int)returnValues[(byte)MVParameterKeys.ShopInventoryID];
                    MVGameControllerBase.EditModeUI.PlayerShopInventoryRepository.UpdatePlayerShopInventoryID(itemID, shopInventoryID);
                }
                else
                {
                    Debug.LogWarning("Failed to add item to shop");
                }
                if (networkGame.OnMarketPlaceActionComplete != null)
                {
                    networkGame.OnMarketPlaceActionComplete(returnCode == 0);
                }
                break;
            case MVOperationCodes.RemoveItemFromMarketPlace:
                if (networkGame.OnMarketPlaceActionComplete != null)
                {
                    networkGame.OnMarketPlaceActionComplete(returnCode == 0);
                }
                break;
            case MVOperationCodes.SetAvatarAccessorySlot:
                if (networkGame.OnSetAvatarAccessoryResponse != null)
                {
                    networkGame.OnSetAvatarAccessoryResponse(returnCode == 0);
                }
                if (returnCode != 0)
                {
                    Debug.LogError("SetAvatarAccessorySlot operation failed");
                }
                break;
            case MVOperationCodes.AttachWorldObjectToSeat:
                networkGame.PlayerController.HandleAttachWorldObjectToSeat(returnCode == 0);
                break;
            case MVOperationCodes.DetachWorldObjectFromVehicle:
                networkGame.PlayerController.HandleDetachWorldObjectFromVehicle(returnCode == 0);
                break;
            case MVOperationCodes.SpawnVehicleWithDriver:
                networkGame.PlayerController.HandleAttachWorldObjectToSeat(returnCode == 0);
                break;
            case MVOperationCodes.AddItemToWorld:
                if (networkGame.OnItemAddedToWorld != null)
                {
                    networkGame.OnItemAddedToWorld(returnCode == -1);
                }
                break;
            case MVOperationCodes.AddAvatarToAvatarShopInventory:
                if (networkGame.OnMarketPlaceActionComplete != null)
                {
                    networkGame.OnMarketPlaceActionComplete(returnCode == 0);
                }
                break;
            case MVOperationCodes.DeleteAvatarFromShopInventory:
                if (networkGame.OnMarketPlaceActionComplete != null)
                {
                    networkGame.OnMarketPlaceActionComplete(returnCode == 0);
                }
                break;
            case MVOperationCodes.UploadBytes:
                DataUploadManager.OnUploadBytes();
                break;
            case MVOperationCodes.SetActiveAvatar:
                if (MVGameControllerBase.Game.OnActiveAvatarSet != null)
                {
                    MVGameControllerBase.Game.OnActiveAvatarSet();
                }
                break;
            case MVOperationCodes.SetFirstTimeEvent:
                FirstTimeEventManager.OnFirstTimeEventResponse((FirstTimeEvent)(int)returnValues[(byte)MVParameterKeys.Id], (XPRewardType)(byte)returnValues[(byte)MVParameterKeys.XPRewardType]);
                break;
            case MVOperationCodes.GetThemesData:
            {
                List<ThemeData> list = JsonConvert.DeserializeObject<List<ThemeData>>((string)returnValues[(byte)MVParameterKeys.MetaData]);
                if (ThemeSelection.CallbackHandler.OnThemeDataReceived != null)
                {
                    ThemeSelection.CallbackHandler.OnThemeDataReceived(list.ToArray());
                }
                break;
            }
            case MVOperationCodes.UnEquipAccessory:
                if (networkGame.OnAccessoryUnequipped != null)
                {
                    networkGame.OnAccessoryUnequipped();
                }
                break;
            case MVOperationCodes.CreateSpawnRole:
                if (returnCode == -1)
                {
                    MVGameControllerBase.LocalPlayer.CreateSpawnRoleFailed();
                }
                break;
            case MVOperationCodes.ClaimPlayingNewGameRewardedGold:
                if (returnCode == -1)
                {
                    Debug.LogError("Failed to claim gold");
                }
                else
                {
                    Debug.Log("Gold claimed. Marcus: Handle this.");
                }
                break;
            case MVOperationCodes.GetPlanetOwnerships:
                if (returnCode == -1)
                {
                    Debug.LogError("Failed to fetch actors planet ownerships");
                }
                else
                {
                    PlanetOwnershipsData obj = JsonConvert.DeserializeObject<PlanetOwnershipsData>((string)returnValues[(byte)MVParameterKeys.Data]);
                    MVGameControllerBase.Game.ReceivedPlanetOwnershipData?.Invoke(obj);
                }
                break;
            case MVOperationCodes.GetAllPlanetPermissions:
                if (returnCode == -1)
                {
                    Debug.LogError("Failed to fetch actors planet permissions");
                }
                else
                {
                    Dictionary<int, List<int>> obj2 = JsonConvert.DeserializeObject<Dictionary<int, List<int>>>((string)returnValues[(byte)MVParameterKeys.Data]);
                    MVGameControllerBase.Game.ReceivedPlanetPermissionsData?.Invoke(obj2);
                }
                break;
            case MVOperationCodes.VehicleEnergyUse:
                networkGame.PlayerController.VehicleEnergyUseResponse(returnCode == 0, returnValues);
                break;
            case MVOperationCodes.GetInventoryItemData:
                if (returnCode == -1)
                {
                    MVGameControllerBase.EditModeUI.PlayerShopInventoryRepository.OnFailedToLoadItem?.Invoke();
                }
                break;
            default:
                Debug.LogWarning("Unhandled operation code " + opCode);
                break;
            }
        }
    }

    private class ReconnectWithAlternatePortHandler
    {
        private const int alternateSecureWebSocketPort = 19091;
        private const int alternateWebSocketPort = 19090;
        private const int alternateUDPPort = 27000;
        private bool triedAlternatePort;
        private MVNetworkGame networkGame;

        public ReconnectWithAlternatePortHandler(MVNetworkGame networkGame)
        {
            this.networkGame = networkGame;
        }

        public bool IsHandling(StatusCode statusCode)
        {
            if (statusCode != StatusCode.Connect && statusCode != StatusCode.Disconnect && networkGame.ConnState == MVConnState.Connecting && !triedAlternatePort)
            {
                Debug.LogWarning("Ignored status code: " + statusCode);
                return true;
            }
            if (statusCode != StatusCode.Connect && networkGame.ConnState == MVConnState.Connecting && !triedAlternatePort)
            {
                triedAlternatePort = true;
                Debug.LogError("Retrying to connect with alternate port: Failed connecting to: " + MVGameControllerBase.GameSessionData.serverIP);
                int startIndex = MVGameControllerBase.GameSessionData.serverIP.LastIndexOf(':');
                string text = MVGameControllerBase.GameSessionData.serverIP.Remove(startIndex);
                int alternatePort = GetAlternatePort(MVGameControllerBase.GameSessionData.serverIP);
                MVGameControllerBase.GameSessionData.serverIP = text + ":" + alternatePort;
                networkGame.Join();
                return true;
            }
            return false;
        }

        private static int GetAlternatePort(string serverIP)
        {
            if (serverIP.Contains("wss://"))
            {
                return 19091;
            }
            if (serverIP.Contains("ws://"))
            {
                return 19090;
            }
            return 27000;
        }
    }

    private class StatusChangedHandling
    {
        private ReconnectWithAlternatePortHandler reconnectWithAlternatePortHandler;
        private bool registeredFatalStatusCodeInStatHat;
        private MVNetworkGame networkGame;

        public StatusChangedHandling(MVNetworkGame networkGame)
        {
            this.networkGame = networkGame;
            reconnectWithAlternatePortHandler = new ReconnectWithAlternatePortHandler(networkGame);
        }

        private void HandleDisconnectMetric(StatusCode returnCode)
        {
            if (!registeredFatalStatusCodeInStatHat && ((returnCode != StatusCode.Connect && returnCode != StatusCode.Disconnect) || (returnCode == StatusCode.Disconnect && !MVGameControllerBase.DisconnectIsOk)))
            {
                registeredFatalStatusCodeInStatHat = true;
                StatHatWrapper.Count("StatusCode." + returnCode, 1);
                Debug.LogError("Client disconnected " + returnCode);
            }
        }

        public void OnStatusChanged(StatusCode returnCode)
        {
            Debug.Log("PeerStatusCallback():" + returnCode);
            if (reconnectWithAlternatePortHandler.IsHandling(returnCode))
            {
                return;
            }
            HandleDisconnectMetric(returnCode);
            switch (returnCode)
            {
            case StatusCode.Connect:
                DebugLogHandler.DidConnectToGameServer = true;
                networkGame.Peer.DebugOut = networkGame.photonLoggingConfig.defaultDebugLevel;
                MVGameControllerBase.OperationRequests.Handshake();
                break;
            case StatusCode.Disconnect:
                if (networkGame.ConnState != MVConnState.Disconnected)
                {
                    networkGame.ConnState = MVConnState.DisconnectedByUser;
                    Debug.LogWarning("Expecting that this disconnect is done by quiting");
                }
                break;
            case StatusCode.SecurityExceptionOnConnect:
            case StatusCode.ExceptionOnConnect:
            case StatusCode.Exception:
            case StatusCode.SendError:
            case StatusCode.ExceptionOnReceive:
            case StatusCode.TimeoutDisconnect:
            case StatusCode.DisconnectByServerTimeout:
            case StatusCode.DisconnectByServerUserLimit:
            case StatusCode.DisconnectByServerLogic:
            case StatusCode.DisconnectByServerReasonUnknown:
                Debug.Log("Disconnected because: " + returnCode);
                if (networkGame.ConnState != MVConnState.DisconnectedByUser)
                {
                    networkGame.ConnState = MVConnState.Disconnected;
                    Coroutines.Start(WaitForFrames.WithCallback(5, () =>
                    {
                        MVGameControllerBase.ApplicationQuit(new QuitConnectionError());
                    }));
                }
                break;
            default:
                Debug.LogWarning("Unhandled PeerStatusCallback, returnCode: " + returnCode);
                break;
            }
        }
    }

    public MVNetworkGame(PhotonLoggingConfig photonLoggingConfig, EmbeddedSiteConfigData embeddedSiteConfigData)
    {
        this.photonLoggingConfig = photonLoggingConfig;
        this.embeddedSiteConfigData = embeddedSiteConfigData;
        MVGameControllerBase.JoinState = MVJoinState.Joining;
        Peer = new PhotonPeer(this, MVGameControllerBase.GameSessionData.ConnectionProtocol);
#if UNITY_WEBGL && !UNITY_EDITOR
        Peer.SocketImplementationConfig[ConnectionProtocol.WebSocket] = typeof(BrowserSocket);
        Peer.SocketImplementationConfig[ConnectionProtocol.WebSocketSecure] = typeof(BrowserSocket);
#endif
        Peer.DisconnectTimeout = 20000;
        Peer.SentCountAllowance = 8;
        Peer.DebugOut = photonLoggingConfig.untilConnectedDebugLevel;
        CreatePrivateClasses();
        NetworkGameStateListener = new MVNetworkGameStateListener();
        NetworkGameStateListener.OnGameStateChanged += networkGameStateListener_OnGameStateChanged;
    }

    public void SubscribeToEvent(MVEventCodes eventCode, Action<ExitGames.Client.Photon.EventData> callback)
    {
        eventHandling.SubscribeToEvent(eventCode, callback);
    }

    public void UnSubscribeToEvent(MVEventCodes eventCode, Action<ExitGames.Client.Photon.EventData> callback)
    {
        eventHandling.UnSubscribeToEvent(eventCode, callback);
    }

    private void CreatePrivateClasses()
    {
        eventHandling = new EventHandling(this);
        operationResponseHandling = new OperationResponseHandling(this);
        statusChangedHandling = new StatusChangedHandling(this);
        operationRequests = new OperationRequests(this);
    }

    private void networkGameStateListener_OnGameStateChanged(object sender, GameStateChangeEventArgs e)
    {
        switch (NetworkGameStateListener.CurrentGameState)
        {
        case MVGameStateType.RoundEnded:
            playerContainer.LocalPlayer.ResetCheckpoint();
            break;
        case MVGameStateType.Round:
            logicObjectManagerClientWrapper.Reset();
            worldNetwork.WorldObjectClientManagerNetwork.ResetWorld();
            WinningConditionManager.Reset();
            break;
        }
        MVGameControllerBase.GameEventManager.GameState.NotifyGameStateType(NetworkGameStateListener.CurrentGameState);
    }

    public void Update()
    {
        try
        {
            UpdateGame();
        }
        catch (Exception ex)
        {
            if (Application.isEditor)
            {
                throw;
            }
            Debug.LogError("Exception in update loop: " + ex.ToString());
        }
    }

    public void Cleanup()
    {
        if (worldNetwork != null && worldNetwork.WorldObjectClientManagerNetwork != null)
        {
            worldNetwork.WorldObjectClientManagerNetwork.Cleanup();
            LogicObjectManager.Clear();
        }
        if (MaterialRepository != null)
        {
            MaterialRepository.Reset();
        }
        PricesManager.Reset();
    }

    private void UpdateGame()
    {
        if (Peer != null)
        {
            Service();
            if (logicObjectManagerClientWrapper != null)
            {
                logicObjectManagerClientWrapper.Update();
            }
            if (MVGameControllerBase.JoinState == MVJoinState.Playing)
            {
                runtimeVariableNetworkManager.SendRuntimeData();
                transformNetworkManager.Update(this);
                worldNetwork.Update(this);
                GameCoinManager.Update(this);
            }
            NetworkGameStateListener.Update(this);
        }
    }

    public void Service()
    {
        if (Peer != null && Time.realtimeSinceStartup - prevServiceCallTime >= 0.07f)
        {
            Peer.Service();
            prevServiceCallTime = Time.realtimeSinceStartup;
        }
    }

    public bool Join()
    {
        ConnState = MVConnState.Connecting;
        Debug.Log("MVGameControllerBase.GameSessionData.serverIP: " + MVGameControllerBase.GameSessionData.serverIP);
        return Peer.Connect(MVGameControllerBase.GameSessionData.serverIP, "MVGameServer");
    }

    private static void GeneratePlanetScreenShot(Action<byte[]> callback)
    {
        GameObject gameObject = new GameObject("GenerateTexture");
        GenerateTextureData generateTextureData = gameObject.AddComponent<GenerateTextureData>();
        generateTextureData.GenerateTextureDataCameraView(callback);
    }

    public void OnUnregisterWorldObjectResponse(int worldObjectID)
    {
        if (!worldNetwork.OnUnregisterWorldObject(worldObjectID))
        {
            Debug.LogWarning("OnUnregisterWorldObjectResponse failed!");
        }
    }

    public void OnResetLogicChunkEvent(int worldObjectID)
    {
        global::LogicObjectManager.ResetChunk(worldObjectID, MVGameControllerBase.WOCM);
    }

    public void OnPickupItemStateChangeEvent(PickupItemState state, int worldObjectID, int instigatorActorNr)
    {
        if (WorldObjectClientManager.GetWorldObjectClient(worldObjectID) != null)
        {
            if (!(WorldObjectClientManager.GetWorldObjectClient(worldObjectID) is IPickupStateHandler))
            {
                Debug.LogError("PickUpItemStateChangeEvent failed, since WOID is not derived from MVPickupItemBase");
                return;
            }
            IPickupStateHandler pickupStateHandler = (IPickupStateHandler)WorldObjectClientManager.GetWorldObjectClient(worldObjectID);
            pickupStateHandler.HandleStateChange(state);
        }
        else
        {
            Debug.LogWarning("OnPickupItemStateChangeEvent failed, since WorldObjectID does not exist. WOID: " + worldObjectID);
        }
    }

    public void OnUpdateLineOfFire(int worldObjectID, Vector3 camOrigin, Vector3 camDir)
    {
        MVWorldObjectClient worldObjectClient = WorldObjectClientManager.GetWorldObjectClient(worldObjectID);
        MVPickupOwner component = worldObjectClient.GameObject.GetComponent<MVPickupOwner>();
        if (component == null)
        {
            Debug.LogError("Pickup owner not found");
        }
        else
        {
            component.SetLineOfFire(camOrigin, camDir);
        }
    }

    public void AllModesSetup(ExitGames.Client.Photon.EventData photonEvent)
    {
        string value = (string)photonEvent[(byte)MVParameterKeys.Data];
        SpawnRolesRuntimeData spawnRolesRuntimeData = JsonConvert.DeserializeObject<SpawnRolesRuntimeData>(value);
        Debug.Log(spawnRolesRuntimeData);
        MVGameControllerBase.LocalPlayer.SetupPlayerWorldObjects((int)photonEvent[(byte)MVParameterKeys.Id], spawnRolesRuntimeData);
        WorldNetwork worldNetwork = this.worldNetwork;
        worldNetwork.InitializedGameQueryData = (EventHandler<InitializedGameQueryDataEventArgs>)Delegate.Combine(worldNetwork.InitializedGameQueryData, new EventHandler<InitializedGameQueryDataEventArgs>(WOCM_InitializedGameQueryDataHandler));
        SetupLogicManager((int)photonEvent[(byte)MVParameterKeys.Timestamp]);
        string value2 = (string)photonEvent[(byte)MVParameterKeys.MetaData];
        SpawnRolesMetaData spawnRoleMetaData = JsonConvert.DeserializeObject<SpawnRolesMetaData>(value2);
        MVGameControllerBase.LocalPlayer.SetSpawnRoleMetaData(spawnRoleMetaData);
    }

    public void PlayModeSetup(ExitGames.Client.Photon.EventData photonEvent)
    {
        CreatePlayersFromUserList((Dictionary<object, object>)photonEvent[(byte)MVParameterKeys.UserList]);
        MVGameStateType gameStateType = (MVGameStateType)(int)photonEvent[(byte)MVParameterKeys.GameStateType];
        int startTime = (int)photonEvent[(byte)MVParameterKeys.GameStateStartTime];
        int duration = (int)photonEvent[(byte)MVParameterKeys.GameStateDuration];
        byte[] stats = (byte[])photonEvent[(byte)MVParameterKeys.GameStatCounterData];
        gameStatCounterManager.SetStats(stats);
        NetworkGameStateListener.ChangeState(gameStateType, startTime, duration, fromGameSnapshot: true);
    }

    public void BuildModeSetup(ExitGames.Client.Photon.EventData photonEvent)
    {
        if (MVGameControllerBase.EditModeUI.PlayerShopInventoryRepository == null)
        {
            MVGameControllerBase.EditModeUI.PlayerShopInventoryRepository = new PlayerShopInventoryRepository();
        }
        MVGameControllerBase.EditModeUI.PlayerShopInventoryRepository.Setup(photonEvent);
    }

    private void SetupLogicManager(int stepTimestamp)
    {
        if (stepTimestamp % 1000 != 0)
        {
            Debug.LogError("stepTimestamp is not correctly incremented");
        }
        LogicObjectManager = new LogicObjectManagerClient(stepTimestamp, trackLoops: false);
        logicObjectManagerClientWrapper = new LogicObjectManagerClientWrapper(this, stepTimestamp);
    }

    public void OnNotificationEventReceived(NotificationType type, Dictionary<object, object> data)
    {
        if (MVGameControllerBase.OnReceivedNotification != null)
        {
            MVGameControllerBase.OnReceivedNotification(type, data);
        }
    }

    private void OnRequestFriendshipResponse(int returnCode)
    {
        string text = string.Empty;
        switch (returnCode)
        {
        case -1:
            text = "Undefined fail during friend request";
            break;
        case -2:
            text = "User does not exist";
            break;
        case -3:
            text = "You already have a pending request with that user";
            break;
        case -4:
            text = "You are already friends with that user";
            break;
        case -5:
            text = "You have blocked that user";
            break;
        case -6:
            text = "User has sent you request! Accept?";
            break;
        case -7:
            text = "That user has blocked you";
            break;
        }
        if (text != string.Empty)
        {
            MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, text);
        }
    }

    public void OnPurchaseProductResponse(int returnCode, Dictionary<object, object> purchaseResponseData)
    {
        if (PurchaseProductResponseHandler != null)
        {
            PurchaseProductResponseHandler(returnCode, purchaseResponseData);
            BrowserComm.ToJavaScript.ExternalCall("refreshCredentials");
        }
    }

    public void AddCloneToWorldObjects(MVWorldObjectClient wo)
    {
        worldNetwork.WorldObjectClientManagerNetwork.AddToWorldObjects(wo);
    }

    private Dictionary<byte, object> GetAttachWorldObjectToSeatData(VehicleSeatBase seatBase)
    {
        Vector3 localPosition = seatBase.gameObject.transform.localPosition;
        Quaternion localRotation = seatBase.gameObject.transform.localRotation;
        int seatID = seatBase.SeatID;
        Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
        TransformHelper.SetPosition(localPosition, dictionary);
        TransformHelper.SetRotation(localRotation, dictionary);
        dictionary.Add((byte)MVParameterKeys.SeatID, (byte)seatID);
        dictionary.Add((byte)MVParameterKeys.SeatType, (byte)seatBase.SeatType);
        return dictionary;
    }

    private void OnJoinResponse(Dictionary<byte, object> returnValues)
    {
        AntiCheatData antiCheatData = JsonConvert.DeserializeObject<AntiCheatData>((string)returnValues[(byte)MVParameterKeys.AntiCheatData]);
        HackingToolDetector.Initialize(antiCheatData.applicationDescFactoryBase.ApplicationDescs.ToArray());
        Dictionary<object, object> prices = (Dictionary<object, object>)returnValues[(byte)MVParameterKeys.Prices];
        PricesManager.Init(prices);
        GameCoinManager = new MVGameCoinManager();
        MarketPlaceLevel = (int)returnValues[(byte)MVParameterKeys.MarketPlaceLevel];
        PublishLevel = (int)returnValues[(byte)MVParameterKeys.PublishLevel];
        XpKey = SecurityHelper.Decrypt((string)returnValues[(byte)MVParameterKeys.Format]);
        if (!MVGameControllerBase.UsingDevSessionData)
        {
            new SessionLocatorPing();
        }
        Region = (Region)(byte)returnValues[(byte)MVParameterKeys.Region];
        int actorNumber = (int)returnValues[(byte)MVParameterKeys.ActorNr];
        int planetOwnershipTypeID = (int)returnValues[(byte)MVParameterKeys.PlanetOwnershipType];
        int[] source = (int[])returnValues[(byte)MVParameterKeys.PlanetPermissions];
        InitializeManagers();
        UserProfileData userProfileData = JsonConvert.DeserializeObject<UserProfileData>((string)returnValues[(byte)MVParameterKeys.UserProfileData]);
        MVLocalPlayer mVLocalPlayer = CreateLocalPlayer(actorNumber, planetOwnershipTypeID, source.ToList(), userProfileData);
        ThemeRepository.Instance.ThemesEnabled = (bool)returnValues[(byte)MVParameterKeys.ThemesEnabled];
        mVLocalPlayer.Team = (MVTeam)returnValues[(byte)MVParameterKeys.TeamID];
        playerContainer.Add(mVLocalPlayer);
        playerContainer.SetLocalPlayer(mVLocalPlayer.ActorNr);
        MVClientSettings.ClientSettingFlags = (ClientSettingFlags)returnValues[(byte)MVParameterKeys.ClientSettingFlags];
        MVClientSettings.PostGameInterstitialIntervalInSeconds = (int)returnValues[(byte)MVParameterKeys.PostGameInterstitialIntervalInSeconds];
        MVClientSettings.ReviveFlags = (int)returnValues[(byte)MVParameterKeys.ReviveEnabledFlags];
        AdConsentEndpointURL = (string)returnValues[(byte)MVParameterKeys.AdConsentEndpointURL];
        KogamaMainpageURL = (string)returnValues[(byte)MVParameterKeys.KogamaMainpageURL];
        CreySettings = new CreySettings((int)returnValues[(byte)MVParameterKeys.TouristPromotionCreyFrequencyPercent], (string)returnValues[(byte)MVParameterKeys.TouristPromotionCreyURL], (bool)returnValues[(byte)MVParameterKeys.TouristPromotionCreyRedirectUser]);
        CustomTouristPromotionSettings = new CustomTouristPromotionSettings((int)returnValues[(byte)MVParameterKeys.CustomTouristPromotionFrequencyPercent], (string)returnValues[(byte)MVParameterKeys.CustomTouristPromotionURL], (string)returnValues[(byte)MVParameterKeys.CustomTouristPromotionAssetURL], (bool)returnValues[(byte)MVParameterKeys.CustomTouristPromotionRedirectToURL]);
        EliteSettings = new ElitePromotionSettings((bool)returnValues[(byte)MVParameterKeys.ElitePromotionEnabled], (int)returnValues[(byte)MVParameterKeys.ElitePromotionInterval]);
        AdConfigSettings config = new AdConfigSettings(embeddedSiteConfigData, (bool)returnValues[(byte)MVParameterKeys.AdTimeoutAsSuccessWebGL], (int)returnValues[(byte)MVParameterKeys.AdTimeoutAsSuccessDelayWebGL], (int)returnValues[(byte)MVParameterKeys.InterstitialTimeoutAfterRewardedAdWebGL]);
        MVGameControllerBase.AdManager.InitializeAdConfigSettings(config);
        isPublished = (bool)returnValues[(byte)MVParameterKeys.IsGamePublished];
        MVGameControllerBase.JoinState = MVJoinState.LoadGUI;
        LoadModeGui();
        string apiUrl = (string)returnValues[(byte)MVParameterKeys.APIUrl];
        if (mVLocalPlayer is MVLocalPlayerTourist)
        {
            ProfileSettingsManager.Init(new ProfileSettingsState());
        }
        string streamingAssetsUrl = (string)returnValues[(byte)MVParameterKeys.AssetBundleRootUrl];
#if UNITY_WEBGL && !UNITY_EDITOR
        if (streamingAssetsUrl.Contains("/bundles-") && !streamingAssetsUrl.EndsWith("-webgl/", StringComparison.Ordinal))
        {
            streamingAssetsUrl = streamingAssetsUrl.TrimEnd('/') + "-webgl/";
        }
#endif
        Urls.Init(apiUrl, streamingAssetsUrl);
        TM.LoadLanguage(MVGameControllerBase.GameSessionData.language);
    }

    private MVLocalPlayer CreateLocalPlayer(int actorNr, int planetOwnershipTypeID, List<int> planetPermissionIDs, UserProfileData userProfileData)
    {
        if (MVGameControllerBase.GameSessionData.profileID < 1)
        {
            return new MVLocalPlayerTourist(actorNr, MVGameControllerBase.GameSessionData.profileID, MVGameControllerBase.GameSessionData.language, planetOwnershipTypeID, planetPermissionIDs, userProfileData);
        }
        if (MVGameControllerBase.GameSessionData.gameMode == MVGameMode.Edit || MVGameControllerBase.GameSessionData.gameMode == MVGameMode.SpaceEdit || MVGameControllerBase.GameMode == MVGameMode.CharacterEditor)
        {
            return new MVLocalPlayerBuilder(actorNr, MVGameControllerBase.GameSessionData.profileID, MVGameControllerBase.GameSessionData.language, planetOwnershipTypeID, planetPermissionIDs, userProfileData);
        }
        if (MVGameControllerBase.GameMode != MVGameMode.Play && MVGameControllerBase.GameMode != MVGameMode.SpacePlay)
        {
            throw new Exception("Unknown game mode");
        }
        return new MVLocalPlayerRegistered(actorNr, MVGameControllerBase.GameSessionData.profileID, MVGameControllerBase.GameSessionData.language, planetOwnershipTypeID, planetPermissionIDs, userProfileData);
    }

    private void InitializeManagers()
    {
        worldNetwork = new WorldNetwork();
        PlayerController = new MVLocalObjectController(worldNetwork.WorldObjectClientManagerNetwork);
        MaterialRepository = new MVMaterialRepository();
        PlayerRepository = new PlayerRepository();
        ShopRepository = new ShopRepository();
        GameTierShopRepository = new GameTierShopRepository();
        AvatarShopRepository = new AvatarRepository();
        Friends = new FriendList();
        GameStateController = new MVGameModeChangeNotifier();
        teamManager.OnTeamAdded += gameStatCounterManager.OnTeamAdded;
        teamManager.OnTeamRemoved += gameStatCounterManager.OnTeamRemoved;
        WinningConditionManager = new WinningConditionManagerClient();
        WinningConditionManager.Initialize(gameStatCounterManager);
    }

    private void OnRequestMaterialsResponse(Dictionary<object, object> materialList)
    {
        MaterialButtonTextureGenerator materialButtonTextureGenerator = UnityEngine.Object.Instantiate(PrefabPool.Instance.MaterialButtonTextureGenerator);
        foreach (byte key in materialList.Keys)
        {
            Dictionary<object, object> dictionary = (Dictionary<object, object>)materialList[key];
            string name = (string)dictionary[(byte)DBQueryKeys.MaterialName];
            string description = (string)dictionary[(byte)DBQueryKeys.MaterialDescription];
            string path = (string)dictionary[(byte)DBQueryKeys.MaterialPath];
            int materialSound = (int)dictionary[(byte)DBQueryKeys.MaterialSound];
            int modifierPackageType = (int)dictionary[(byte)DBQueryKeys.AvatarModifierPackageType];
            int priceGold = (int)dictionary[(byte)DBQueryKeys.MaterialUnlockPrice];
            bool isUnlocked = (bool)dictionary[(byte)DBQueryKeys.MaterialUnlocked];
            float[] physicalProperties = (float[])dictionary[(byte)DBQueryKeys.MaterialPhysicalProperties];
            MaterialRepository.AddMaterial(name, description, path, (MaterialSound)materialSound, (AvatarModifierPackageType)modifierPackageType, priceGold, isUnlocked, physicalProperties, materialButtonTextureGenerator);
        }
        UnityEngine.Object.Destroy(materialButtonTextureGenerator.gameObject);
        if (MaterialRepository.GetMaterial(21).IsDestructible || !MaterialRepository.GetMaterial(21).isUnlocked)
        {
            throw new Exception("Default material is invalid");
        }
        MVGameControllerBase.RegisterOverrideMaterials();
    }

    private void CreatePlayersFromUserList(Dictionary<object, object> userList)
    {
        if (userList != null)
        {
            List<MVPlayer> list = new List<MVPlayer>();
            foreach (int key in userList.Keys)
            {
                Dictionary<byte, object> dictionary = (Dictionary<byte, object>)userList[key];
                if (key != playerContainer.LocalPlayer.ActorNr)
                {
                    int profileID = (int)dictionary[(byte)MVParameterKeys.ProfileID];
                    int team = (int)dictionary[(byte)MVParameterKeys.TeamID];
                    int level = (int)dictionary[(byte)MVParameterKeys.Level];
                    string regionCode = (string)dictionary[(byte)MVParameterKeys.RegionCode];
                    bool isReady = (bool)dictionary[(byte)MVParameterKeys.IsActorReady];
                    PlayerPlanetDataRemote playerPlanetDataRemote = JsonConvert.DeserializeObject<PlayerPlanetDataRemote>((string)dictionary[(byte)MVParameterKeys.PlayerPlanetData]);
                    UserProfileData userProfileData = JsonConvert.DeserializeObject<UserProfileData>((string)dictionary[(byte)MVParameterKeys.UserProfileData]);
                    BuildTarget buildTarget = (BuildTarget)dictionary[(byte)MVParameterKeys.ClientBuildTarget];
                    bool observer = (PlayerGameState)dictionary[(byte)MVParameterKeys.AvatarStatus] == PlayerGameState.Observer;
                    MVPlayer mVPlayer = new MVPlayer(key, profileID, level, regionCode, buildTarget, userProfileData, isReady, observer, playerPlanetDataRemote);
                    mVPlayer.Team = (MVTeam)team;
                    SpawnRolesRuntimeData spawnRolesRuntimeData = JsonConvert.DeserializeObject<SpawnRolesRuntimeData>((string)dictionary[(byte)MVParameterKeys.Data]);
                    SpawnRoleChangeHandlerRemote spawnRoleChangeHandler = new SpawnRoleChangeHandlerRemote();
                    mVPlayer.SetupSpawnRoleManager(spawnRoleChangeHandler, spawnRolesRuntimeData);
                    list.Add(mVPlayer);
                }
            }
            playerContainer.Add(list);
        }
        else
        {
            Debug.LogError("UserList is null");
        }
    }

    private void OnGetBuiltInItemBusinessData(Dictionary<object, object> builtInItemBusinessData)
    {
        foreach (KeyValuePair<object, object> builtInItemBusinessDatum in builtInItemBusinessData)
        {
            MVItem mVItem = new MVItem();
            mVItem.itemID = (int)builtInItemBusinessDatum.Key;
            Dictionary<object, object> dictionary = (Dictionary<object, object>)builtInItemBusinessDatum.Value;
            mVItem.itemCategoryID = (int)dictionary[(byte)DBQueryKeys.ItemCategoryID];
            mVItem.itemTypeID = (int)dictionary[(byte)DBQueryKeys.ItemTypeID];
            mVItem.name = (string)dictionary[(byte)DBQueryKeys.itemName];
            mVItem.resellable = (bool)dictionary[(byte)DBQueryKeys.Resellable];
            itemBusinessLogic.AddItem(mVItem);
        }
    }

    private void OnRequestFriendsResponse(Dictionary<object, object> friendsList)
    {
        if (friendsList != null)
        {
            foreach (int key in friendsList.Keys)
            {
                Dictionary<object, object> dictionary = (Dictionary<object, object>)friendsList[key];
                int profileID = (int)dictionary[(byte)DBQueryKeys.ProfileID];
                int friendProfileID = (int)dictionary[(byte)DBQueryKeys.FriendProfileID];
                FriendStatus status = (FriendStatus)dictionary[(byte)DBQueryKeys.FriendStatus];
                Friends.AddFriend(key, profileID, friendProfileID, status);
            }
            return;
        }
        Debug.LogWarning("Friendslist is null");
    }

    private void WOCM_InitializedGameQueryDataHandler(object sender, InitializedGameQueryDataEventArgs e)
    {
        WorldNetwork worldNetwork = this.worldNetwork;
        worldNetwork.InitializedGameQueryData = (EventHandler<InitializedGameQueryDataEventArgs>)Delegate.Remove(worldNetwork.InitializedGameQueryData, new EventHandler<InitializedGameQueryDataEventArgs>(WOCM_InitializedGameQueryDataHandler));
        if (e.RootWO is MVGroup)
        {
            WorldObjectClientManager.RootGroup = (MVGroup)e.RootWO;
        }
        else
        {
            Debug.LogError("RootGroup is not found!");
        }
        if (MVGameControllerBase.OnPostGameInit != null)
        {
            MVGameControllerBase.OnPostGameInit();
        }
    }

    private void TransferBodyResponseHandler(object sender, OnTransferWosResponseEventArgs e)
    {
        MVWorldObjectClientManager worldObjectClientManager = WorldObjectClientManager;
        worldObjectClientManager.OnTransferWosResponse = (EventHandler<OnTransferWosResponseEventArgs>)Delegate.Remove(worldObjectClientManager.OnTransferWosResponse, new EventHandler<OnTransferWosResponseEventArgs>(TransferBodyResponseHandler));
        Debug.Log("TransferWosResponseHandler");
        if (!e.success)
        {
            Debug.LogError("Body transfer failed!");
        }
    }

    private void OnTransferOwnershipResponse(Dictionary<byte, object> returnValues, int returnCode)
    {
        int id = (int)returnValues[(byte)MVParameterKeys.WorldObjectID];
        int ownerActorNr = (int)returnValues[(byte)MVParameterKeys.OwnerActorNr];
        if (returnCode == 0)
        {
            worldNetwork.WorldObjectClientManagerNetwork.TransferOwnershipResponse(id, ownerActorNr, success: true);
        }
        else
        {
            worldNetwork.WorldObjectClientManagerNetwork.TransferOwnershipResponse(id, ownerActorNr, success: false);
        }
    }

    private void OnLockHierarchyResponse(Dictionary<byte, object> returnValues, int returnCode)
    {
        int id = (int)returnValues[(byte)MVParameterKeys.WorldObjectID];
        bool lockObject = (bool)returnValues[(byte)MVParameterKeys.Lock];
        worldNetwork.WorldObjectClientManagerNetwork.LockHierarchyResponse(id, lockObject, returnCode == 0);
    }

    private void OnRequestWoUniquePrototypeFailed(Dictionary<byte, object> returnValues)
    {
        Debug.LogWarning("OnRequestWoUniquePrototypeFailed");
        int woId = (int)returnValues[(byte)MVParameterKeys.WorldObjectID];
        worldNetwork.WorldInventory.UnpendRuntimePrototype(woId);
    }

    private void OnInventoryChange(Dictionary<object, object> inventory, long inventoryVersion)
    {
        Debug.Log("Received inventory change event");
        MVGameControllerBase.EditModeUI.PlayerShopInventoryRepository.RefreshInventory(inventory, inventoryVersion);
    }

    private void OnLockHierarchyEvent(ExitGames.Client.Photon.EventData eventData)
    {
        worldNetwork.WorldObjectClientManagerNetwork.LockHierarchyProxy((int)eventData[(byte)MVParameterKeys.WorldObjectID], (int)eventData[(byte)MVParameterKeys.OwnerActorNr]);
    }

    private void OnUnregisterWorldObjectEvent(int worldObjectID)
    {
        worldNetwork.OnUnregisterWorldObject(worldObjectID);
    }

    private void OnUpdateWorldObjectEvent(ExitGames.Client.Photon.EventData photonEvent)
    {
        if (MVGameControllerBase.JoinState == MVJoinState.Playing)
        {
            int woID = (int)photonEvent[(byte)MVParameterKeys.WorldObjectID];
            NetworkTransformPackage networkTransformPackage = new NetworkTransformPackage();
            networkTransformPackage.position = TransformHelper.GetPosition(photonEvent.Parameters);
            networkTransformPackage.rotation = QuaternionCompression.ToQuaternion((byte[])photonEvent[(byte)MVParameterKeys.ByteRotation]);
            networkTransformPackage.timestamp = (int)photonEvent[(byte)MVParameterKeys.Timestamp];
            networkTransformPackage.packageType = (TransformPackageType)(byte)photonEvent[(byte)MVParameterKeys.TransformPackageType];
            if (networkTransformPackage.packageType != TransformPackageType.Teleport || !Teleport(woID, networkTransformPackage))
            {
                transformNetworkManager.AddTransformPackage(woID, networkTransformPackage);
            }
        }
    }

    private bool Teleport(int woID, NetworkTransformPackage package)
    {
        MVWorldObjectClient worldObject = WorldObjectClientManager.GetWorldObjectClient(woID);
        if (worldObject is MVAvatarLocal avatar)
        {
            return avatar.Teleport(package.position, package.rotation);
        }
        if (worldObject is MVBuildModeAvatarLocal)
        {
            worldObject.WorldPosition = package.position;
            worldObject.WorldRotation = package.rotation;
            return true;
        }
        return false;
    }

    private void OnWorldObjectRPCEvent(ExitGames.Client.Photon.EventData photonEvent)
    {
        if (MVGameControllerBase.JoinState == MVJoinState.Playing)
        {
            int id = (int)photonEvent[(byte)MVParameterKeys.WorldObjectID];
            if (WorldObjectClientManager.GetWorldObjectClient(id) == null)
            {
                Debug.LogError("Attempt to update world object, but object not registered in world");
                return;
            }
            int actorNumber = (int)photonEvent[(byte)MVParameterKeys.ActorNr];
            MVPlayer p = playerContainer[actorNumber];
            MVWorldObjectClient worldObjectClient = WorldObjectClientManager.GetWorldObjectClient(id);
            worldObjectClient.ReceivePackage(p, (Dictionary<object, object>)photonEvent[(byte)MVParameterKeys.WorldObjectRPCData]);
        }
    }

    private void OnTransferOwnershipEvent(ExitGames.Client.Photon.EventData photonEvent)
    {
        bool flag = (bool)photonEvent[(byte)MVParameterKeys.FinalizeTransform];
        int num = (int)photonEvent[(byte)MVParameterKeys.WorldObjectID];
        int ownerActorNr = (int)photonEvent[(byte)MVParameterKeys.OwnerActorNr];
        worldNetwork.WorldObjectClientManagerNetwork.TransferOwnershipProxy(num, ownerActorNr);
        if (flag)
        {
            MVWorldObjectClient worldObjectClient = WorldObjectClientManager.GetWorldObjectClient(num);
            if (worldObjectClient != null)
            {
                Vector3 position = TransformHelper.GetPosition(photonEvent.Parameters);
                Quaternion rotation = TransformHelper.GetRotation(photonEvent.Parameters);
                transformNetworkManager.RemoveNetworkObject(num);
                worldObjectClient.Position = position;
                worldObjectClient.Rotation = rotation;
            }
        }
    }

    private void OnUnregisterPrototypeEvent(int worldInventoryID)
    {
        worldNetwork.WorldInventory.RemovePrototype(worldInventoryID);
    }

    private void OnFriendRequestEvent(int friendID, int profileID, int friendProfileID)
    {
        Friends.AddFriend(friendID, profileID, friendProfileID, FriendStatus.Pending);
    }

    private void OnFriendUpdateEvent(int friendID, int profileID, FriendStatus status)
    {
        Friends.UpdateFriend(friendID, profileID, status);
    }

    private void OnAddLinkEvent(int fromID, int toID, int linkID)
    {
        Link link = new Link();
        link.outputWOID = fromID;
        link.inputWOID = toID;
        link.id = linkID;
        worldNetwork.AddLink(link);
        int num = LogicObjectManager.OnLinkAdded(link, MVGameControllerBase.WOCM);
        Debug.Log("reset count " + num);
    }

    private void OnRemoveLinkEvent(int linkID)
    {
        Link link = worldNetwork.RemoveLink(linkID);
        if (link != null)
        {
            int num = LogicObjectManager.OnLinkRemoved(link, MVGameControllerBase.WOCM);
            Debug.Log("reset count " + num);
        }
    }

    private void OnAddObjectLinkEvent(int fromID, int toID, int linkID)
    {
        ObjectLink objectLink = new ObjectLink();
        objectLink.objectConnectorWOID = fromID;
        objectLink.objectWOID = toID;
        objectLink.id = linkID;
        worldNetwork.AddObjectLink(objectLink);
    }

    private void OnRemoveObjectLinkEvent(int linkID)
    {
        worldNetwork.RemoveObjectLink(linkID);
    }

    private void OnTriggerBoxEnterEvent(int actorNr, int worldObjectID)
    {
        if (WorldObjectClientManager.GetWorldObjectClient(worldObjectID) == null)
        {
            Debug.LogError("OnTriggerBoxEnterEvent received, but worldObjectID: " + worldObjectID + " does not exist");
        }
        else if (WorldObjectClientManager.GetWorldObjectClient(worldObjectID) is MVTriggerBox)
        {
            MVTriggerBox mVTriggerBox = (MVTriggerBox)WorldObjectClientManager.GetWorldObjectClient(worldObjectID);
            mVTriggerBox.OnEnter(playerContainer[actorNr]);
        }
        else
        {
            Debug.LogError("OnTriggerBoxStayBegin received, but worldObjectID: " + worldObjectID + " is not a triggerbox or a togglebox");
        }
    }

    private void OnTriggerBoxExitEvent(int actorNr, int worldObjectID)
    {
        if (WorldObjectClientManager.GetWorldObjectClient(worldObjectID) == null)
        {
            Debug.LogError("OnTriggerBoxExitEvent received, but worldObjectID: " + worldObjectID + " does not exist");
        }
        else if (WorldObjectClientManager.GetWorldObjectClient(worldObjectID) is MVTriggerBox)
        {
            MVTriggerBox mVTriggerBox = (MVTriggerBox)WorldObjectClientManager.GetWorldObjectClient(worldObjectID);
            mVTriggerBox.OnExit(playerContainer[actorNr]);
        }
        else
        {
            Debug.LogError("OnTriggerBoxStayBegin received, but worldObjectID: " + worldObjectID + " is not a triggerbox or a togglebox");
        }
    }

    private void OnTriggerBoxStayBegin(int worldObjectID, int instigatorId)
    {
        MVWorldObjectClient worldObjectClient = WorldObjectClientManager.GetWorldObjectClient(worldObjectID);
        if (worldObjectClient == null)
        {
            Debug.LogError("OnTriggerBoxStayBegin received, but worldObjectID: " + worldObjectID + " does not exist");
        }
        else if (worldObjectClient is ITriggerBoxEventsHandler triggerBoxEventsHandler)
        {
            triggerBoxEventsHandler.Enter(instigatorId);
        }
        else
        {
            Debug.LogError("OnTriggerBoxStayBegin received, but worldObjectID: " + worldObjectID + " is not a triggerbox or a togglebox");
        }
    }

    private void OnTriggerBoxStayEnd(int worldObjectID)
    {
        MVWorldObjectClient worldObjectClient = WorldObjectClientManager.GetWorldObjectClient(worldObjectID);
        if (worldObjectClient == null)
        {
            Debug.LogError("OnTriggerBoxStayEnd received, but worldObjectID: " + worldObjectID + " does not exist");
        }
        else if (worldObjectClient is ITriggerBoxEventsHandler triggerBoxEventsHandler)
        {
            triggerBoxEventsHandler.Exit();
        }
        else
        {
            Debug.LogError("OnTriggerBoxStayEnd received, but worldObjectID: " + worldObjectID + " is not a triggerbox or a togglebox");
        }
    }

    private void OnRemoveItemFromInventory(int itemID)
    {
        MVGameControllerBase.EditModeUI.PlayerShopInventoryRepository.RemoveItemFromInventory(itemID);
    }

    private void OnWoUniquePrototypeEvent(int woId, int worldInventoryId)
    {
        worldNetwork.WorldInventory.OnReplaceWoPrototype(woId, worldInventoryId);
    }

    public void ResetPlayer()
    {
        worldNetwork.WorldObjectClientManagerNetwork.ResetLocalWorldObject();
        GameCoinManager.Reset(this);
        playerContainer.LocalPlayer.ResetCheckpoint();
        GameStatCounterManager.RemoveStatsFromActor(playerContainer.LocalPlayer.ActorNr);
    }

    public void OnSetWorldObjectsToPurchasedEvent(int purchaseProfileId, int itemId)
    {
        worldNetwork.WorldObjectClientManagerNetwork.OnSetWorldObjectsToPurchasedEvent(purchaseProfileId, itemId);
    }

    public void OnTransferWorldObjectsToGroup(ExitGames.Client.Photon.EventData eventData)
    {
        int groupId = (int)eventData[(byte)MVParameterKeys.WorldObjectID];
        int[] worldObjectsToGroup = (int[])eventData[(byte)MVParameterKeys.WorldObjectIDs];
        worldNetwork.WorldObjectClientManagerNetwork.OnTransferWorldObjectsToGroupEvent(groupId, worldObjectsToGroup);
    }

    public MVWorldObjectClient OnCloneWorldObjectTree(ExitGames.Client.Photon.EventData eventData)
    {
        int[] array = (int[])eventData[(byte)MVParameterKeys.WorldObjectIDs];
        int ownerActorNumber = (int)eventData[(byte)MVParameterKeys.OwnerActorNr];
        int cloneLinkId = (int)eventData[(byte)MVParameterKeys.LinkID];
        int cloneObjectLinkId = (int)eventData[(byte)MVParameterKeys.ObjectLinkID];
        bool flag = (bool)eventData[(byte)MVParameterKeys.CloneToRootGroup];
        Debug.Log("CloneToRootGroup " + flag);
        int previewProfileOwnerId = (int)eventData[(byte)MVParameterKeys.PreviewProfileOwnerID];
        return worldNetwork.OnCloneWorldObjectTreeEvent(ownerActorNumber, previewProfileOwnerId, flag, array[0], array[1], cloneLinkId, cloneObjectLinkId);
    }

    public MVWorldObjectClient OnCloneWorldObjectTreePosition(ExitGames.Client.Photon.EventData eventData)
    {
        MVWorldObjectClient mVWorldObjectClient = OnCloneWorldObjectTree(eventData);
        mVWorldObjectClient.Position = TransformHelper.GetPosition(eventData.Parameters);
        mVWorldObjectClient.Rotation = TransformHelper.GetRotation(eventData.Parameters);
        return mVWorldObjectClient;
    }

    public void OnCloneTempWorldObjectWithOriginalReferenceEvent(ExitGames.Client.Photon.EventData eventData)
    {
        int[] array = (int[])eventData[(byte)MVParameterKeys.WorldObjectIDs];
        int num = array[0];
        MVWorldObjectClient worldObjectClient = WorldObjectClientManager.GetWorldObjectClient(num);
        bool flag = true;
        if (worldObjectClient.RunTimeData.ContainsObscuredKey("OriginalId"))
        {
            flag = false;
        }
        else
        {
            worldObjectClient.RunTimeData.SetObscuredType("OriginalId", (ObscuredInt)num);
        }
        OnCloneWorldObjectTreePosition(eventData);
        if (flag)
        {
            worldObjectClient.RunTimeData.RemoveObscuredKey("OriginalId");
        }
    }

    public void OnGetGameBatch(ExitGames.Client.Photon.EventData eventData)
    {
        if (!eventData.Parameters.ContainsKey((byte)MVParameterKeys.Data))
        {
            Debug.LogError("!eventData.Contains((byte)MVParameterKeys.Data");
            return;
        }
        int instigator = (int)eventData[(byte)MVParameterKeys.ActorNr];
        BytePacker bp = new BytePacker((byte[])eventData[(byte)MVParameterKeys.Data]);
        QueryType queryType = (QueryType)eventData[(byte)MVParameterKeys.QueryType];
        int queryId = -1;
        bool queryDataLeft = false;
        if (eventData.Parameters.ContainsKey((byte)MVParameterKeys.QueryId))
        {
            queryId = (int)eventData[(byte)MVParameterKeys.QueryId];
        }
        if (eventData.Parameters.ContainsKey((byte)MVParameterKeys.QueryDataLeft))
        {
            queryDataLeft = (bool)eventData[(byte)MVParameterKeys.QueryDataLeft];
        }
        gameDataQueryManager.HandleDataBatch(instigator, queryId, queryType, queryDataLeft, bp);
    }

    private void OnGameQueryReady(ExitGames.Client.Photon.EventData eventData)
    {
        int queryId = (int)eventData[(byte)MVParameterKeys.QueryId];
        gameDataQueryManager.OnGameQueryReady(queryId);
    }

    private void OnPostWinnerReportEvent()
    {
        IWinningCondition obj = null;
        if (WinningConditionManager.WinningConditionFound)
        {
            List<IWinningCondition> forfilledWinningConditions = WinningConditionManager.GetForfilledWinningConditions();
            if (forfilledWinningConditions.Count == 0)
            {
                Debug.Log("No winning condition found even though server reported game ended.");
                return;
            }
            if (forfilledWinningConditions.Count > 1)
            {
                Debug.LogError("Only 1 winning condition currently supported");
                return;
            }
            obj = forfilledWinningConditions[0];
        }
        else
        {
            Debug.Log("Round was reset without winning condition victory, this is probably due to new winning condition object being added or removed");
        }
        if (OnWinningConditionFulfilled != null)
        {
            OnWinningConditionFulfilled(obj);
        }
    }

    private IWinningCondition GetWinningCondition()
    {
        if (!WinningConditionManager.WinningConditionFound)
        {
            Debug.Log("Round was reset without winning condition victory, this is probably due to new winning condition object being added or removed");
            return null;
        }
        List<IWinningCondition> forfilledWinningConditions = WinningConditionManager.GetForfilledWinningConditions();
        if (forfilledWinningConditions.Count > 1)
        {
            Debug.LogError("Only 1 winning condition currently supported");
            throw new NotImplementedException();
        }
        if (forfilledWinningConditions.Count == 0)
        {
            Debug.LogError("No winning condition found even though server reported game ended.");
            return null;
        }
        return forfilledWinningConditions[0];
    }

    private void OnCollectiblePickedUp(ExitGames.Client.Photon.EventData photonEvent)
    {
        int actorNr = (int)photonEvent[(byte)MVParameterKeys.ActorNr];
        int id = (int)photonEvent[(byte)MVParameterKeys.WorldObjectID];
        MVWorldObjectClient worldObjectClient = WorldObjectClientManager.GetWorldObjectClient(id);
        if (worldObjectClient != null)
        {
            if (worldObjectClient is MVCollectible)
            {
                (worldObjectClient as MVCollectible).OnPickup(actorNr);
            }
            else
            {
                Debug.LogError("Attempt to call WO that is not collectible, OnCollectiblePickedUpEvent");
            }
        }
    }

    private void OnGetActiveAvatarResponse(int woid)
    {
        if (OnActiveAvatar != null)
        {
            OnActiveAvatar(woid);
        }
    }

    public void OnSetTeamEvent(int actorNr, MVTeam team)
    {
        if (!playerContainer.ContainsKey(actorNr))
        {
            Debug.LogError("!Players.ContainsKey(actorNr): " + actorNr);
        }
        if (playerContainer.ContainsKey(actorNr) && team != playerContainer.GetPlayerUnsafe(actorNr).Team)
        {
            GameStatCounterManager.RemoveTeamScoreOnActorLeave(actorNr, playerContainer.GetPlayerUnsafe(actorNr).Team);
        }
        playerContainer.UpdateTeam(actorNr, team);
        GameStatCounterManager.RemoveStatsFromActor(actorNr);
        if (playerContainer.LocalPlayer.ActorNr == actorNr && MVGameControllerBase.Game.IsPlaying)
        {
            MVGameControllerBase.Game.ResetPlayer();
        }
    }

    public void OnGetItemCategories(Dictionary<object, object> outData)
    {
        if (outData == null)
        {
            Debug.LogError("OnDBQueryResponse: outData is null");
        }
        Dictionary<string, int> dictionary = new Dictionary<string, int>();
        foreach (object key in outData.Keys)
        {
            dictionary.Add((string)outData[(int)key], (int)key);
        }
        ItemCategories = new ItemCategories(dictionary);
    }

    public void OnGetPlanetOwnershipTypes(Dictionary<object, object> outData)
    {
        if (outData == null)
        {
            Debug.LogError("OnDBQueryResponse: outData is null");
        }
        foreach (object key in outData.Keys)
        {
            PlayerRepository.PlanetOwnershipTypes.Add((int)key, (string)outData[(int)key]);
        }
    }

    private void OnInventoryResultSetResponse(Dictionary<object, object> outData)
    {
        if (MVGameControllerBase.EditModeUI.PlayerShopInventoryRepository == null)
        {
            MVGameControllerBase.EditModeUI.PlayerShopInventoryRepository = new PlayerShopInventoryRepository();
        }
        foreach (int key in outData.Keys)
        {
            Dictionary<object, object> dictionary = (Dictionary<object, object>)outData[key];
            InventoryItem inventoryItem = new InventoryItem(key, dictionary);
            if (!inventoryItem.isDeleted)
            {
                inventoryItem.slotPosition = (int)dictionary[(byte)DBQueryKeys.SlotIndex];
                MVGameControllerBase.EditModeUI.PlayerShopInventoryRepository.AddItemToInventory(inventoryItem);
            }
            itemBusinessLogic.AddItemWithNoData(key, inventoryItem.resellable, inventoryItem.itemCategoryID, inventoryItem.itemTypeID, inventoryItem.name);
        }
    }

    private void OnShopInventoryResultSetResponse(Dictionary<object, object> outData, bool isDone)
    {
        if (MVGameControllerBase.EditModeUI.PlayerShopInventoryRepository == null)
        {
            MVGameControllerBase.EditModeUI.PlayerShopInventoryRepository = new PlayerShopInventoryRepository();
        }
        MVGameControllerBase.EditModeUI.PlayerShopInventoryRepository.AddShopItems(outData, isDone);
    }

    private void OnAvatarShopInventoryResultSetResponse(Dictionary<object, object> outData)
    {
        foreach (int key in outData.Keys)
        {
            AvatarRepositoryItem item = new AvatarRepositoryItem(outData, key);
            AvatarShopRepository.AddItem(item);
        }
    }

    public void OnAddItemToInventory(Dictionary<byte, object> returnValues, short returnCode)
    {
        if (returnCode == -1)
        {
            Debug.LogWarning("Failed to add to inventory. This is probably because world object was deleted before operation req reached server.");
            MVGameControllerBase.EditModeUI.PlayerShopInventoryRepository.FailedToAddItem();
            return;
        }
        int id = (int)returnValues[(byte)MVParameterKeys.WorldObjectID];
        InventoryItem inventoryItem = new InventoryItem(returnValues);
        MVGameControllerBase.EditModeUI.PlayerShopInventoryRepository.AddItemToInventory(inventoryItem);
        itemBusinessLogic.AddItemWithNoData(inventoryItem.itemID, inventoryItem.resellable, inventoryItem.itemCategoryID, inventoryItem.itemTypeID, inventoryItem.name);
        WorldObjectClientManager.GetWorldObjectClient(id).TraverseRecursiveTail((MVWorldObjectClient wo) =>
        {
            wo.ItemId = (int)returnValues[(byte)MVParameterKeys.ItemID];
        });
    }

    public void OnAddWorldObjectToInventoryResponseDev(int returnCode, int worldObjectID, int itemID)
    {
        string empty = string.Empty;
        empty = ((returnCode != 0) ? "Item not added to inventory" : ("Successfully added model to your inventory. ItemID is: " + itemID));
        if (OnAddWorldObjectToInventoryCallbackDev != null)
        {
            OnAddWorldObjectToInventoryCallbackDev(empty);
        }
    }

    public void OnOperationResponse(OperationResponse operationResponse)
    {
        operationResponseHandling.HandleOperationResponse(operationResponse);
        operationRequests.TryRemovePendingOperation((MVOperationCodes)operationResponse.OperationCode);
    }

    public void OnStatusChanged(StatusCode statusCode)
    {
        statusChangedHandling.OnStatusChanged(statusCode);
    }

    public void OnEvent(ExitGames.Client.Photon.EventData eventData)
    {
        eventHandling.OnEvent(eventData);
    }

    private void HandleGameSnapshotData(BytePacker bytePacker, QueryType queryType, bool dataLeft)
    {
        if (gameDataQuery == null)
        {
            gameDataQuery = new GameDataQueryManager.GameDataQuery(bytePacker, playerContainer.LocalPlayer.ActorNr, queryType);
        }
        else
        {
            gameDataQuery.AddGameDataQuery(new GameDataQueryManager.GameDataQuery(bytePacker, playerContainer.LocalPlayer.ActorNr, queryType));
        }
        if (!dataLeft)
        {
            eventHandling.CacheEvents = true;
            StatHatWrapper.Count("GameSnapshotDataReceived", 1);
            Coroutines.Start(WaitForFrames.WithCallback(3, CreateGame));
        }
    }

    private void CreateGame()
    {
        WorldNetwork worldNetwork = this.worldNetwork;
        worldNetwork.InitializedGameQueryData = (EventHandler<InitializedGameQueryDataEventArgs>)Delegate.Combine(worldNetwork.InitializedGameQueryData, new EventHandler<InitializedGameQueryDataEventArgs>(OnGameCreated));
        this.worldNetwork.CreateGameWorldFromQueryData(gameDataQuery.GetBytePacker(), gameDataQuery.InstigatorActorNumber);
        gameDataQuery = null;
    }

    private void OnGameCreated(object sender, InitializedGameQueryDataEventArgs initializedGameQueryDataEventArgs)
    {
        WorldNetwork worldNetwork = this.worldNetwork;
        worldNetwork.InitializedGameQueryData = (EventHandler<InitializedGameQueryDataEventArgs>)Delegate.Remove(worldNetwork.InitializedGameQueryData, new EventHandler<InitializedGameQueryDataEventArgs>(OnGameCreated));
        Coroutines.Start(WaitForFrames.WithCallback(1, eventHandling.UncacheEventsFromJoin));
    }

    private void OnLevelChanged(int actorNr, int level)
    {
        Debug.Log("MVNetworkGame.OnLevelChanged");
        playerContainer.GetPlayerUnsafe(actorNr).Level = level;
    }

    private void OnSetSayChatBubbleVisible(int actorNr, bool visible)
    {
        if (SayChatBubbleVisibilityManager.OnSayChatIndicatorVisibilityChange != null)
        {
            SayChatBubbleVisibilityManager.OnSayChatIndicatorVisibilityChange(actorNr, visible);
        }
    }

    private void LoadModeGui()
    {
        MVGameControllerBase.LevelLoader.LoadScenes(MVGameControllerBase.GameSessionData.gameMode, MVGameControllerBase.IsTouristSession, MVGameControllerBase.WebPlayAsTouch, operationRequests.Syncronize);
    }

    public void DebugReturn(DebugLevel level, string debug)
    {
        switch (level)
        {
        case DebugLevel.ERROR:
            Debug.LogError(debug);
            break;
        case DebugLevel.WARNING:
            Debug.LogWarning(debug);
            break;
        case DebugLevel.INFO:
            Debug.Log(debug);
            break;
        default:
            Debug.Log(debug);
            break;
        }
    }
}
