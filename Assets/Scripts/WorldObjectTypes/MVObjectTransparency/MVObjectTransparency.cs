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

        public override bool ValidateObjectLinkTarget(MVWorldObjectClient wo) { return default; }
        public override void Initialize() { }
        private void InputStateUpdateCallback(LogicInputState logicInputState, LogicObjectManager logicObjectManager) { }
        public override void Destroy() { }
        private void OnEditModeChange(EditModeChangeArgs arg) { }
        public override void PlayModeInitialize() { }
        public override void Reset() { }
        private void UpdateTransparency() { }
        public override void OnObjectLinkChanged(ObjectLinkChangeType changeType, ObjectLink objectLink) { }
        public override void OnDataUpdate() { }
        private void AdjustTransparency(bool currentlyIsHot) { }
    }
}
