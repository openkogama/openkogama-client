using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UGUI.Desktop.Scripts.EditMode.FirstTimeSystem
{
    public class FirstTimeActivatableTeamNameMessage : FirstTimeActivatableButtonPointer
    {
        [SerializeField]
        private bool inventoryButton;
        private readonly WorldObjectTypeInShopChecker inShopChecker;

        public override bool CanShow { get => default; }

        public FirstTimeActivatableTeamNameMessage() { }

        private void Register() { }
    }
}
