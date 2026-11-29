using System;
using System.Collections.Generic;
using Assets.Scripts.Network.Player.SpawnRoles.SpawnRoleData.Mediator;
using CodeStage.AntiCheat.ObscuredTypes;
using MV.Common;
using MV.WorldObject.GamePassSystem;
using MV.WorldObject.MetaData;
using MV.WorldObject.SpawnRoles;
using WorldObjectTypes.Avatar.Local;

public abstract class MVLocalPlayer : MVPlayer
{
    protected SpawnRolesMetaData spawnRolesMetaData;
    private PlayerPlanetData playerPlanetData;
    private BoostController boostController;
    private int defaultBodyWoId;
    private const int NrOfTimesDiedOffset = -3729;
    private ObscuredInt numberOfTimesDiedInRound;
    public Action OnInitializeLeveling;
    private readonly SpawnRoleDataMediator spawnRoleDataMediator;
    protected XPProgress xpProgress;
    private int planetOwnershipTypeID;
    private List<int> planetPermissionIDs;
    public XPProgress.OnXPProgressDataDelegate OnXPProgressData;
    protected int joinTime;
    protected const float respawnDuration = 4f;
    protected float respawnTime;
    protected const float reviveTimeout = 10f;
    private int oldLevel;

    public MVBody Body { get => default; }
    public int DefaultSpawnRoleId { get => default; }
    public SpawnRoleDataMediator SpawnRoleDataMediator { get => default; }
    public PlayerPlanetData PlayerPlanetData { get => default; set { } }
    public BoostController BoostController { get => default; private set { } }
    public WorldObjectUseRequirementTracker WorldObjectUseRequirementTracker { get; private set; }
    public int DefaultBodyWoId { get => default; }
    public int PlanetOwnershipTypeID { get => default; private set { } }
    public PlanetOwnershipType PlanetOwnership { get => default; }
    public List<PlanetPermissionType> PlanetPermissions { get => default; }
    public XPProgressData XPProgressData { get => default; }
    public int JoinTime { get => default; }
    public bool CanGetXPProgressData { get => default; }
    public float RespawnDuration { get => default; }
    public float RespawnTime { get => default; set { } }
    public float ReviveTimeout { get => default; }
    private MVAvatarLocal AvatarLocal { get => default; }
    public bool IsAdmin { get => default; }
    public bool IsChatLocked { get => default; }

    public MVLocalPlayer(int actorNumber, int profileID, string regionCode, int planetOwnershipTypeID, List<int> planetPermissionIDs, UserProfileData userProfileData) : base(default(int), default(int), default(string), default(BuildTarget), default(UserProfileData), default(bool), default(bool)) { }

    private void SpawnRoleModeOnOnChange(SpawnRoleModeType value) { }
    public void SetupPlayerWorldObjects(int defaultBodyWoId, SpawnRolesRuntimeData spawnRolesRuntimeData) { }
    public virtual void InitializeLeveling(InitialLevelData initialLevelData) { }
    public void SetSpawnRoleMetaData(SpawnRolesMetaData spawnRolesMetaData) { }
    public void SetActiveSpawnRole(int existingAvatarWoId) { }
    public void CreateSpawnRole(int avatarSpawnerWoId) { }
    public void CreateSpawnRoleFailed() { }
    private void SuspendCurrentSpawnRole() { }
    private void UnSuspendCurrentSpawnRole() { }
    public void AddXp(int currentPlayerXP, XPRewardType typeId, int xpDelta, int memberCount) { }
    protected void SendXpProgressEvent(XPProgressData xpProgressData) { }
    protected void OnLevelChangedLocal(int level) { }
    public virtual void Destroy() { }
    public bool IsPlaying() { return default; }
    public void DiedInRound() { }
    public bool HasDiedInRound() { return default; }
    public void RoundEnded() { }
    public bool IsAvatarDriving(MVVehicleBase vehicleBase) { return default; }
    public void SetLocalAvatarEarsState(bool activeState) { }
}
