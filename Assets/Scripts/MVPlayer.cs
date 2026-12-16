using System;
using System.Text.RegularExpressions;
using MV.Common;
using MV.WorldObject;
using MV.WorldObject.GamePassSystem;
using MV.WorldObject.MetaData;
using MV.WorldObject.SpawnRoles;
using MV.WorldObject.Subscription;
using UnityEngine;
using UnityEngine.Events;

public class MVPlayer
{
    private int checkpointWOID = -1;
    protected PlayerPlanetDataRemote playerPlanetDataRemote;
    protected int level = 1;
    public Action OnGoldAmountChange;
    public UnityAction<int> OnLevelChanged;
    public UnityAction OnCheckpointReached;
    public UnityAction OnPause;
    public UnityAction OnResume;
    public UnityAction OnObserve;
    private PlayerGameState playerState;
    protected SpawnRolesManager spawnRolesManager;

    public int ProfileID { get; private set; }
    public bool IsTourist => ProfileID == 0;
    public int WoId => spawnRolesManager.SpawnRoleId;
    public int ActorNr { get; private set; }
    public string RegionCode { get; private set; }
    public BuildTarget BuildTarget { get; private set; }

    public PlayerPlanetDataRemote PlayerPlanetDataRemote
    {
        get
        {
            return playerPlanetDataRemote;
        }
        set
        {
            playerPlanetDataRemote = value;
        }
    }

    public UserProfileData UserProfileData { get; private set; }
    public SubscriptionRulesWrapper SubscriptionRules { get; private set; }
    public bool IsSubscriber => SubscriptionRules != null && SubscriptionRules.HasBenefit(SubscriptionBenefit.Subscriber);

    public PlayerGameState PlayerState
    {
        get
        {
            return playerState;
        }
        set
        {
            if (value == playerState)
            {
                return;
            }
            playerState = value;
            switch (value)
            {
            case PlayerGameState.Paused:
                if (OnPause != null)
                {
                    OnPause();
                }
                break;
            case PlayerGameState.Normal:
                if (OnResume != null)
                {
                    OnResume();
                }
                break;
            case PlayerGameState.Observer:
                if (OnObserve != null)
                {
                    OnObserve();
                }
                break;
            }
        }
    }

    public bool IsReady => playerState == PlayerGameState.Normal;
    public bool IsPlayerStateInWorld => playerState == PlayerGameState.Normal || playerState == PlayerGameState.Paused;

    public int Level
    {
        get
        {
            return level;
        }
        set
        {
            bool flag = level != value;
            level = value;
            if (flag && OnLevelChanged != null)
            {
                OnLevelChanged(level);
            }
        }
    }

    public MVTeam Team { get; set; }
    public SpawnRolesManager SpawnRolesManager => spawnRolesManager;

    public MVPlayer(int actorNumber, int profileID, string regionCode, BuildTarget buildTarget, UserProfileData userProfileData, bool isReady, bool observer)
    {
        Team = MVTeam.None;
        ActorNr = actorNumber;
        ProfileID = profileID;
        BuildTarget = buildTarget;
        UserProfileData = userProfileData;
        SubscriptionRules = new SubscriptionRulesWrapper(userProfileData.SubscriptionData.SubscriptionType);
        if (profileID <= 0)
        {
            string[] array = new Regex("(?<!^)(?=[A-Z])").Split(UserProfileData.UserName);
            if (array.Length > 1)
            {
                string text = MVLocalPlayerTourist.Adjectives.GetTypedValueOrDefault<string>(array[0], TM._("Tourist"));
                string text2 = MVLocalPlayerTourist.Nouns.GetTypedValueOrDefault<string>(array[1], string.Empty);
                UserProfileData.UserName = text + text2;
            }
        }
        RegionCode = regionCode;
        if (isReady)
        {
            PlayerState = PlayerGameState.Normal;
        }
        else if (observer)
        {
            PlayerState = PlayerGameState.Observer;
        }
    }

    public MVPlayer(int actorNumber, int profileID, int level, string regionCode, BuildTarget buildTarget, UserProfileData userProfileData, bool isReady, bool observer, PlayerPlanetDataRemote playerPlanetDataRemote)
        : this(actorNumber, profileID, regionCode, buildTarget, userProfileData, isReady, observer)
    {
        Level = level;
        PlayerPlanetDataRemote = playerPlanetDataRemote;
    }

    public void NotifyAvatarCreated(int id)
    {
        spawnRolesManager.OnAvatarCreated(id);
    }

    public bool IsOnSameTeam(MVPlayer other)
    {
        if (MVGameControllerBase.Game.TeamManager.TeamCount() <= 1)
        {
            return false;
        }
        return Team == other.Team;
    }

    public bool IsOnTeam(MVTeam otherTeam)
    {
        return Team == otherTeam;
    }

    public bool IsOnSameTeam(MVWorldObjectClient wo)
    {
        if (MVGameControllerBase.Game.TeamManager.TeamCount() <= 1)
        {
            return false;
        }
        ITeamInteractorNPC teamInteractorNPC = wo as ITeamInteractorNPC;
        if (wo.OwnerActorNr == 0 && teamInteractorNPC != null)
        {
            return teamInteractorNPC.IsOnSameTeam(Team);
        }
        MVPlayer player = null;
        if (MVGameControllerBase.Game.MVPlayerContainer.TryGetValue(wo.OwnerActorNr, out player))
        {
            return Team == player.Team;
        }
        return ActorNr == wo.OwnerActorNr;
    }

    public void SetCheckpoint(int woid)
    {
        if (MVGameControllerBase.WOCM.IsType(woid, WorldObjectType.CheckPoint))
        {
            checkpointWOID = woid;
            if (OnCheckpointReached != null)
            {
                OnCheckpointReached();
            }
            NotificationController.PushNotification(TM._("Reached new checkpoint!"));
        }
    }

    public MVCheckpoint GetCheckpoint()
    {
        if (checkpointWOID == -1)
        {
            return null;
        }
        if (MVGameControllerBase.WOCM.IsType(checkpointWOID, WorldObjectType.CheckPoint))
        {
            return MVGameControllerBase.WOCM.GetWorldObjectClient(checkpointWOID) as MVCheckpoint;
        }
        checkpointWOID = -1;
        return null;
    }

    public void ResetCheckpoint()
    {
        checkpointWOID = -1;
    }

    public int GetGameStat(GameStatCounterType gameStatCounterType)
    {
        return MVGameControllerBase.Game.GameStatCounterManager.GetActorCount(gameStatCounterType, Team, ActorNr);
    }

    public void SetReady()
    {
        if (playerState == PlayerGameState.Normal)
        {
            Debug.LogError("Player already ready");
        }
        PlayerState = PlayerGameState.Normal;
    }

    public void SetupSpawnRoleManager(ISpawnRoleChangeHandler spawnRoleChangeHandler, SpawnRolesRuntimeData spawnRolesRuntimeData)
    {
        spawnRolesManager = new SpawnRolesManager(spawnRoleChangeHandler, spawnRolesRuntimeData);
    }
}
