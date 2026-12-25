using MV.Common;
using System;
using System.Collections.Generic;
using MV.WorldObject;
using WorldObjectInteractionSystem.UseSystem;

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

        private new void SetupUseInteractor()
        {
            if (useInteractor != null)
            {
                BaseObject.TriggerBoxEvents.TriggerEnter -= useInteractor.TriggerBoxEvents_TriggerEnter;
                BaseObject.TriggerBoxEvents.TriggerExit -= useInteractor.TriggerBoxEvents_TriggerExit;
                useInteractor.OnDestroy(Data);
                useInteractor = null;
            }
            useInteractor = new UseInteractor(blueprint, BaseObject.useInteractionRotator, false, BaseObject.TriggerBoxEvents.Collider, DoPickup, CheckCanUse);
            useInteractor.AddRequirement(new GameCoinLogic(BaseObject.useInteractionRotator));
            useInteractor.AddRequirement(new LevelBasedUseRequirement(BaseObject.useInteractionRotator));
            useInteractor.AddRequirement(new GameRankRequirement(BaseObject.useInteractionRotator, this, false));
            useInteractor.AddRequirement(new RewardedAdRequirement(BaseObject.useInteractionRotator));
            BaseObject.TriggerBoxEvents.TriggerEnter += useInteractor.TriggerBoxEvents_TriggerEnter;
            BaseObject.TriggerBoxEvents.TriggerExit += useInteractor.TriggerBoxEvents_TriggerExit;
        }

        public override void Initialize()
        {
            base.Initialize();
            blueprint = (MVEditablePickupItemBaseBlueprint)MVGameControllerBase.WOCM.GetWorldObjectClient(GroupId);
            SetupUseInteractor();
            OnDataUpdate();
            useInteractor.UpdateData(blueprint.Data);
        }

        public override void OnDataUpdate()
        {
            if (Data.ContainsKey(VariantIdKey))
            {
                pickupVariantId = (int)Data[VariantIdKey];
            }
            if (Data.ContainsKey(ItemTypeKey))
            {
                pickupItemType = (AvatarItemType)Data[ItemTypeKey];
            }
            if (blueprint != null)
            {
                OnDataUpdateBlueprintReq();
            }
        }

        private void OnDataUpdateBlueprintReq()
        {
            if (Data.TryGetValue(ItemDataKey, out object value) && value is Dictionary<object, object> dictionary)
            {
                dictionary[EditablePickupItemData.Keys.CubeModelId] = blueprint.CubeModelId;
                Data[ItemDataKey] = dictionary;
            }
            if (useInteractor != null)
            {
                useInteractor.UpdateData(blueprint.Data);
            }
        }

        public void UpdateUseInteractor(Dictionary<object, object> useInteractorData)
        {
            useInteractor.UpdateData(useInteractorData);
        }

        protected override bool IsSameWeapon(PickupItem pickupItem)
        {
            if (pickupItem.Type != pickupItemType || !(pickupItem is PickupItemEditable))
            {
                return false;
            }
            PickupItemEditable pickupItemEditable = (PickupItemEditable)pickupItem;
            if (pickupItemEditable.CubeModelPid != blueprint.CubeModelPid || !Data.ContainsKey(ItemDataKey))
            {
                return false;
            }
            return pickupItemEditable.IsSameItemData((Dictionary<object, object>)Data[ItemDataKey]);
        }

        public abstract ValueTuple<IntVector, IntVector> GetEditPoints();
    }
}
