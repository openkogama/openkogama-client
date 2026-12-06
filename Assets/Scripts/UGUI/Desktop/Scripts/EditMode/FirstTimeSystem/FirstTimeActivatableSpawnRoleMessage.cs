using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UGUI.Desktop.Scripts.EditMode.FirstTimeSystem
{
    public class FirstTimeActivatableSpawnRoleMessage : FirstTimeActivatableButtonPointer
    {
        [SerializeField]
        private bool inventoryButton;
        private readonly WorldObjectTypeInShopChecker inShopChecker;

        public override bool CanShow { get => default; }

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
