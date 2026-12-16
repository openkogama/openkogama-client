using System;
using System.Collections.Generic;
using MV.WorldObject;

namespace Assets.Scripts.WorldObjectTypes.EditablePickupItem
{
    public abstract class MVEditablePickupItemBase : MVPickupItemBase
    {
        private MVEditablePickupItemBaseBlueprint blueprint;

        public new MVEditablePickupItemBaseObject BaseObject
        {
            get
            {
                return (MVEditablePickupItemBaseObject)base.BaseObject;
            }
            private set
            {
                base.BaseObject = value;
            }
        }

        public MVEditablePickupItemBase(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects)
            : base(data, worldObjects)
        {
            interactionFlags |= InteractionFlags.SelectionRequiresEditGroup | InteractionFlags.HasSettings;
        }

        private new void SetupUseInteractor() { }
        public override void Initialize() { }
        public override void OnDataUpdate() { }
        private void OnDataUpdateBlueprintReq() { }
        public void UpdateUseInteractor(Dictionary<object, object> useInteractorData) { }
        protected override bool IsSameWeapon(PickupItem pickupItem) { return default; }
        public abstract ValueTuple<IntVector, IntVector> GetEditPoints();
    }
}
