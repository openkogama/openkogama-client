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

        public override bool CanShow { get => default; }

        public FirstTimeActivatableClientShopInventoryGotoCategory() { }

        public override void OnShow() { }
        private void DoShowing() { }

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
