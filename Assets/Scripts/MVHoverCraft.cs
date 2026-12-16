using System;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject;
using MV.WorldObject.RuntimeEvents;
using UnityEngine;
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

    public override void Initialize() { }
    private HoverCraftVisualization.HoverCraftVisualizationSettings CreateHoverCraftVisualizationSettings() { return default; }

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

    private void OnIsDeadChange(object isDead) { }
    protected override HealthChangeAffects HealthChangeResult(float health) { return default; }
    protected override VehicleEnergyContainerConfig SetupVehicleEnergyContainerConfig() { return default; }
    public override void OnDataUpdate() { }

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
