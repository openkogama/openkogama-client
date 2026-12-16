using System;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject;
using MV.WorldObject.RuntimeEvents;
using UGUI.Desktop.Scripts.EditMode.SettingsBoxes.Vehicles;
using UnityEngine;
using WorldObjectTypes.HoverCraft.Shared;
using WorldObjectTypes.VehicleEnergy;
using WorldObjectTypes.VehiclesBase.Shared;

public class MVHoverCraft : MVSimpleOneSeatVehicle
{
    public const float DefaultHealth = 150f;
    public const float MinHealth = 1f;
    public const float MaxHealth = 500f;
    public const float DefaultRandomLeaveVehicle = 0f;
    public const float MinRandomLeaveVehicle = 0f;
    public const float MaxRandomLeaveVehicle = 100f;
    private const float DeathExplosionDamageValue = 40f;
    private const float DeathExplosionRadius = 10f;
    private const float DeathExplosionImpulse = 2000f;
    private CullingSubscriberDynamic cullingSubscriberDynamic;
    private float randomLeaveVehicle;

    private HoverCraftVisualization HoverCraftVisualization => (HoverCraftVisualization)visualization;
    public override bool IsDead => (bool)IsVehicleDead.Value;

    protected class LocalObjectsHoverCraft : MVSimpleOneSeatVehicle.LocalObjectsSimpleVehicle
    {
        public LocalObjectsHoverCraft(MVSimpleOneSeatVehicle vehicleBase, SmoothCharacterController smoothController, SimpleVehicleMotorBase hoverCraftMotor)
            : base(vehicleBase, smoothController, hoverCraftMotor)
        {
        }
    }

    public MVHoverCraft(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects)
        : base(data, PrefabPool.Instance.MVHoverCraftPrefab, worldObjects)
    {
        interactionFlags |= InteractionFlags.CanEdit;
        documentationType = MVWorldObjectDocumentationType.Hovercraft;
    }

    public override void Initialize()
    {
        base.Initialize();
        MVCubeModelInstance mVCubeModelInstance = (MVCubeModelInstance)GetChild("HoverCraftHull");
        HoverCraftVisualization componentInChildren = gameObject.GetComponentInChildren<HoverCraftVisualization>();
        componentInChildren.gameObject.SetActive(value: true);
        if (!IsInSpawner)
        {
            gameObject.AddComponent<InteractionDataHandler>();
            cullingSubscriberDynamic = new CullingSubscriberDynamic(4f, 3, componentInChildren.gameObject);
            mVCubeModelInstance.Visible = true;
            componentInChildren.enabled = true;
        }
        MVRuntimeDataVariable isVehicleDead = IsVehicleDead;
        isVehicleDead.OnChange = (MVRuntimeDataVariable.OnChangeDelegate)Delegate.Combine(isVehicleDead.OnChange, new MVRuntimeDataVariable.OnChangeDelegate(OnIsDeadChange));
        HoverCraftVisualization.HoverCraftVisualizationSettings hoverCraftVisualizationSettings = CreateHoverCraftVisualizationSettings();
        componentInChildren.Init(mVCubeModelInstance.GameObject.transform, seatManager, maxHealth, Health, IsInSpawner, hoverCraftVisualizationSettings);
        visualization = componentInChildren;
        editableCubeModelWrapper = new EditableCubeModelWrapper(mVCubeModelInstance, new IntVector(-16, -2, -5), new IntVector(2, 5, 6), 50);
        if (blueprintData != null && blueprintData.TryGetValue("randomLeaveVehicle", out var value) && value is float num)
        {
            randomLeaveVehicle = num;
        }
    }

    private HoverCraftVisualization.HoverCraftVisualizationSettings CreateHoverCraftVisualizationSettings()
    {
        bool useThruster = true;
        float thrustersSize = 0.872f;
        ThrustersColor thrustersColor = HoverCraftVisualization.DefaultThrustersColor;
        if (blueprintData != null)
        {
            if (blueprintData.TryGetValue("thrustersOn", out var value) && value is bool flag)
            {
                useThruster = flag;
            }
            if (blueprintData.TryGetValue("thrustersSize", out var value2) && value2 is float num)
            {
                thrustersSize = num;
            }
            if (blueprintData.TryGetValue("thrustersColor", out var value3) && value3 is bool flag2 && flag2)
            {
                thrustersColor = ThrustersColorSerializer.Deserialize(blueprintData);
            }
        }
        HoverCraftVisualization.HoverCraftVisualizationSettings result = default(HoverCraftVisualization.HoverCraftVisualizationSettings);
        result.useThruster = useThruster;
        result.thrustersSize = thrustersSize;
        result.thrustersColor = thrustersColor;
        return result;
    }

    public override void InitializeInventory()
    {
        base.InitializeInventory();
        visualization = gameObject.GetComponentInChildren<HoverCraftVisualization>();
        visualization.enabled = false;
    }

    public override void Destroy()
    {
        base.Destroy();
        if (cullingSubscriberDynamic != null)
        {
            cullingSubscriberDynamic.Destroy();
            cullingSubscriberDynamic = null;
        }
    }

    private void OnIsDeadChange(object isDead)
    {
        if ((bool)isDead)
        {
            HashSet<int> worldIDsRecursive = WorldIDsRecursive;
            Vector3 vector = Vector3.down + gameObject.transform.rotation * Vector3.forward;
            if (localObjects == null)
            {
                SharedWorldObjectGameplayFunctions.Explosion.Explode(PrefabPool.Instance.ParticleExplosion, gameObject.transform.position + vector, 40f, 10f, 2000f, local: true, null, worldIDsRecursive);
                return;
            }
            ExplosionEvent explosionEvent = new ExplosionEvent(RuntimeEventType.Bazooka, gameObject.transform.position + vector);
            SharedWorldObjectGameplayFunctions.Explosion.Explode(PrefabPool.Instance.ParticleExplosion, gameObject.transform.position + vector, 40f, 10f, 2000f, local: false, explosionEvent, worldIDsRecursive);
        }
    }

    protected override HealthChangeAffects HealthChangeResult(float health)
    {
        bool flag = (bool)IsVehicleDead.Value;
        float num = previousHealth;
        previousHealth = health;
        if (!flag && health < num && randomLeaveVehicle > 0f)
        {
            float num2 = Mathf.Clamp(randomLeaveVehicle, 0f, 100f);
            HealthChangeAffects result = default(HealthChangeAffects);
            result.detachAvatar = UnityEngine.Random.Range(0f, 100f) <= num2;
            result.causeVehicleDestruction = health <= 0f;
            return result;
        }
        return base.HealthChangeResult(health);
    }

    protected override VehicleEnergyContainerConfig SetupVehicleEnergyContainerConfig()
    {
        VehicleEnergyContainerConfig result = default(VehicleEnergyContainerConfig);
        if (blueprintData != null)
        {
            result.usingEnergy = blueprintData.GetBool("vehicleEnergyUse", defaultValue: false);
            result.storage = blueprintData.GetClampedInt("vehicleEnergyStorage", HoverCraftSettings.VehicleEnergyForVehicleSettingsConfig.storageMinValue, HoverCraftSettings.VehicleEnergyForVehicleSettingsConfig.storageMaxValue, 55);
            result.consumption = blueprintData.GetClampedInt("vehicleEnergyConsumption", HoverCraftSettings.VehicleEnergyForVehicleSettingsConfig.consumptionMinValue, HoverCraftSettings.VehicleEnergyForVehicleSettingsConfig.consumptionMaxValue, 6);
            return result;
        }
        result.storage = -1;
        return result;
    }

    public override void OnDataUpdate()
    {
        base.OnDataUpdate();
        HoverCraftVisualization.UpdateSettings(CreateHoverCraftVisualizationSettings());
    }

    public override Bounds GetLocalBounds(BoundsContext boundsContext)
    {
        if (boundsContext == BoundsContext.Insert || boundsContext == BoundsContext.BoxVisualization)
        {
            return new Bounds(Vector3.zero, Vector3.one * 2f);
        }
        return base.GetLocalBounds(boundsContext);
    }

    protected override LocalObjectsBase CreateLocalObjects(int seatID, MVAvatarLocal vehicleUser)
    {
        SmoothCharacterController smoothCharacterController = gameObject.AddComponent<SmoothCharacterController>();
        smoothCharacterController.Init(gameObject, null, this);
        smoothCharacterController.Controller.Init(1.3f, 2f, Vector3.up * 0.3f);
        smoothCharacterController.Controller.IgnoreWoIds = WorldIDsRecursive;
        HoverCraftMotor hoverCraftMotor = gameObject.AddComponent<HoverCraftMotor>();
        hoverCraftMotor.UpdateConfiguration(blueprintData);
        MVCameraBase camera = seatManager.seats[seatID].Camera;
        if (!(camera is IVehicleCamera))
        {
            Debug.LogError("Expected camera type is VehicleCamera.");
            return null;
        }
        hoverCraftMotor.VehicleCamera = (IVehicleCamera)camera;
        return new LocalObjectsHoverCraft(this, smoothCharacterController, hoverCraftMotor);
    }
}
