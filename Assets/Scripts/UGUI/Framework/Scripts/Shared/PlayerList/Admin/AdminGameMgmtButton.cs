using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UGUI.Framework.Scripts.Shared.PlayerList.Admin
{
    public class AdminGameMgmtButton : MonoBehaviour
    {
        [SerializeField]
        private AdminGameMgmtController adminGameMgmtPrefab;

        public AdminGameMgmtButton() { }

        public void OpenAdminGameMgmt()
        {
            AdminGameMgmtController adminGameMgmt = Instantiate(adminGameMgmtPrefab);
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
            {
                x.Push(adminGameMgmt.gameObject, UIPushOption.Blocking, null, UIGroupFlags.InventoryUISubMenu);
            });
        }
    }
}
