using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UGUI.Desktop.Scripts.EditMode.FirstTimeSystem
{
    public class FirstTimeActivatableTriggerAreaMessage : FirstTimeActivatableButtonPointer
    {
        [SerializeField]
        private bool inventoryButton;
        private readonly WorldObjectTypeInShopChecker inShopChecker;

        public override bool CanShow { get => default; }

        public FirstTimeActivatableTriggerAreaMessage() { }

        private void Register() { }
    }
}
