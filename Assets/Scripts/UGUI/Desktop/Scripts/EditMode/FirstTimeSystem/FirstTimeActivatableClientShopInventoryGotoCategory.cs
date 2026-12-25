using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UGUI.Desktop.Scripts.EditMode.FirstTimeSystem
{
    public class FirstTimeActivatableClientShopInventoryGotoCategory : FirstTimeActivatableElementBase
    {
        [SerializeField]
        private bool insideInventory;
        private bool showing;

        public override bool CanShow
        {
            get
            {
                bool isBlocked = IsBlocked;
                bool activeInHierarchy = gameObject.activeInHierarchy;
                return !isBlocked && insideInventory && activeInHierarchy;
            }
        }

        public FirstTimeActivatableClientShopInventoryGotoCategory() { }

        public override void OnShow()
        {
            if (!showing)
            {
                DoShowing();
            }
        }

        private void DoShowing()
        {
            showing = true;
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (InventoryController x, BaseEventData y) =>
            {
                x.SelectTab(3, 0, 0);
            });
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (InventoryController x, BaseEventData y) =>
            {
                x.TabSelected(3);
            });
        }

        protected override void OnDestroy()
        {
            if (isRegistered)
            {
                FirstTimeEventManager.SetFirstTimeEvent(firstTimeEvent);
                UnRegister();
                FirstTimeEventManager.UnSubscribeToFirstTimeState(OnFirstTimeState);
            }
        }
    }
}
