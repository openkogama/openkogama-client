using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;
using UnityEngine.Events;

namespace WorldObjectTypes.VehicleEnergy
{
    public class MVWorldObjectSpawnerVehicleEnergy : MVWorldObjectSpawner
    {
        private CullingSubscriberBase cullingSubscriberBase;
        private GameObject lodGameObject;
        private GameObject visualsGameObject;
        private bool initFlag;
        private GreyOutObjectScript pickupItemObjectScript;
        private readonly SpawnerObject spawnerObject;
        private MVVehicleEnergy vehicleEnergyChild;

        public int SpawnWorldObjectID => spawnWorldObjectID;

        public MVWorldObjectSpawnerVehicleEnergy(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects)
            : base(data, PrefabPool.Instance.SpawnerObjectPrefab, worldObjects)
        {
            previewLayerMask |= LayerFlags.Player;
            spawnerObject = (SpawnerObject)component;
        }

        public override Vector3 GetClosestGridPoint(float gridSize, Vector3 position)
        {
            Vector3 localScale = gameObject.transform.localScale;
            localScale.y = 2f;
            return SharedCubeFunctions.GetClosestGridPoint(position, gameObject.transform.rotation, gridSize, localScale);
        }

        public override void OnDataUpdate()
        {
            base.OnDataUpdate();
            useInteractor.UpdateData(Data);
        }

        public override void Destroy()
        {
            if (initFlag)
            {
                useInteractor.OnDestroy(Data);
            }
            base.Destroy();
            if (cullingSubscriberBase != null)
            {
                cullingSubscriberBase.Destroy();
                cullingSubscriberBase = null;
            }
        }

        public override void Initialize()
        {
            if (GetChild(SpawnWorldObjectIDKey) == null)
            {
                Debug.LogError("Could not get spawnPoint child spawnWorldObjectID. This should only happend when creating a spawner with a new vehicle energy");
                return;
            }
            base.Initialize();
            vehicleEnergyChild = (MVVehicleEnergy)GetChild(spawnWorldObjectID);
            useInteractor = new UseInteractor(this, spawnerObject.UseInteractorRotator, reset: true, triggerBoxEvents.Collider, Use, CheckCanUse, 3.5f, usedInVehicles: true);
            triggerBoxEvents.TriggerEnterOverride += OnEnterTriggerBox;
            triggerBoxEvents.TriggerExitOverride += useInteractor.TriggerBoxEvents_TriggerExit;
            InitializeCommon();
            useInteractor.UpdateData(Data);
            lodGameObject = vehicleEnergyChild.CubeModelInstance.GameObject;
            visualsGameObject = vehicleEnergyChild.VehicleEnergyVisualsGameObject;
            interactionFlags |= vehicleEnergyChild.InteractionFlags;
            interactionFlags |= InteractionFlags.DirectlySelectable;
            pickupItemObjectScript = gameObject.AddComponent<GreyOutObjectScript>();
            pickupItemObjectScript.pickupObject = MVGameControllerBase.WOCM.GetWorldObjectClient(spawnWorldObjectID).GameObject;
            pickupItemObjectScript.InitializeOriginalMaterials();
            initFlag = true;
            SetupCulling();
        }

        private void SetupCulling()
        {
            PositionChanged = (UnityAction<MVWorldObjectClient, PositionChangedEventArgs>)Delegate.Combine(PositionChanged, new UnityAction<MVWorldObjectClient, PositionChangedEventArgs>(OnPositionChanged));
            cullingSubscriberBase = new CullingSubscriberBase(2.5f, WorldPosition, OnStateChanged);
            cullingSubscriberBase.DistanceBandIndex = 2;
        }

        private new void OnPositionChanged(MVWorldObjectClient arg0, PositionChangedEventArgs positionChangedEventArgs)
        {
            cullingSubscriberBase.Position = positionChangedEventArgs.NewPos;
        }

        private void OnStateChanged(CullingGroupEvent cullingGroupEvent)
        {
            bool active = CullingApiWrapper.Visible(cullingGroupEvent, cullingSubscriberBase.DistanceBandIndex);
            lodGameObject.SetActive(active);
            visualsGameObject.SetActive(active);
        }

        public override void InitializeInventory()
        {
            base.InitializeInventory();
            InitializeCommon();
        }

        private void InitializeCommon()
        {
            MVVehicleEnergy mVVehicleEnergy = (MVVehicleEnergy)GetChild("spawnWorldObjectID");
            documentationType = mVVehicleEnergy.DocumentationType;
        }

        public override void SetupTierInventory()
        {
            lodGameObject.SetActive(value: true);
            visualsGameObject.SetActive(value: true);
            base.SetupTierInventory();
        }

        protected override void OnSpawnStateChange(SpawnState spawnState)
        {
            switch (spawnState)
            {
            case SpawnState.Listening:
                pickupItemObjectScript.GreyIn();
                vehicleEnergyChild.Spawned();
                break;
            case SpawnState.Taken:
                if (MVGameControllerBase.Game.IsPlaying)
                {
                    pickupItemObjectScript.GreyOut();
                    vehicleEnergyChild.Taken();
                }
                break;
            }
        }

        public override void Select(Color color)
        {
            MVGameControllerBase.WOCM.GetWorldObjectClient(SpawnWorldObjectID)?.Select(color);
        }

        protected override bool CheckCanUse(int woId, MVInteractableBase avatarInteractable)
        {
            if (spawnStateWrapper.SpawnState == SpawnState.Taken)
            {
                return false;
            }
            if (avatarInteractable.HasModifierEffect(AvatarModifierEffect.DisableVehicles) || avatarInteractable.HasModifierEffect(AvatarModifierEffect.DisablePickups))
            {
                return false;
            }
            return MVGameControllerBase.Game.PlayerController.IsInsideVehicle();
        }

        protected override bool Use(int userWoID)
        {
            if (spawnStateWrapper.SpawnState == SpawnState.Taken)
            {
                return false;
            }
            if (MVGameControllerBase.WOCM.GetWorldObjectClient(spawnWorldObjectID) == null)
            {
                Debug.LogError("SpawnWorldObject is null");
                return false;
            }
            return MVGameControllerBase.Game.PlayerController.VehicleEnergyUseRequest(Id, userWoID);
        }

        private void OnEnterTriggerBox(object sender, TriggerEventArgs e)
        {
            if (MVGameControllerBase.Game.PlayerController.IsInsideVehicleUsingEnergy())
            {
                useInteractor.TriggerBoxEvents_TriggerEnter(sender, e);
            }
            else if (!MVGameControllerBase.Game.PlayerController.IsInsideVehicle())
            {
                Dictionary<object, object> dictionary = new Dictionary<object, object>();
                dictionary.Add((byte)1, TM._("This is Energy to fuel a Vehicle, it can only be picked up inside a vehicle."));
                NotificationController.PushNotification(NotificationType.PlayerTip, dictionary);
            }
        }

        public VehicleEnergyRefill CreateVehicleEnergyRefill(bool prediction)
        {
            VehicleEnergyRefill result = default(VehicleEnergyRefill);
            result.spawnerId = Id;
            result.prediction = prediction;
            result.amount = vehicleEnergyChild.VehicleEnergyConfig.energyAmount / 100f;
            return result;
        }

        public override bool OnEnterObject(EditorStateMachine e)
        {
            MVWorldObjectClient worldObjectClient = MVGameControllerBase.WOCM.GetWorldObjectClient(spawnWorldObjectID);
            if (spawnStateWrapper.SpawnState == SpawnState.Taken)
            {
                pickupItemObjectScript.GreyIn();
            }
            return worldObjectClient.OnEnterObject(e);
        }

        public override bool OnExitObject(EditorStateMachine e)
        {
            return MVGameControllerBase.WOCM.GetWorldObjectClient(spawnWorldObjectID).OnExitObject(e);
        }

        public override bool CompareWithKoGaMaPackage(MVWorldObjectClient wo, KoGaMaPackageClient koGaMaPackageClient, ref int insertedByProfileId)
        {
            if (!(wo is MVWorldObjectSpawnerVehicleEnergy))
            {
                Debug.LogError("Not a vehicle spawner");
                return false;
            }
            if (Data.ContainsKey("gameCoinAmount") || Data.ContainsKey("starAmount") || Data.ContainsKey("levelAmount") || Data.ContainsKey("RequiredRank"))
            {
                return false;
            }
            MVWorldObjectClient child = ((MVWorldObjectSpawnerVehicleEnergy)wo).GetChild(SpawnWorldObjectIDKey);
            MVWorldObjectClient child2 = GetChild(SpawnWorldObjectIDKey);
            if (child == null || child2 == null)
            {
                Debug.LogError("Did not find other spawnWorldObject");
                return false;
            }
            return child2.CompareWithKoGaMaPackage(child, koGaMaPackageClient, ref insertedByProfileId);
        }
    }
}
