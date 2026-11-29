using System;
using System.Collections.Generic;
using IngameController.MVEditor;
using MV.Common;
using UnityEngine;
using WorldObjectInteractionSystem.UseSystem;
using WorldObjectTypes.MVObjectTransparency;
using WorldObjectTypes.VehiclesBase.Shared;

public class PrefabPool : MonoBehaviour
{
    [SerializeField]
    private EnumPoolManager enumPoolManager;
    private static PrefabPool instance;
    [Header("World Objects")]
    [SerializeField]
    private ObjectPrefab mvFirePrefab;
    [SerializeField]
    private ObjectPrefab mvAndPrefab;
    [SerializeField]
    private GameObject mvLocalAvatarPrefab;
    [SerializeField]
    private GameObject mvRemoteAvatarPrefab;
    [SerializeField]
    private GameObject mvLocalAvatarBuildModePrefab;
    [SerializeField]
    private GameObject mvRemoteAvatarBuildModePrefab;
    [SerializeField]
    private GameObject mvPreviewAvatarPrefab;
    [SerializeField]
    private AdvancedGhostObject mvAdvancedGhostPrefab;
    [SerializeField]
    private MVBodyObject mvBodyPrefab;
    [SerializeField]
    private MVAvatarSpawnRoleCreatorObject mvAvatarSpawnRoleCreatorPrefab;
    [SerializeField]
    private VehicleBaseObject mvHamsterWheelPrefab;
    [SerializeField]
    private VehicleBaseObject mvHoverCraftPrefab;
    [SerializeField]
    private CollectTheItemDropOffObject collectTheItemDropOff;
    [SerializeField]
    private CollectTheItemObject collectTheItemCollectable;
    [SerializeField]
    private CollectTheItemLineObject collectTheItem;
    [SerializeField]
    private ObjectiveArrow collectTheItemDropOffArrow;
    [SerializeField]
    private VehicleBaseObject mvJetPackPrefab;
    [SerializeField]
    private VehicleBaseObject mvJetPackDeluxePrefab;
    [SerializeField]
    private ObjectPrefab mvBatteryPrefab;
    [SerializeField]
    private ObjectPrefab mvCameraSettingsPrefab;
    [SerializeField]
    private MVCollectibleObject mvCollectiblePrefab;
    [SerializeField]
    private MVCollectibleObject mvCollectibleFantaPrefab;
    [SerializeField]
    private ObjectPrefab mvCheckpointPrefab;
    [SerializeField]
    private ObjectPrefab mvExplosivesPrefab;
    [SerializeField]
    private ObjectPrefab mvFlagPrefab;
    [SerializeField]
    private ObjectPrefab mvGameCoinChestPrefab;
    [SerializeField]
    private MVGameCoinObject mvGameCoinPrefab;
    [SerializeField]
    private GameObject mvGhostPrefab;
    [SerializeField]
    private ObjectPrefab mvGoalPrefab;
    [SerializeField]
    private GameObject mvGhostInstancePrefab;
    [SerializeField]
    private ObjectPrefab mvGravityCubePrefab;
    [SerializeField]
    private ObjectPrefab mvNegatePrefab;
    [SerializeField]
    private MVPointLightObject mvPointLightPrefab;
    [SerializeField]
    private MVPressurePlateObject mvPressurePlatePrefab;
    [SerializeField]
    private ObjectPrefab mvPulseBoxPrefab;
    [SerializeField]
    private ObjectPrefab mvRandomBoxPrefab;
    [SerializeField]
    private ObjectPrefab mvRoundCubePrefab;
    [SerializeField]
    private ObjectPrefab mvSkyboxPrefab;
    [SerializeField]
    private ObjectPrefab mvSmokePrefab;
    [SerializeField]
    private SoundEmitterObject mvSoundEmitterPrefab;
    [SerializeField]
    private SoundEmitterObject mvGloablSoundEmitterPrefab;
    [SerializeField]
    private ObjectPrefab mvSpawnPointBluePrefab;
    [SerializeField]
    private ObjectPrefab mvSpawnPointGreenPrefab;
    [SerializeField]
    private ObjectPrefab mvSpawnPointRedPrefab;
    [SerializeField]
    private ObjectPrefab mvSpawnPointYellowPrefab;
    [SerializeField]
    private MVTextMsgObject mvTextMsgPrefab;
    [SerializeField]
    private ObjectPrefab mvTimeTriggerPrefab;
    [SerializeField]
    private ObjectPrefab mvToggleBoxPrefab;
    [SerializeField]
    private MVTriggerBoxObject mvTriggerBoxPrefab;
    [SerializeField]
    private GameObject mvMovingPlatformGroupPrefab;
    [SerializeField]
    private GameObject mvMovingPlatformNodePrefab;
    [SerializeField]
    private MVObjectEnablerObject mvObjectEnablerPrefab;
    [SerializeField]
    private ObjectPrefab mvKillLimitPrefab;
    [SerializeField]
    private ObjectPrefab mvOculusKillLimitPrefab;
    [SerializeField]
    private MVSentryGunObject mvSentryGunPrefab;
    [SerializeField]
    private ShootableButtonObject shootableButtonPrefab;
    [SerializeField]
    private GameObject mvTeleportGroupPrefab;
    [SerializeField]
    private MVTeleporterObject mvTeleporterPrefab;
    [SerializeField]
    private UseLeverObject useLeverPrefab;
    [SerializeField]
    private ObjectPrefab mvWaterPlanePrefab;
    [SerializeField]
    private WindTurbineObject windTurbinePrefab;
    [SerializeField]
    private MVCountingCubeObject mvCountingCubePrefab;
    [SerializeField]
    private TeleportAvatar teleportAvatarPrefab;
    [SerializeField]
    private SpawnerObject spawnerObject;
    [SerializeField]
    private ObjectPrefab timeAttackFlagPrefab;
    [SerializeField]
    private MVGamePointObject gamePointPrefab;
    [SerializeField]
    private TriggerCubePrefab triggerCubePrefab;
    [SerializeField]
    private ObjectPrefab teamEditorPrefab;
    [SerializeField]
    private ObjectPrefab gamePointChestPrefab;
    [SerializeField]
    private ObjectPrefab vehicleEnergyPrefab;
    [SerializeField]
    private ObjectPrefab doorPrefab;
    [SerializeField]
    private MVObjectTransparencyObject mvObjectTransparencyPrefab;
    [SerializeField]
    private GameObject muzzleEditNodePrefab;
    [Header("Game")]
    [SerializeField]
    [Space(20f)]
    private Material ghostMarkerMaterial;
    [SerializeField]
    private Material objectHiddenMaterial;
    [SerializeField]
    private SentryGunBeam iceBeamObject;
    [SerializeField]
    private SentryGunBeam fireBeamObject;
    [SerializeField]
    private StarDisplayObject starDisplayPrefab;
    [SerializeField]
    private RewardedAdDisplayObject rewardedAdDisplayPrefab;
    [SerializeField]
    private LevelDisplayCube levelDisplayPrefab;
    [SerializeField]
    private GameRankDisplayObject gameRankDisplayPrefab;
    [SerializeField]
    private GameCoinDisplayObject gameCoinDisplayPrefab;
    [SerializeField]
    private CubeModelChunkPrefab cubeModelChunkPrefab;
    [SerializeField]
    private Material blinkerDefaultMaterial;
    [Header("Pick up")]
    [SerializeField]
    [Space(20f)]
    private MVPickupItemBaseObject avatarCenterGunPrefab;
    [SerializeField]
    private MVPickupItemBaseObject avatarImpulseGunPrefab;
    [SerializeField]
    private MVPickupItemBaseObject avatarHealthPrefab;
    [SerializeField]
    private MVPickupItemBaseObject avatarBazookaPrefab;
    [SerializeField]
    private MVPickupItemBaseObject avatarRailGunPrefab;
    [SerializeField]
    private MVPickupItemBaseObject avatarMutantPrefab;
    [SerializeField]
    private MVPickupItemBaseObject avatarSwordPrefab;
    [SerializeField]
    private MVPickupItemBaseObject avatarMeleeWeaponPrefab;
    [SerializeField]
    private MVPickupItemBaseObject avatarShotgunPrefab;
    [SerializeField]
    private MVPickupItemBaseObject avatarFlamethrowerPrefab;
    [SerializeField]
    private MVPickupItemBaseObject avatarCubeGunPrefab;
    [SerializeField]
    private MVPickupItemBaseObject avatarNinjaRunPrefab;
    [SerializeField]
    private MVPickupItemBaseObject avatarSixShooterPrefab;
    [SerializeField]
    private MVPickupItemBaseObject avatarDoubleSixShooterPrefab;
    [SerializeField]
    private MVPickupItemBaseObject avatarThrowingStarPrefab;
    [SerializeField]
    private MVPickupItemBaseObject avatarMultiThrowingStarPrefab;
    [SerializeField]
    private MVPickupItemBaseObject avatarMouseGunPrefab;
    [SerializeField]
    private MVPickupItemBaseObject avatarGrowthGunPrefab;
    [SerializeField]
    private MVPickupItemBaseObject avatarMousePackPrefab;
    [SerializeField]
    private MVPickupItemBaseObject avatarGrowthPackPrefab;
    [SerializeField]
    private MVPickupItemBaseObject avatarHealRayPrefab;
    [SerializeField]
    private MVPickupItemBaseObject avatarCostumePrefab;
    [SerializeField]
    private MVPickupItemBaseObject avatarCustomGunPrefab;
    [Header("Avatar item pick up")]
    [SerializeField]
    [Space(20f)]
    private GameObject avatarItemCenterGun;
    [SerializeField]
    private GameObject avatarItemImpulseGun;
    [SerializeField]
    private GameObject avatarItemLaserPointer;
    [SerializeField]
    private GameObject avatarItemBazooka;
    [SerializeField]
    private GameObject avatarItemHand;
    [SerializeField]
    private GameObject avatarItemRailGun;
    [SerializeField]
    private GameObject avatarItemSword;
    [SerializeField]
    private GameObject avatarItemMeleeWeapon;
    [SerializeField]
    private GameObject avatarItemShotgun;
    [SerializeField]
    private GameObject avatarItemFlamethrower;
    [SerializeField]
    private GameObject avatarItemCubeGun;
    [SerializeField]
    private GameObject avatarItemSixShooter;
    [SerializeField]
    private GameObject avatarItemDoubleSixShooter;
    [SerializeField]
    private GameObject avatarItemThrowingStar;
    [SerializeField]
    private GameObject avatarItemMultiThrowingStar;
    [SerializeField]
    private GameObject avatarItemGrowthGun;
    [SerializeField]
    private GameObject avatarItemMouseGun;
    [SerializeField]
    private GameObject avatarItemSlapGun;
    [SerializeField]
    private GameObject avatarItemCollectTheItem;
    [SerializeField]
    private GameObject avatarItemHealRay;
    [SerializeField]
    private GameObject avatarItemCostume;
    [SerializeField]
    private GameObject avatarItemCustomGun;
    [Header("Avatar modifier")]
    [SerializeField]
    [Space(20f)]
    private AvatarModifier shieldModifier;
    [Header("Particles")]
    [SerializeField]
    [Space(20f)]
    private GameObject particleCFX_GroundAura;
    [SerializeField]
    private ParticleSystem particleCubeDust;
    [SerializeField]
    private ParticleSystem particleCubeDustDestroyed;
    [SerializeField]
    private ParticleSystem particleExplosion;
    [SerializeField]
    private ParticleSystem particleFluffySmoke;
    [SerializeField]
    private ParticleSystem goldExplosion;
    [SerializeField]
    private ParticleSystem poisonParticles;
    [SerializeField]
    private ParticleSystem collectTheItemParticles;
    [SerializeField]
    private ParticleSystem healingParticles;
    [Header("Logic object prefabs")]
    [SerializeField]
    [Space(20f)]
    private GameObject logicInputConnectorPrefab;
    [SerializeField]
    private GameObject logicOutputConnectorPrefab;
    [SerializeField]
    private GameObject logicObjectConnectorPrefab;
    [SerializeField]
    private LinkObjectScript linkObject;
    [SerializeField]
    private ObjectLinkObjectScript objectLinkObject;
    [SerializeField]
    private Material logicCubeConnectorRedMaterial;
    [SerializeField]
    private Material logicCubeConnectorRedSelectedMaterial;
    [SerializeField]
    private Material logicCubeConnectorBlueMaterial;
    [SerializeField]
    private Material logicCubeConnectorBlueSelectedMaterial;
    [Header("GUI")]
    [SerializeField]
    [Space(20f)]
    private Texture2D avatarAccessoryMoveIcon;
    [SerializeField]
    private GameObject drawPlaneObject;
    [SerializeField]
    private Material modelConstraintsMaterial;
    [Header("UGUI")]
    [SerializeField]
    [Space(20f)]
    private AvatarInputControllerTouchSettings avatarInputControllerTouchSettings;
    [SerializeField]
    private Texture2D crosshairCursor;
    [SerializeField]
    private MaterialButtonTextureGenerator materialButtonTextureGenerator;
    [SerializeField]
    private InsertCursor insertCursor;
    [SerializeField]
    private ChatBubble chatBubble;
    [SerializeField]
    private Material roundedRectangleMaterial;
    [Header("TextBubbleContent")]
    [SerializeField]
    private RectTransform editCornerHelpText;
    [SerializeField]
    private RectTransform editEdgeHelpText;
    [SerializeField]
    private RectTransform editFaceHelpText;
    [Header("Cameras")]
    [Header("Editor")]
    [SerializeField]
    [Space(20f)]
    [Space(20f)]
    private Material cellCursorErrorMaterial;
    [SerializeField]
    private Material cellCursorMaterial;
    [SerializeField]
    private Material modelCubeSpaceMaterial;
    [SerializeField]
    private Material cursor2dEdgeMaterial;
    [SerializeField]
    private Material cursor2dCornerMaterial;
    [SerializeField]
    private Material cursorMaterial;
    [SerializeField]
    private Material cursorCornerMaterial;
    [SerializeField]
    private Material cursorNoneMaterial;
    [SerializeField]
    private Material insertPreviewMaterial;
    [SerializeField]
    private Material previewBoxMaterial;
    [SerializeField]
    private Material selectBoxMaterial;
    [SerializeField]
    private SphereVolumeIndicator rangeVisualizationObject;
    [SerializeField]
    private LineRangeIndicator lineRangeIndicator;
    [SerializeField]
    private AdvancedGhostIcon ghostEditorIconObject;
    [SerializeField]
    private Material indentMaterial;
    [SerializeField]
    private TransformGizmo transformGizmo;
    [Header("Touch")]
    [SerializeField]
    [Space(20f)]
    public GameObject touchDetectionHandlerPrefab;
    private Dictionary<AvatarItemType, EquipableData> pickupPrefabLUT;
    private Dictionary<MVJetPack.JetPackType, VehicleBaseObject> jetPackPrefabLUT;
    private Dictionary<bool, EquipableData> meleeWeaponPrefabLUT;

    public EnumPoolManager EnumPoolManager { get => default; }
    public static PrefabPool Instance { get => default; }
    public ObjectPrefab MVAvatarSpawnRoleCreatorPrefab { get => default; }
    public ObjectPrefab MVFirePrefab { get => default; }
    public ObjectPrefab MVAndPrefab { get => default; }
    public GameObject MVLocalAvatarPrefab { get => default; }
    public GameObject MVRemoteAvatarPrefab { get => default; }
    public GameObject MVAvatarLocalBuildModePrefab { get => default; }
    public GameObject MVAvatarRemoteBuildModePrefab { get => default; }
    public GameObject MVPreviewAvatarPrefab { get => default; }
    public AdvancedGhostObject MVAdvancedGhostPrefab { get => default; }
    public MVBodyObject MVBodyPrefab { get => default; }
    public VehicleBaseObject MVHamsterWheelPrefab { get => default; }
    public VehicleBaseObject MVHoverCraftPrefab { get => default; }
    public CollectTheItemDropOffObject CollectTheItemDropOffPrefab { get => default; }
    public CollectTheItemObject CollectTheItemCollectablePrefab { get => default; }
    public CollectTheItemLineObject CollectTheItemPrefab { get => default; }
    public ObjectiveArrow CollectTheItemDropOffArrowPrefab { get => default; }
    public VehicleBaseObject MVJetPackPrefab { get => default; }
    public VehicleBaseObject MVJetPackDeluxePrefab { get => default; }
    public ObjectPrefab MVBatteryPrefab { get => default; }
    public ObjectPrefab MVCameraSettingsPrefab { get => default; }
    public ObjectPrefab TeamEditorPrefab { get => default; }
    public MVCollectibleObject MVCollectiblePrefab { get => default; }
    public MVCollectibleObject MVCollectibleFantaPrefab { get => default; }
    public ObjectPrefab MVCheckpointPrefab { get => default; }
    public ObjectPrefab MVExplosivesPrefab { get => default; }
    public ObjectPrefab MVFlagPrefab { get => default; }
    public ObjectPrefab MVGameCoinChestPrefab { get => default; }
    public MVGameCoinObject MVGameCoinPrefab { get => default; }
    public GameObject MVGhostPrefab { get => default; }
    public ObjectPrefab MVGoalPrefab { get => default; }
    public GameObject MVGhostInstancePrefab { get => default; }
    public ObjectPrefab MVGravityCubePrefab { get => default; }
    public ObjectPrefab MVNegatePrefab { get => default; }
    public MVPointLightObject MVPointLightPrefab { get => default; }
    public MVPressurePlateObject MVPressurePlatePrefab { get => default; }
    public ObjectPrefab MVPulseBoxPrefab { get => default; }
    public ObjectPrefab MVRandomBoxPrefab { get => default; }
    public ObjectPrefab MVRoundCubePrefab { get => default; }
    public ObjectPrefab MVSkyboxPrefab { get => default; }
    public ObjectPrefab MVSmokePrefab { get => default; }
    public SoundEmitterObject MVSoundEmitterPrefab { get => default; }
    public SoundEmitterObject MVGlobalSoundEmitterPrefab { get => default; }
    public ObjectPrefab MVSpawnPointBluePrefab { get => default; }
    public ObjectPrefab MVSpawnPointGreenPrefab { get => default; }
    public ObjectPrefab MVSpawnPointRedPrefab { get => default; }
    public ObjectPrefab MVSpawnPointYellowPrefab { get => default; }
    public MVTextMsgObject MVTextMsgPrefab { get => default; }
    public ObjectPrefab MVTimeTriggerPrefab { get => default; }
    public ObjectPrefab MVToggleBoxPrefab { get => default; }
    public MVTriggerBoxObject MVTriggerBoxPrefab { get => default; }
    public GameObject MVMovingPlatformGroupPrefab { get => default; }
    public GameObject MVMovingPlatformNodePrefab { get => default; }
    public MVObjectEnablerObject MVObjectEnablerPrefab { get => default; }
    public ObjectPrefab MVKillLimitPrefab { get => default; }
    public ObjectPrefab MVOculusKillLimitPrefab { get => default; }
    public MVSentryGunObject MVSentryGunPrefab { get => default; }
    public ShootableButtonObject ShootableButtonPrefab { get => default; }
    public GameObject MVTeleportGroupPrefab { get => default; }
    public MVTeleporterObject MVTeleporterPrefab { get => default; }
    public UseLeverObject UseLeverPrefab { get => default; }
    public ObjectPrefab MVWaterPlanePrefab { get => default; }
    public WindTurbineObject WindTurbinePrefab { get => default; }
    public MVCountingCubeObject MVCountingCubePrefab { get => default; }
    public TeleportAvatar TeleportAvatarPrefab { get => default; }
    public SpawnerObject SpawnerObjectPrefab { get => default; }
    public ObjectPrefab TimeAttackFlagPrefab { get => default; }
    public MVGamePointObject GamePointPrefab { get => default; }
    public ObjectPrefab GamePointChestPrefab { get => default; }
    public ObjectPrefab VehicleEnergyPrefab { get => default; }
    public ObjectPrefab DoorPrefab { get => default; }
    public TriggerCubePrefab TriggerCubePrefab { get => default; }
    public MVObjectTransparencyObject MVObjectTransparencyPrefab { get => default; }
    public GameObject MuzzleEditNodePrefab { get => default; }
    public Material GhostMarkerMaterial { get => default; }
    public Material ObjectHiddenMaterial { get => default; }
    public SentryGunBeam IceBeamObject { get => default; }
    public SentryGunBeam FireBeamObject { get => default; }
    public StarDisplayObject StarDisplayPrefab { get => default; }
    public RewardedAdDisplayObject RewardedAdDisplayPrefab { get => default; }
    public LevelDisplayCube LevelDisplayPrefab { get => default; }
    public GameRankDisplayObject GameRankDisplayPrefab { get => default; }
    public GameCoinDisplayObject GameCoinDisplayPrefab { get => default; }
    public CubeModelChunkPrefab CubeModelChunkPrefab { get => default; }
    public Material BlinkerDefaultMaterial { get => default; }
    public MVPickupItemBaseObject AvatarCenterGunPrefab { get => default; }
    public MVPickupItemBaseObject AvatarImpulseGunPrefab { get => default; }
    public MVPickupItemBaseObject AvatarHealthPrefab { get => default; }
    public MVPickupItemBaseObject AvatarBazookaPrefab { get => default; }
    public MVPickupItemBaseObject AvatarRailGunPrefab { get => default; }
    public MVPickupItemBaseObject AvatarMutantPrefab { get => default; }
    public MVPickupItemBaseObject AvatarShotgunPrefab { get => default; }
    public MVPickupItemBaseObject AvatarSwordPrefab { get => default; }
    public MVPickupItemBaseObject AvatarMeleeWeaponPrefab { get => default; }
    public MVPickupItemBaseObject AvatarFlamethrowerPrefab { get => default; }
    public MVPickupItemBaseObject AvatarCubeGunPrefab { get => default; }
    public MVPickupItemBaseObject AvatarNinjaRunPrefab { get => default; }
    public MVPickupItemBaseObject AvatarSixShooterPrefab { get => default; }
    public MVPickupItemBaseObject AvatarDoubleSixShooterPrefab { get => default; }
    public MVPickupItemBaseObject AvatarThrowingStarPrefab { get => default; }
    public MVPickupItemBaseObject AvatarMultiThrowingStarPrefab { get => default; }
    public MVPickupItemBaseObject AvatarMouseGunPrefab { get => default; }
    public MVPickupItemBaseObject AvatarGrowthGunPrefab { get => default; }
    public MVPickupItemBaseObject AvatarMousePackPrefab { get => default; }
    public MVPickupItemBaseObject AvatarGrowthPackPrefab { get => default; }
    public MVPickupItemBaseObject AvatarHealRayPrefab { get => default; }
    public MVPickupItemBaseObject AvatarCostumePrefab { get => default; }
    public MVPickupItemBaseObject AvatarCustomGunPrefab { get => default; }
    public GameObject AvatarItemCenterGun { get => default; }
    public GameObject AvatarItemImpulseGun { get => default; }
    public GameObject AvatarItemLaserPointer { get => default; }
    public GameObject AvatarItemBazooka { get => default; }
    public GameObject AvatarItemHand { get => default; }
    public GameObject AvatarItemRailGun { get => default; }
    public GameObject AvatarItemSword { get => default; }
    public GameObject AvatarItemMeleeWeapon { get => default; }
    public GameObject AvatarItemShotgun { get => default; }
    public GameObject AvatarItemFlamethrower { get => default; }
    public GameObject AvatarItemCubeGun { get => default; }
    public GameObject AvatarItemSixShooter { get => default; }
    public GameObject AvatarItemDoubleSixShooter { get => default; }
    public GameObject AvatarItemThrowingStar { get => default; }
    public GameObject AvatarItemMultiThrowingStar { get => default; }
    public GameObject AvatarItemGrowthGun { get => default; }
    public GameObject AvatarItemMouseGun { get => default; }
    public GameObject AvatarItemSlapGun { get => default; }
    public GameObject AvatarItemCollectTheItem { get => default; }
    public GameObject AvatarItemHealRay { get => default; }
    public GameObject AvatarItemCostume { get => default; }
    public GameObject AvatarItemCustomGun { get => default; }
    public AvatarModifier ShieldModifier { get => default; }
    public GameObject ParticleCFX_GroundAura { get => default; }
    public ParticleSystem ParticleCubeDust { get => default; }
    public ParticleSystem ParticleCubeDustDestroyed { get => default; }
    public ParticleSystem ParticleExplosion { get => default; }
    public ParticleSystem ParticleFluffySmoke { get => default; }
    public ParticleSystem GoldExplosion { get => default; }
    public ParticleSystem PoisonParticles { get => default; }
    public ParticleSystem CollectTheItemParticles { get => default; }
    public ParticleSystem HealingParticles { get => default; }
    public GameObject LogicInputConnectorPrefab { get => default; }
    public GameObject LogicOutputConnectorPrefab { get => default; }
    public GameObject LogicObjectConnectorPrefab { get => default; }
    public LinkObjectScript LinkObject { get => default; }
    public ObjectLinkObjectScript ObjectLinkObject { get => default; }
    public Material LogicCubeConnectorRedMaterial { get => default; }
    public Material LogicCubeConnectorRedSelectedMaterial { get => default; }
    public Material LogicCubeConnectorBlueMaterial { get => default; }
    public Material LogicCubeConnectorBlueSelectedMaterial { get => default; }
    public Texture2D AvatarAccessoryMoveIcon { get => default; }
    public GameObject DrawPlaneObject { get => default; }
    public Material ModelConstraintsMaterial { get => default; }
    public AvatarInputControllerTouchSettings AvatarInputControllerTouchSettings { get => default; }
    public Texture2D CrosshairCursor { get => default; }
    public MaterialButtonTextureGenerator MaterialButtonTextureGenerator { get => default; }
    public InsertCursor InsertCursor { get => default; }
    public ChatBubble ChatBubble { get => default; }
    public Material RoundedRectangleMaterial { get => default; }
    public Material CellCursorErrorMaterial { get => default; }
    public Material CellCursorMaterial { get => default; }
    public Material ModelCubeSpaceMaterial { get => default; }
    public Material Cursor2dEdgeMaterial { get => default; }
    public Material Cursor2dCornerMaterial { get => default; }
    public Material CursorMaterial { get => default; }
    public Material CursorCornerMaterial { get => default; }
    public Material CursorNoneMaterial { get => default; }
    public Material InsertPreviewMaterial { get => default; }
    public Material PreviewBoxMaterial { get => default; }
    public Material SelectBoxMaterial { get => default; }
    public SphereVolumeIndicator RangeVisualizationObject { get => default; }
    public LineRangeIndicator LineRangeIndicator { get => default; }
    public AdvancedGhostIcon GhostEditorIconObject { get => default; }
    public Material IndentMaterial { get => default; }
    public TransformGizmo TransformGizmo { get => default; }
    public static Dictionary<AvatarItemType, EquipableData> PickupPrefabLUT { get => default; }
    public static Dictionary<MVJetPack.JetPackType, VehicleBaseObject> JetPackPrefabLUT { get => default; }

    public PrefabPool() { }

    protected void Awake() { }
    protected void OnDestroy() { }
    public RectTransform CubeEditHelpTextBubble(CubeModelingStateMachine.HoverType t) { return default; }
    public static EquipableData GetPickupPrefab(AvatarItemType avatarItemType, int itemId) { return default; }
    private void BuildLookupTables() { }
}
