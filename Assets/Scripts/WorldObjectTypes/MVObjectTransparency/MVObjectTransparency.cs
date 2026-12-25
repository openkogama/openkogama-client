using UnityEngine;
using System;
using System.Collections.Generic;
using MV.WorldObject;

namespace WorldObjectTypes.MVObjectTransparency
{
    public class MVObjectTransparency : MVLogicObject, ILogicWorldObject
    {
        private bool isInitialized;
        private readonly ObjectTransparency goObjectTransparency;

        public override MVWorldObjectDocumentationType DocumentationType => MVWorldObjectDocumentationType.ModelTransparency;
        public override bool HasInputConnector => true;
        public override bool HasOutputConnector => false;
        public override bool HasObjectConnector => true;
        protected override bool HasVisualsInPlaymode => false;
        public IInputSignalReceiver InputSignalReceiver { get; private set; }
        public bool ShowingOutline { get; private set; }
        public float Transparency { get; private set; }

        public MVObjectTransparency(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects)
            : base(data, PrefabPool.Instance.MVObjectTransparencyPrefab, worldObjects)
        {
            interactionFlags |= InteractionFlags.HasSettings | InteractionFlags.CanResetLogic;
            Transparency = 0.9f;
            ShowingOutline = true;
            goObjectTransparency = ((MVObjectTransparencyObject)component).ObjectTransparency;
            goObjectTransparency.woObjectTransparency = this;
        }

        public override bool ValidateObjectLinkTarget(MVWorldObjectClient wo)
        {
            if (ScriptHooks.LinkTarget("editor.object_link_transparency", this, wo, out bool valid))
            {
                return valid;
            }
            return wo is MVCubeModelInstance && !(wo.Group is MVBlueprintBase);
        }

        public override void Initialize()
        {
            base.Initialize();
            InputSignalReceiver = LogicClientsideFactory.CreateStateChangeInputSignalReceiver(this, defaultInput: true, null, InputStateUpdateCallback);
            OnDataUpdate();
            UpdateTransparency();
            SetupCulling(goObjectTransparency.gameObject);
            goObjectTransparency.Initialize();
            isInitialized = true;
            if (MVGameControllerBase.EditModeUI != null)
            {
                IEditModeUI editModeUI = MVGameControllerBase.EditModeUI;
                editModeUI.EditModeChange = (Action<EditModeChangeArgs>)Delegate.Combine(editModeUI.EditModeChange, new Action<EditModeChangeArgs>(OnEditModeChange));
            }
        }

        private void InputStateUpdateCallback(LogicInputState logicInputState, LogicObjectManager logicObjectManager)
        {
            if (logicInputState == LogicInputState.FromColdToHot || logicInputState == LogicInputState.FromHotToCold)
            {
                UpdateTransparency();
            }
        }

        public override void Destroy()
        {
            base.Destroy();
            if (MVGameControllerBase.EditModeUI != null)
            {
                IEditModeUI editModeUI = MVGameControllerBase.EditModeUI;
                editModeUI.EditModeChange = (Action<EditModeChangeArgs>)Delegate.Remove(editModeUI.EditModeChange, new Action<EditModeChangeArgs>(OnEditModeChange));
            }
        }

        private void OnEditModeChange(EditModeChangeArgs arg)
        {
            UpdateTransparency();
        }

        public override void PlayModeInitialize()
        {
            UpdateTransparency();
        }

        public override void Reset()
        {
            UpdateTransparency();
        }

        private void UpdateTransparency()
        {
            bool currentlyIsHot = InputSignalReceiver.CurrentlyIsHot;
            AdjustTransparency(currentlyIsHot);
            goObjectTransparency.IsDrawingEnabled = currentlyIsHot;
            goObjectTransparency.Transparency = Transparency;
        }

        public override void OnObjectLinkChanged(ObjectLinkChangeType changeType, ObjectLink objectLink)
        {
            if (isInitialized)
            {
                UpdateTransparency();
            }
        }

        public override void OnDataUpdate()
        {
            Transparency = Data.GetValueOrDefault(ObjectTransparencyData.Keys.Alpha, 0.9f);
            AdjustTransparency(InputSignalReceiver.CurrentlyIsHot);
        }

        private void AdjustTransparency(bool currentlyIsHot)
        {
            if (!MVGameControllerBase.Game.IsPlaying && MVGameControllerBase.JoinState == MVJoinState.Playing)
            {
                currentlyIsHot = true;
            }
            foreach (ObjectLink objectLinkRef in ObjectLinkRefs)
            {
                objectLinkRef.isSet = currentlyIsHot;
                MVWorldObjectClient worldObjectClient = MVGameControllerBase.WOCM.GetWorldObjectClient(objectLinkRef.objectWOID);
                if (worldObjectClient is MVCubeModelBase)
                {
                    ((MVCubeModelBase)worldObjectClient).ObjectLinkTransparency();
                }
                else
                {
                    Debug.LogError("AdjustTransparency invalid world object: " + worldObjectClient.GetType());
                }
            }
        }
    }
}
