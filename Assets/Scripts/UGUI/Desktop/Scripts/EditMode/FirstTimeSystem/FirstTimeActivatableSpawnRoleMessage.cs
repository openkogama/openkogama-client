using System;
using MV.WorldObject;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UGUI.Desktop.Scripts.EditMode.FirstTimeSystem
{
    public class FirstTimeActivatableSpawnRoleMessage : FirstTimeActivatableButtonPointer
    {
        [SerializeField]
        private bool inventoryButton;
        private readonly WorldObjectTypeInShopChecker inShopChecker = new WorldObjectTypeInShopChecker();

        public override bool CanShow
        {
            get
            {
                bool flag = inShopChecker.IsItemInShop(WorldObjectType.AvatarSpawnRoleCreator);
                if (!flag)
                {
                    Register();
                }
                bool isBlocked = IsBlocked;
                bool activeInHierarchy = gameObject.activeInHierarchy;
                return !isBlocked && activeInHierarchy && inventoryButton && flag;
            }
        }

        public FirstTimeActivatableSpawnRoleMessage() { }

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
