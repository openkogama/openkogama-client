using WorldObjectInteractionSystem.UseSystem;
using CodeStage.AntiCheat.ObscuredTypes;
using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.WorldObjectTypes.MVDoor;
using MV.WorldObject;
using UnityEngine;

namespace WorldObjectTypes.MVDoor
{
    public class MVDoor : MVLogicObject, IIsLogicObjectFiringEventHandler, ILogicWorldObject
    {
        public MVCubeModelInstance doorModelInstance;
        private const float serverResponseTimeoutSeconds = 1f;
        private MVDoorObject doorObject;
        private UseInteractor useInteractor;
        private DoorConfiguration doorConfig;
        private Dictionary<object, object> useInteractorData;
        private IEnumerator doorAnimationRoutine;
        private IEnumerator collisionCheckRoutine;
        private IEnumerator serverResponseTimeoutRoutine;
        private bool localIsOpen;
        private bool storedBeginOpen;
        private bool storedReverseOpenDirection;

        public IInputSignalReceiver InputSignalReceiver { get; private set; }
        public override bool HasInputConnector => true;
        public override bool HasOutputConnector => false;
        public DoorConfiguration DoorConfig => doorConfig;
        public DoorType DoorType => doorConfig.doorType;
        public MVDoorObject DoorObject => doorObject;
        public override Vector3 InputConnectorOffset => new Vector3(0.125f, -0.0625f, -1.439f);
        public override Quaternion InputConnectorRotation => Quaternion.Euler(0f, -90f, 0f);
        protected override bool HasVisualsInPlaymode => true;
        private bool IsOpen
        {
            get
            {
                return (ObscuredBool)RunTimeData.GetObscuredType(DoorData.Keys.IsOpen);
            }
            set
            {
                RunTimeData.SetObscuredType(DoorData.Keys.IsOpen, (ObscuredBool)value);
            }
        }

        public MVDoorBlueprint DoorBlueprint { get; set; }

        public struct DoorConfiguration
        {
            public string name;
            public bool beginOpen;
            public bool playersCanOpen;
            public bool reverseOpenDirection;
            public float openValue;
            public float closeValue;
            public float toggleTime;
            public MVWorldObjectDocumentationType docType;
            public DoorType doorType;
        }

        public MVDoor(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects)
            : base(data, PrefabPool.Instance.DoorPrefab, worldObjects)
        {
            previewLayerMask |= LayerFlags.Logic;
            interactionFlags |= InteractionFlags.CanResetLogic;
            doorObject = (MVDoorObject)component;
            doorObject.doorLogic = this;
            doorConfig = default(DoorConfiguration);
            Dictionary<object, object> hashtable = (Dictionary<object, object>)data[WorldObjectDataParameters.Data];
            doorConfig.doorType = hashtable.GetValueOrDefault(DoorData.Keys.DoorType, DoorType.Door);
            doorConfig.docType = (MVWorldObjectDocumentationType)DoorData.DefaultValue(doorConfig.doorType, DoorData.Keys.DocType);
        }

        public override void Initialize()
        {
            base.Initialize();
            MVGameControllerBase.Game.GameEventManager.AvatarCommandsPlayMode.OnEnterPlaymode += CollisionCheck;
            if (MVGameControllerBase.EditModeUI != null)
            {
                IEditModeUI editModeUI = MVGameControllerBase.EditModeUI;
                editModeUI.EditModeChange = (Action<EditModeChangeArgs>)Delegate.Combine(editModeUI.EditModeChange, new Action<EditModeChangeArgs>(OnEditModeChange));
            }
            if (MVGameControllerBase.GameSessionData.gameMode == MVGameMode.Edit || MVGameControllerBase.GameSessionData.gameMode == MVGameMode.SpaceEdit)
            {
                doorObject.useCollider.gameObject.SetActive(value: false);
            }
            InputSignalReceiver = LogicClientsideFactory.CreateStateChangeInputSignalReceiver(this, defaultInput: false, null, InputStateUpdateCallback);
            doorConfig = ReadWorldObjectData();
            storedReverseOpenDirection = doorConfig.reverseOpenDirection;
            storedBeginOpen = doorConfig.beginOpen;
            localIsOpen = doorConfig.beginOpen;
            if (localIsOpen)
            {
                Coroutines.Start(BeginOpenCoroutine());
            }
            if (doorConfig.doorType == DoorType.TrapDoor)
            {
                inputConnectorObject.transform.localPosition = new Vector3(0.503f, 0f, 0.503f);
                inputConnectorObject.transform.localRotation = Quaternion.Euler(0f, 0f, -90f);
                ((BoxCollider)doorObject.useCollider).center = new Vector3(1f, 0f, 0f);
                ((BoxCollider)doorObject.useCollider).size = new Vector3(7f, 6f, 7f);
                doorObject.useInteractionRotator.transform.localPosition = new Vector3(1.2f, -1f, 0f);
            }
        }

        private void InputStateUpdateCallback(LogicInputState logicInputState, LogicObjectManager logicObjectManager)
        {
            if (logicInputState == LogicInputState.FromColdToHot || logicInputState == LogicInputState.FromHotToCold)
            {
                bool flag = ((logicInputState == LogicInputState.FromHotToCold) ? doorConfig.beginOpen : (!doorConfig.beginOpen));
                ToggleDoor(flag);
                IsOpen = flag;
            }
        }

        public override void OnDataUpdate()
        {
            doorConfig = ReadWorldObjectData();
            UpdateUseInteractor();
            UpdateBeginOpen();
            UpdateReverseOpen();
        }

        public void SetUseInteractorData(Dictionary<object, object> data)
        {
            useInteractorData = data;
        }

        public void UpdateUseInteractor()
        {
            if (doorConfig.playersCanOpen && useInteractor == null && DoorBlueprint != null)
            {
                useInteractor = new UseInteractor(DoorBlueprint, doorObject.useInteractionRotator, reset: false, doorObject.useCollider, Use, null, 2.5f, usedInVehicles: true, usedDirectlyInVehicles: false);
                doorObject.TriggerBoxEvents.TriggerEnter += useInteractor.TriggerBoxEvents_TriggerEnter;
                doorObject.TriggerBoxEvents.TriggerExit += useInteractor.TriggerBoxEvents_TriggerExit;
                useInteractor.AddRequirement(new GameCoinLogic(doorObject.useInteractionRotator));
                useInteractor.AddRequirement(new LevelBasedUseRequirement(doorObject.useInteractionRotator));
                useInteractor.AddRequirement(new StarRequirement(doorObject.useInteractionRotator));
                useInteractor.AddRequirement(new GameRankRequirement(doorObject.useInteractionRotator, this));
                useInteractor.AddRequirement(new RewardedAdRequirement(doorObject.useInteractionRotator, CheckIfOpen, new Vector3(0f, 0.5f, 0f)));
                useInteractor.UpdateData(useInteractorData);
            }
            else if (doorConfig.playersCanOpen && useInteractor != null)
            {
                useInteractor.UpdateData(useInteractorData);
            }
            else if (!doorConfig.playersCanOpen && useInteractor != null)
            {
                DestroyUseInteractor();
            }
        }

        private bool CheckIfOpen()
        {
            return IsOpen;
        }

        private void UpdateBeginOpen()
        {
            if (storedBeginOpen != doorConfig.beginOpen && serverResponseTimeoutRoutine == null)
            {
                storedBeginOpen = doorConfig.beginOpen;
                serverResponseTimeoutRoutine = ServerResponseTimeoutRoutine();
                Coroutines.Start(serverResponseTimeoutRoutine);
                MVGameControllerBase.OperationRequests.LogicActivateRequest(Id, storedBeginOpen);
                ToggleDoor(storedBeginOpen);
            }
        }

        private void UpdateReverseOpen()
        {
            bool reverseOpenDirection = doorConfig.reverseOpenDirection;
            if (storedReverseOpenDirection != reverseOpenDirection)
            {
                storedReverseOpenDirection = reverseOpenDirection;
                if (localIsOpen)
                {
                    float currentValue = doorObject.GetCurrentValue(doorConfig.doorType);
                    StartDoorAnimation(currentValue, GetOpenCloseValues().Item1);
                }
            }
        }

        private DoorConfiguration ReadWorldObjectData()
        {
            DoorConfiguration result = CreateDefaultDoorConfig(doorConfig.doorType);
            object value;
            if (data.TryGetValue(DoorData.Keys.Name, out value) && value is string)
            {
                result.name = (string)value;
            }
            if (data.TryGetValue(DoorData.Keys.BeginOpen, out value) && value is bool)
            {
                result.beginOpen = (bool)value;
            }
            if (data.TryGetValue(DoorData.Keys.PlayersCanOpen, out value) && value is bool)
            {
                result.playersCanOpen = (bool)value;
            }
            if (data.TryGetValue(DoorData.Keys.ReverseOpenDirection, out value) && value is bool)
            {
                result.reverseOpenDirection = (bool)value;
            }
            return result;
        }

        private static DoorConfiguration CreateDefaultDoorConfig(DoorType doorType)
        {
            return new DoorConfiguration
            {
                name = (string)DoorData.DefaultValue(doorType, DoorData.Keys.Name),
                beginOpen = (bool)DoorData.DefaultValue(doorType, DoorData.Keys.BeginOpen),
                playersCanOpen = (bool)DoorData.DefaultValue(doorType, DoorData.Keys.PlayersCanOpen),
                reverseOpenDirection = (bool)DoorData.DefaultValue(doorType, DoorData.Keys.ReverseOpenDirection),
                openValue = (float)DoorData.DefaultValue(doorType, DoorData.Keys.OpenValue),
                closeValue = (float)DoorData.DefaultValue(doorType, DoorData.Keys.CloseValue),
                toggleTime = (float)DoorData.DefaultValue(doorType, DoorData.Keys.ToggleTime),
                docType = (MVWorldObjectDocumentationType)DoorData.DefaultValue(doorType, DoorData.Keys.DocType),
                doorType = doorType
            };
        }

        public bool Use(int userWoID)
        {
            if (serverResponseTimeoutRoutine != null)
            {
                return true;
            }
            serverResponseTimeoutRoutine = ServerResponseTimeoutRoutine();
            Coroutines.Start(serverResponseTimeoutRoutine);
            MVGameControllerBase.OperationRequests.LogicActivateRequest(Id, !localIsOpen);
            ToggleDoor(!localIsOpen);
            return true;
        }

        public override void Reset()
        {
            bool beginOpen = doorConfig.beginOpen;
            ToggleDoor(beginOpen);
            IsOpen = beginOpen;
            localIsOpen = beginOpen;
            if (serverResponseTimeoutRoutine != null)
            {
                Coroutines.Stop(serverResponseTimeoutRoutine);
                serverResponseTimeoutRoutine = null;
            }
        }

        private void ToggleDoor(bool state)
        {
            if (state != localIsOpen)
            {
                localIsOpen = state;
                ValueTuple<float, float> openCloseValues = GetOpenCloseValues();
                if (localIsOpen)
                {
                    StartDoorAnimation(openCloseValues.Item2, openCloseValues.Item1);
                }
                else
                {
                    StartDoorAnimation(openCloseValues.Item1, openCloseValues.Item2);
                }
            }
        }

        private void StartDoorAnimation(float from, float to)
        {
            if (doorAnimationRoutine != null)
            {
                Coroutines.Stop(doorAnimationRoutine);
            }
            doorAnimationRoutine = AnimationCoroutine(from, to);
            Coroutines.Start(doorAnimationRoutine);
            doorObject.playOpenDoorSound(doorConfig.doorType);
        }

        private IEnumerator AnimationCoroutine(float from, float to)
        {
            ToggleDoorColliders(val: false);
            float currentValue = doorObject.GetCurrentValue(doorConfig.doorType);
            float t = Mathf.InverseLerp(from, to, currentValue);
            while (currentValue != to)
            {
                t += Time.deltaTime / doorConfig.toggleTime;
                currentValue = Mathf.SmoothStep(from, to, t);
                doorObject.SetCurrentValue(currentValue, doorConfig.doorType);
                yield return null;
            }
            if (MVGameControllerBase.IsPlaying)
            {
                CollisionCheck();
            }
            else
            {
                ToggleDoorColliders(val: true);
            }
            doorAnimationRoutine = null;
        }

        private void CollisionCheck()
        {
            if (collisionCheckRoutine != null)
            {
                Coroutines.Stop(collisionCheckRoutine);
            }
            collisionCheckRoutine = CollisionCheckCoroutine();
            Coroutines.Start(collisionCheckRoutine);
        }

        private IEnumerator CollisionCheckCoroutine()
        {
            MVAvatarLocal localAvatar = (MVAvatarLocal)MVGameControllerBase.WOCM.GetWorldObjectClient(MVGameControllerBase.Game.LocalPlayer.WoId);
            bool foundIntersection = true;
            while (foundIntersection)
            {
                ToggleDoorColliders(val: true);
                foundIntersection = IntersectsWithDoor(localAvatar.Bounds);
                if (foundIntersection)
                {
                    ToggleDoorColliders(val: false);
                    yield return null;
                }
            }
            collisionCheckRoutine = null;
        }

        private bool IntersectsWithDoor(Bounds bound)
        {
            foreach (KeyValuePair<IntVector, ChunkInstances.ChunkInstanceVariables> item in (IEnumerable)doorModelInstance.ChunkInstances)
            {
                if (item.Value.collider.bounds.Intersects(bound))
                {
                    return true;
                }
            }
            return false;
        }

        private void ToggleDoorColliders(bool val)
        {
            foreach (KeyValuePair<IntVector, ChunkInstances.ChunkInstanceVariables> item in (IEnumerable)doorModelInstance.ChunkInstances)
            {
                item.Value.collider.enabled = val;
            }
        }

        private void DestroyUseInteractor()
        {
            doorObject.TriggerBoxEvents.TriggerEnter -= useInteractor.TriggerBoxEvents_TriggerEnter;
            doorObject.TriggerBoxEvents.TriggerExit -= useInteractor.TriggerBoxEvents_TriggerExit;
            useInteractor.OnDestroy(data);
            useInteractor = null;
        }

        public override void Destroy()
        {
            if (useInteractor != null)
            {
                DestroyUseInteractor();
            }
            if (MVGameControllerBase.EditModeUI != null)
            {
                IEditModeUI editModeUI = MVGameControllerBase.EditModeUI;
                editModeUI.EditModeChange = (Action<EditModeChangeArgs>)Delegate.Remove(editModeUI.EditModeChange, new Action<EditModeChangeArgs>(OnEditModeChange));
            }
            MVGameControllerBase.Game.GameEventManager.AvatarCommandsPlayMode.OnEnterPlaymode -= CollisionCheck;
            base.Destroy();
        }

        private IEnumerator BeginOpenCoroutine()
        {
            yield return null;
            doorObject.SetCurrentValue(doorConfig.reverseOpenDirection ? (0f - doorConfig.openValue) : doorConfig.openValue, doorConfig.doorType);
        }

        public void OnIsFiringChanged(bool isFiring)
        {
            if (serverResponseTimeoutRoutine != null)
            {
                Coroutines.Stop(serverResponseTimeoutRoutine);
                serverResponseTimeoutRoutine = null;
            }
            IsOpen = isFiring;
            ToggleDoor(isFiring);
        }

        private void OnEditModeChange(EditModeChangeArgs arg)
        {
            doorObject.useCollider.gameObject.SetActive(arg.playInEditor);
        }

        public ValueTuple<float, float> GetOpenCloseValues()
        {
            float closeValue = doorConfig.closeValue;
            float num = doorConfig.openValue - closeValue;
            if (doorConfig.reverseOpenDirection)
            {
                return new ValueTuple<float, float>(closeValue - num, closeValue);
            }
            return new ValueTuple<float, float>(closeValue + num, closeValue);
        }

        public override bool OnClickHandler(EditorStateMachine esm, Collider collider)
        {
            esm.SelectionController.SelectWO(Id, addToSelection: false, showVisuals: false);
            return base.OnClickHandler(esm, collider);
        }

        private IEnumerator ServerResponseTimeoutRoutine()
        {
            yield return new WaitForSeconds(1f);
            serverResponseTimeoutRoutine = null;
        }
    }
}
