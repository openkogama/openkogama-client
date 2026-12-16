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
        public DoorConfiguration DoorConfig { get => default; }
        public DoorType DoorType => doorConfig.doorType;
        public MVDoorObject DoorObject => doorObject;
        public override Vector3 InputConnectorOffset => new Vector3(0.125f, -0.0625f, -1.439f);
        public override Quaternion InputConnectorRotation { get => default; }
        protected override bool HasVisualsInPlaymode => true;
        private bool IsOpen { get => default; set { } }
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

        public override void Initialize() { }

        private void InputStateUpdateCallback(LogicInputState logicInputState, LogicObjectManager logicObjectManager)
        {
            if (logicInputState == LogicInputState.FromColdToHot || logicInputState == LogicInputState.FromHotToCold)
            {
                bool flag = ((logicInputState == LogicInputState.FromHotToCold) ? doorConfig.beginOpen : (!doorConfig.beginOpen));
                ToggleDoor(flag);
                IsOpen = flag;
            }
        }

        public override void OnDataUpdate() { }

        public void SetUseInteractorData(Dictionary<object, object> data)
        {
            useInteractorData = data;
        }

        public void UpdateUseInteractor() { }
        private bool CheckIfOpen() { return default; }
        private void UpdateBeginOpen() { }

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

        private DoorConfiguration ReadWorldObjectData() { return default; }
        private static DoorConfiguration CreateDefaultDoorConfig(DoorType doorType) { return default; }
        public bool Use(int userWoID) { return default; }
        public override void Reset() { }
        private void ToggleDoor(bool state) { }
        private void StartDoorAnimation(float from, float to) { }
        private IEnumerator AnimationCoroutine(float from, float to) { return default; }
        private void CollisionCheck() { }
        private IEnumerator CollisionCheckCoroutine() { return default; }
        private bool IntersectsWithDoor(Bounds bound) { return default; }
        private void ToggleDoorColliders(bool val) { }
        private void DestroyUseInteractor() { }
        public override void Destroy() { }
        private IEnumerator BeginOpenCoroutine() { return default; }
        public void OnIsFiringChanged(bool isFiring) { }
        private void OnEditModeChange(EditModeChangeArgs arg) { }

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

        public override bool OnClickHandler(EditorStateMachine esm, Collider collider) { return default; }
        private IEnumerator ServerResponseTimeoutRoutine() { return default; }
    }
}
