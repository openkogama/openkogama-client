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

    public EnumPoolManager EnumPoolManager => enumPoolManager;
    public static PrefabPool Instance => instance;
    public ObjectPrefab MVAvatarSpawnRoleCreatorPrefab => mvAvatarSpawnRoleCreatorPrefab;
    public ObjectPrefab MVFirePrefab => mvFirePrefab;
    public ObjectPrefab MVAndPrefab => mvAndPrefab;
    public GameObject MVLocalAvatarPrefab => mvLocalAvatarPrefab;
    public GameObject MVRemoteAvatarPrefab => mvRemoteAvatarPrefab;
    public GameObject MVAvatarLocalBuildModePrefab => mvLocalAvatarBuildModePrefab;
    public GameObject MVAvatarRemoteBuildModePrefab => mvRemoteAvatarBuildModePrefab;
    public GameObject MVPreviewAvatarPrefab => mvPreviewAvatarPrefab;
    public AdvancedGhostObject MVAdvancedGhostPrefab => mvAdvancedGhostPrefab;
    public MVBodyObject MVBodyPrefab => mvBodyPrefab;
    public VehicleBaseObject MVHamsterWheelPrefab => mvHamsterWheelPrefab;
    public VehicleBaseObject MVHoverCraftPrefab => mvHoverCraftPrefab;
    public CollectTheItemDropOffObject CollectTheItemDropOffPrefab => collectTheItemDropOff;
    public CollectTheItemObject CollectTheItemCollectablePrefab => collectTheItemCollectable;
    public CollectTheItemLineObject CollectTheItemPrefab => collectTheItem;
    public ObjectiveArrow CollectTheItemDropOffArrowPrefab => collectTheItemDropOffArrow;
    public VehicleBaseObject MVJetPackPrefab => mvJetPackPrefab;
    public VehicleBaseObject MVJetPackDeluxePrefab => mvJetPackDeluxePrefab;
    public ObjectPrefab MVBatteryPrefab => mvBatteryPrefab;
    public ObjectPrefab MVCameraSettingsPrefab => mvCameraSettingsPrefab;
    public ObjectPrefab TeamEditorPrefab => teamEditorPrefab;
    public MVCollectibleObject MVCollectiblePrefab => mvCollectiblePrefab;
    public MVCollectibleObject MVCollectibleFantaPrefab => mvCollectibleFantaPrefab;
    public ObjectPrefab MVCheckpointPrefab => mvCheckpointPrefab;
    public ObjectPrefab MVExplosivesPrefab => mvExplosivesPrefab;
    public ObjectPrefab MVFlagPrefab => mvFlagPrefab;
    public ObjectPrefab MVGameCoinChestPrefab => mvGameCoinChestPrefab;
    public MVGameCoinObject MVGameCoinPrefab => mvGameCoinPrefab;
    public GameObject MVGhostPrefab => mvGhostPrefab;
    public ObjectPrefab MVGoalPrefab => mvGoalPrefab;
    public GameObject MVGhostInstancePrefab => mvGhostInstancePrefab;
    public ObjectPrefab MVGravityCubePrefab => mvGravityCubePrefab;
    public ObjectPrefab MVNegatePrefab => mvNegatePrefab;
    public MVPointLightObject MVPointLightPrefab => mvPointLightPrefab;
    public MVPressurePlateObject MVPressurePlatePrefab => mvPressurePlatePrefab;
    public ObjectPrefab MVPulseBoxPrefab => mvPulseBoxPrefab;
    public ObjectPrefab MVRandomBoxPrefab => mvRandomBoxPrefab;
    public ObjectPrefab MVRoundCubePrefab => mvRoundCubePrefab;
    public ObjectPrefab MVSkyboxPrefab => mvSkyboxPrefab;
    public ObjectPrefab MVSmokePrefab => mvSmokePrefab;
    public SoundEmitterObject MVSoundEmitterPrefab => mvSoundEmitterPrefab;
    public SoundEmitterObject MVGlobalSoundEmitterPrefab => mvGloablSoundEmitterPrefab;
    public ObjectPrefab MVSpawnPointBluePrefab => mvSpawnPointBluePrefab;
    public ObjectPrefab MVSpawnPointGreenPrefab => mvSpawnPointGreenPrefab;
    public ObjectPrefab MVSpawnPointRedPrefab => mvSpawnPointRedPrefab;
    public ObjectPrefab MVSpawnPointYellowPrefab => mvSpawnPointYellowPrefab;
    public MVTextMsgObject MVTextMsgPrefab => mvTextMsgPrefab;
    public ObjectPrefab MVTimeTriggerPrefab => mvTimeTriggerPrefab;
    public ObjectPrefab MVToggleBoxPrefab => mvToggleBoxPrefab;
    public MVTriggerBoxObject MVTriggerBoxPrefab => mvTriggerBoxPrefab;
    public GameObject MVMovingPlatformGroupPrefab => mvMovingPlatformGroupPrefab;
    public GameObject MVMovingPlatformNodePrefab => mvMovingPlatformNodePrefab;
    public MVObjectEnablerObject MVObjectEnablerPrefab => mvObjectEnablerPrefab;
    public ObjectPrefab MVKillLimitPrefab => mvKillLimitPrefab;
    public ObjectPrefab MVOculusKillLimitPrefab => mvOculusKillLimitPrefab;
    public MVSentryGunObject MVSentryGunPrefab => mvSentryGunPrefab;
    public ShootableButtonObject ShootableButtonPrefab => shootableButtonPrefab;
    public GameObject MVTeleportGroupPrefab => mvTeleportGroupPrefab;
    public MVTeleporterObject MVTeleporterPrefab => mvTeleporterPrefab;
    public UseLeverObject UseLeverPrefab => useLeverPrefab;
    public ObjectPrefab MVWaterPlanePrefab => mvWaterPlanePrefab;
    public WindTurbineObject WindTurbinePrefab => windTurbinePrefab;
    public MVCountingCubeObject MVCountingCubePrefab => mvCountingCubePrefab;
    public TeleportAvatar TeleportAvatarPrefab => teleportAvatarPrefab;
    public SpawnerObject SpawnerObjectPrefab => spawnerObject;
    public ObjectPrefab TimeAttackFlagPrefab => timeAttackFlagPrefab;
    public MVGamePointObject GamePointPrefab => gamePointPrefab;
    public ObjectPrefab GamePointChestPrefab => gamePointChestPrefab;
    public ObjectPrefab VehicleEnergyPrefab { get => default; }
    public ObjectPrefab DoorPrefab { get => default; }
    public TriggerCubePrefab TriggerCubePrefab => triggerCubePrefab;
    public MVObjectTransparencyObject MVObjectTransparencyPrefab { get => default; }
    public GameObject MuzzleEditNodePrefab { get => default; }
    public Material GhostMarkerMaterial => ghostMarkerMaterial;
    public Material ObjectHiddenMaterial => objectHiddenMaterial;
    public SentryGunBeam IceBeamObject => iceBeamObject;
    public SentryGunBeam FireBeamObject => fireBeamObject;
    public StarDisplayObject StarDisplayPrefab => starDisplayPrefab;
    public RewardedAdDisplayObject RewardedAdDisplayPrefab { get => default; }
    public LevelDisplayCube LevelDisplayPrefab => levelDisplayPrefab;
    public GameRankDisplayObject GameRankDisplayPrefab => gameRankDisplayPrefab;
    public GameCoinDisplayObject GameCoinDisplayPrefab => gameCoinDisplayPrefab;
    public CubeModelChunkPrefab CubeModelChunkPrefab => cubeModelChunkPrefab;
    public Material BlinkerDefaultMaterial => blinkerDefaultMaterial;
    public MVPickupItemBaseObject AvatarCenterGunPrefab => avatarCenterGunPrefab;
    public MVPickupItemBaseObject AvatarImpulseGunPrefab => avatarImpulseGunPrefab;
    public MVPickupItemBaseObject AvatarHealthPrefab => avatarHealthPrefab;
    public MVPickupItemBaseObject AvatarBazookaPrefab => avatarBazookaPrefab;
    public MVPickupItemBaseObject AvatarRailGunPrefab => avatarRailGunPrefab;
    public MVPickupItemBaseObject AvatarMutantPrefab => avatarMutantPrefab;
    public MVPickupItemBaseObject AvatarShotgunPrefab => avatarShotgunPrefab;
    public MVPickupItemBaseObject AvatarSwordPrefab => avatarSwordPrefab;
    public MVPickupItemBaseObject AvatarMeleeWeaponPrefab { get => default; }
    public MVPickupItemBaseObject AvatarFlamethrowerPrefab => avatarFlamethrowerPrefab;
    public MVPickupItemBaseObject AvatarCubeGunPrefab => avatarCubeGunPrefab;
    public MVPickupItemBaseObject AvatarNinjaRunPrefab => avatarNinjaRunPrefab;
    public MVPickupItemBaseObject AvatarSixShooterPrefab => avatarSixShooterPrefab;
    public MVPickupItemBaseObject AvatarDoubleSixShooterPrefab => avatarDoubleSixShooterPrefab;
    public MVPickupItemBaseObject AvatarThrowingStarPrefab => avatarThrowingStarPrefab;
    public MVPickupItemBaseObject AvatarMultiThrowingStarPrefab => avatarMultiThrowingStarPrefab;
    public MVPickupItemBaseObject AvatarMouseGunPrefab => avatarMouseGunPrefab;
    public MVPickupItemBaseObject AvatarGrowthGunPrefab => avatarGrowthGunPrefab;
    public MVPickupItemBaseObject AvatarMousePackPrefab => avatarMousePackPrefab;
    public MVPickupItemBaseObject AvatarGrowthPackPrefab => avatarGrowthPackPrefab;
    public MVPickupItemBaseObject AvatarHealRayPrefab => avatarHealRayPrefab;
    public MVPickupItemBaseObject AvatarCostumePrefab { get => default; }
    public MVPickupItemBaseObject AvatarCustomGunPrefab { get => default; }
    public GameObject AvatarItemCenterGun => avatarItemCenterGun;
    public GameObject AvatarItemImpulseGun => avatarItemImpulseGun;
    public GameObject AvatarItemLaserPointer => avatarItemLaserPointer;
    public GameObject AvatarItemBazooka => avatarItemBazooka;
    public GameObject AvatarItemHand => avatarItemHand;
    public GameObject AvatarItemRailGun => avatarItemRailGun;
    public GameObject AvatarItemSword => avatarItemSword;
    public GameObject AvatarItemMeleeWeapon { get => default; }
    public GameObject AvatarItemShotgun => avatarItemShotgun;
    public GameObject AvatarItemFlamethrower => avatarItemFlamethrower;
    public GameObject AvatarItemCubeGun => avatarItemCubeGun;
    public GameObject AvatarItemSixShooter => avatarItemSixShooter;
    public GameObject AvatarItemDoubleSixShooter => avatarItemDoubleSixShooter;
    public GameObject AvatarItemThrowingStar => avatarItemThrowingStar;
    public GameObject AvatarItemMultiThrowingStar => avatarItemMultiThrowingStar;
    public GameObject AvatarItemGrowthGun => avatarItemGrowthGun;
    public GameObject AvatarItemMouseGun => avatarItemMouseGun;
    public GameObject AvatarItemSlapGun => avatarItemSlapGun;
    public GameObject AvatarItemCollectTheItem => avatarItemCollectTheItem;
    public GameObject AvatarItemHealRay => avatarItemHealRay;
    public GameObject AvatarItemCostume { get => default; }
    public GameObject AvatarItemCustomGun { get => default; }
    public AvatarModifier ShieldModifier => shieldModifier;
    public GameObject ParticleCFX_GroundAura => particleCFX_GroundAura;
    public ParticleSystem ParticleCubeDust => particleCubeDust;
    public ParticleSystem ParticleCubeDustDestroyed => particleCubeDustDestroyed;
    public ParticleSystem ParticleExplosion => particleExplosion;
    public ParticleSystem ParticleFluffySmoke => particleFluffySmoke;
    public ParticleSystem GoldExplosion => goldExplosion;
    public ParticleSystem PoisonParticles => poisonParticles;
    public ParticleSystem CollectTheItemParticles => collectTheItemParticles;
    public ParticleSystem HealingParticles => healingParticles;
    public GameObject LogicInputConnectorPrefab => logicInputConnectorPrefab;
    public GameObject LogicOutputConnectorPrefab => logicOutputConnectorPrefab;
    public GameObject LogicObjectConnectorPrefab => logicObjectConnectorPrefab;
    public LinkObjectScript LinkObject => linkObject;
    public ObjectLinkObjectScript ObjectLinkObject => objectLinkObject;
    public Material LogicCubeConnectorRedMaterial => logicCubeConnectorRedMaterial;
    public Material LogicCubeConnectorRedSelectedMaterial => logicCubeConnectorRedSelectedMaterial;
    public Material LogicCubeConnectorBlueMaterial => logicCubeConnectorBlueMaterial;
    public Material LogicCubeConnectorBlueSelectedMaterial => logicCubeConnectorBlueSelectedMaterial;
    public Texture2D AvatarAccessoryMoveIcon => avatarAccessoryMoveIcon;
    public GameObject DrawPlaneObject => drawPlaneObject;
    public Material ModelConstraintsMaterial => modelConstraintsMaterial;
    public AvatarInputControllerTouchSettings AvatarInputControllerTouchSettings { get => default; }
    public Texture2D CrosshairCursor => crosshairCursor;
    public MaterialButtonTextureGenerator MaterialButtonTextureGenerator => materialButtonTextureGenerator;
    public InsertCursor InsertCursor => insertCursor;
    public ChatBubble ChatBubble => chatBubble;
    public Material RoundedRectangleMaterial { get => default; }
    public Material CellCursorErrorMaterial => cellCursorErrorMaterial;
    public Material CellCursorMaterial => cellCursorMaterial;
    public Material ModelCubeSpaceMaterial => modelCubeSpaceMaterial;
    public Material Cursor2dEdgeMaterial => cursor2dEdgeMaterial;
    public Material Cursor2dCornerMaterial => cursor2dCornerMaterial;
    public Material CursorMaterial => cursorMaterial;
    public Material CursorCornerMaterial => cursorCornerMaterial;
    public Material CursorNoneMaterial => cursorNoneMaterial;
    public Material InsertPreviewMaterial => insertPreviewMaterial;
    public Material PreviewBoxMaterial => previewBoxMaterial;
    public Material SelectBoxMaterial => selectBoxMaterial;
    public SphereVolumeIndicator RangeVisualizationObject => rangeVisualizationObject;
    public LineRangeIndicator LineRangeIndicator => lineRangeIndicator;
    public AdvancedGhostIcon GhostEditorIconObject => ghostEditorIconObject;
    public Material IndentMaterial => indentMaterial;
    public TransformGizmo TransformGizmo { get => default; }
    public static Dictionary<AvatarItemType, EquipableData> PickupPrefabLUT => instance.pickupPrefabLUT;
    public static Dictionary<MVJetPack.JetPackType, VehicleBaseObject> JetPackPrefabLUT => instance.jetPackPrefabLUT;

    public PrefabPool() { }

    protected void Awake()
    {
        instance = this;
        BuildLookupTables();
    }

    protected void OnDestroy()
    {
        instance = null;
    }

    public RectTransform CubeEditHelpTextBubble(CubeModelingStateMachine.HoverType t)
    {
        return t switch
        {
            CubeModelingStateMachine.HoverType.Corner => editCornerHelpText, 
            CubeModelingStateMachine.HoverType.Edge => editEdgeHelpText, 
            CubeModelingStateMachine.HoverType.Face => editFaceHelpText, 
            _ => null, 
        };
    }

    public static EquipableData GetPickupPrefab(AvatarItemType avatarItemType, int itemId) { return default; }

    private void BuildLookupTables()
    {
        pickupPrefabLUT = new Dictionary<AvatarItemType, EquipableData>
        {
            {
                AvatarItemType.CenterGun,
                new EquipableData(AvatarCenterGunPrefab, AvatarEquipableType.Weapon)
            },
            {
                AvatarItemType.ImpulseGun,
                new EquipableData(AvatarImpulseGunPrefab, AvatarEquipableType.Weapon)
            },
            {
                AvatarItemType.Health,
                new EquipableData(AvatarHealthPrefab, AvatarEquipableType.Modifier)
            },
            {
                AvatarItemType.Bazooka,
                new EquipableData(AvatarBazookaPrefab, AvatarEquipableType.Weapon)
            },
            {
                AvatarItemType.RailGun,
                new EquipableData(AvatarRailGunPrefab, AvatarEquipableType.Weapon)
            },
            {
                AvatarItemType.Mutant,
                new EquipableData(AvatarMutantPrefab, AvatarEquipableType.Modifier)
            },
            {
                AvatarItemType.Sword,
                new EquipableData(AvatarSwordPrefab, AvatarEquipableType.Weapon)
            },
            {
                AvatarItemType.Shotgun,
                new EquipableData(AvatarShotgunPrefab, AvatarEquipableType.Weapon)
            },
            {
                AvatarItemType.Flamethrower,
                new EquipableData(AvatarFlamethrowerPrefab, AvatarEquipableType.Weapon)
            },
            {
                AvatarItemType.CubeGun,
                new EquipableData(AvatarCubeGunPrefab, AvatarEquipableType.Weapon)
            },
            {
                AvatarItemType.NinjaRun,
                new EquipableData(AvatarNinjaRunPrefab, AvatarEquipableType.Modifier)
            },
            {
                AvatarItemType.SixShooter,
                new EquipableData(AvatarSixShooterPrefab, AvatarEquipableType.Weapon)
            },
            {
                AvatarItemType.DoubleSixShooter,
                new EquipableData(AvatarDoubleSixShooterPrefab, AvatarEquipableType.Weapon)
            },
            {
                AvatarItemType.ThrowingStar,
                new EquipableData(AvatarThrowingStarPrefab, AvatarEquipableType.Weapon)
            },
            {
                AvatarItemType.MultiThrowingStar,
                new EquipableData(AvatarMultiThrowingStarPrefab, AvatarEquipableType.Weapon)
            },
            {
                AvatarItemType.MouseGun,
                new EquipableData(AvatarMouseGunPrefab, AvatarEquipableType.Weapon)
            },
            {
                AvatarItemType.GrowthGun,
                new EquipableData(AvatarGrowthGunPrefab, AvatarEquipableType.Weapon)
            },
            {
                AvatarItemType.MousePack,
                new EquipableData(AvatarMousePackPrefab, AvatarEquipableType.Modifier)
            },
            {
                AvatarItemType.GrowthPack,
                new EquipableData(AvatarGrowthPackPrefab, AvatarEquipableType.Modifier)
            },
            {
                AvatarItemType.HealRay,
                new EquipableData(AvatarHealRayPrefab, AvatarEquipableType.Weapon)
            }
        };
        jetPackPrefabLUT = new Dictionary<MVJetPack.JetPackType, VehicleBaseObject>
        {
            {
                MVJetPack.JetPackType.JetPack,
                MVJetPackPrefab
            },
            {
                MVJetPack.JetPackType.JetPackDeluxe,
                MVJetPackDeluxePrefab
            }
        };
    }
}
