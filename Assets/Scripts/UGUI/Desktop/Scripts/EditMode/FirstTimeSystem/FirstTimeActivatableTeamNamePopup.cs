using MV.WorldObject;
using System;
using MV.WorldObject.MetaData;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UGUI.Desktop.Scripts.EditMode.FirstTimeSystem
{
    public class FirstTimeActivatableTeamNamePopup : FirstTimeActivatableElementBase
    {
        [SerializeField]
        private bool insideInventory;
        [SerializeField]
        private TabMenu tabGroup;
        [SerializeField]
        private InventorySlots slots;
        private bool showing;
        private const InventoryCategoryType ItemCategory = InventoryCategoryType.Logic;
        private readonly WorldObjectTypeInShopChecker inShopChecker = new WorldObjectTypeInShopChecker();
        private readonly FirstTimeGuiHandler firstTimeGuiHandler = new FirstTimeGuiHandler();

        public override bool CanShow
        {
            get
            {
                if (!FirstTimeEventManager.HasFirstTimeEventOccured(PrerequisiteEvent))
                {
                    return false;
                }
                bool flag = inShopChecker.IsItemInShop(WorldObjectType.TeamEditor);
                if (!flag)
                {
                    Register();
                }
                bool isBlocked = IsBlocked;
                bool activeInHierarchy = gameObject.activeInHierarchy;
                bool flag2 = slots.transform.childCount > 0;
                bool flag3 = MVGameControllerBase.Game.TeamManager.GetTeamList().Count > 1;
                return !isBlocked && activeInHierarchy && flag2 && insideInventory && flag && flag3;
            }
        }

        public FirstTimeActivatableTeamNamePopup() { }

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
            firstTimeGuiHandler.OpenTab(tabGroup.gameObject, (int)ItemCategory);
            if (slots.transform.childCount > 0)
            {
                int itemSlot = firstTimeGuiHandler.GetItemSlot(MVWorldObjectDocumentationType.TeamEditor, tabGroup.gameObject, (int)ItemCategory, slots, 0);
                firstTimeGuiHandler.HighlightInCategoryAtSlot(tabGroup.gameObject, (int)ItemCategory, itemSlot);
            }
        }

        protected override void OnDestroy()
        {
            if (isRegistered)
            {
                if (FirstTimeEventManager.HasFirstTimeEventOccured(PrerequisiteEvent))
                {
                    FirstTimeEventManager.SetFirstTimeEvent(FirstTimeEvent);
                }
                base.OnDestroy();
            }
        }

        protected override void OnFirstTimeState(FirstTimeState firstTimeState, FirstTimeEvent latestFirstTimeEvent)
        {
            if (!firstTimeState.HasFirstTimeEventOccured(firstTimeEvent) && !isRegistered)
            {
                Register();
            }
            else if (firstTimeState.HasFirstTimeEventOccured(firstTimeEvent) && FirstTimeEventManager.HasFirstTimeEventOccured(PrerequisiteEvent))
            {
                UnRegister();
                UnityEngine.Object.Destroy(this);
            }
        }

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
