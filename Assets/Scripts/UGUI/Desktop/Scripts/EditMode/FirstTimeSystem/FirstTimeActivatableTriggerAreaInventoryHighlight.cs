using System;
using MV.WorldObject.MetaData;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UGUI.Desktop.Scripts.EditMode.FirstTimeSystem
{
    public class FirstTimeActivatableTriggerAreaInventoryHighlight : FirstTimeActivatableElementBase
    {
        [SerializeField]
        private bool insideInventory;
        [SerializeField]
        private TabMenu tabGroup;
        [SerializeField]
        private InventorySlots slots;
        private bool showing;
        private const InventoryCategoryType ItemCategory = InventoryCategoryType.AdvancedLogic;
        private readonly WorldObjectTypeInShopChecker inShopChecker = new WorldObjectTypeInShopChecker();
        private readonly FirstTimeGuiHandler firstTimeGuiHandler = new FirstTimeGuiHandler();

        public override bool CanShow { get => default; }

        public FirstTimeActivatableTriggerAreaInventoryHighlight() { }

        public override void OnShow() { }
        private void DoShowing() { }
        protected override void OnDestroy() { }
        protected override void OnFirstTimeState(FirstTimeState firstTimeState, FirstTimeEvent latestFirstTimeEvent) { }

        private void Register()
        {
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IFirstTimeElementActivator x, BaseEventData y) =>
            {
                x.RegisterActivatableElement(this);
            });
            isRegistered = true;
        }
    }
}
