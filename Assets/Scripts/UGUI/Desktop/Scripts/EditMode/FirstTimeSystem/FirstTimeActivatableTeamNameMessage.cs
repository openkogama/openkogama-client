using System;
using MV.WorldObject;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UGUI.Desktop.Scripts.EditMode.FirstTimeSystem
{
    public class FirstTimeActivatableTeamNameMessage : FirstTimeActivatableButtonPointer
    {
        [SerializeField]
        private bool inventoryButton;
        private readonly WorldObjectTypeInShopChecker inShopChecker = new WorldObjectTypeInShopChecker();

        public override bool CanShow
        {
            get
            {
                bool flag = inShopChecker.IsItemInShop(WorldObjectType.TeamEditor);
                if (!flag)
                {
                    Register();
                }
                bool isBlocked = IsBlocked;
                bool activeInHierarchy = gameObject.activeInHierarchy;
                bool flag2 = MVGameControllerBase.Game.TeamManager.GetTeamList().Count > 1;
                return !isBlocked && activeInHierarchy && inventoryButton && flag && flag2;
            }
        }

        public FirstTimeActivatableTeamNameMessage() { }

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
