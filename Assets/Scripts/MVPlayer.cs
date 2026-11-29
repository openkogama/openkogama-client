using System;
using MV.Common;
using MV.WorldObject;
using MV.WorldObject.GamePassSystem;
using MV.WorldObject.MetaData;
using MV.WorldObject.SpawnRoles;
using MV.WorldObject.Subscription;
using UnityEngine.Events;

public class MVPlayer
{
    private int checkpointWOID;
    protected PlayerPlanetDataRemote playerPlanetDataRemote;
    protected int level;
    public Action OnGoldAmountChange;
    public UnityAction<int> OnLevelChanged;
    public UnityAction OnCheckpointReached;
    public UnityAction OnPause;
    public UnityAction OnResume;
    public UnityAction OnObserve;
    private PlayerGameState playerState;
    protected SpawnRolesManager spawnRolesManager;

    public int ProfileID { get; private set; }
    public bool IsTourist { get => default; }
    public int WoId { get => default; }
    public int ActorNr { get; private set; }
    public string RegionCode { get; private set; }
    public BuildTarget BuildTarget { get; private set; }
    public PlayerPlanetDataRemote PlayerPlanetDataRemote { get => default; set { } }
    public UserProfileData UserProfileData { get; private set; }
    public SubscriptionRulesWrapper SubscriptionRules { get; private set; }
    public bool IsSubscriber { get => default; }
    public PlayerGameState PlayerState { get => default; set { } }
    public bool IsReady { get => default; }
    public bool IsPlayerStateInWorld { get => default; }
    public int Level { get => default; set { } }
    public MVTeam Team { get; set; }
    public SpawnRolesManager SpawnRolesManager { get => default; }

    public MVPlayer(int actorNumber, int profileID, string regionCode, BuildTarget buildTarget, UserProfileData userProfileData, bool isReady, bool observer) { }
    public MVPlayer(int actorNumber, int profileID, int level, string regionCode, BuildTarget buildTarget, UserProfileData userProfileData, bool isReady, bool observer, PlayerPlanetDataRemote playerPlanetDataRemote) { }

    public void NotifyAvatarCreated(int id) { }
    public bool IsOnSameTeam(MVPlayer other) { return default; }
    public bool IsOnTeam(MVTeam otherTeam) { return default; }
    public bool IsOnSameTeam(MVWorldObjectClient wo) { return default; }
    public void SetCheckpoint(int woid) { }
    public MVCheckpoint GetCheckpoint() { return default; }
    public void ResetCheckpoint() { }
    public int GetGameStat(GameStatCounterType gameStatCounterType) { return default; }
    public void SetReady() { }
    public void SetupSpawnRoleManager(ISpawnRoleChangeHandler spawnRoleChangeHandler, SpawnRolesRuntimeData spawnRolesRuntimeData) { }
}
