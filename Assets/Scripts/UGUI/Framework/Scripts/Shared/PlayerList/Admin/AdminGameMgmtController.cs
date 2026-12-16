using System;
using UnityEngine;
using UnityEngine.UI;

namespace UGUI.Framework.Scripts.Shared.PlayerList.Admin
{
    public class AdminGameMgmtController : MonoBehaviour
    {
        [SerializeField]
        private UnityEngine.UI.Button shutdownSessionButton;

        public AdminGameMgmtController() { }

        public void Initialize() { }

        public void OnShutdownSessionClicked()
        {
            MVGameControllerBase.OperationRequests.ShutdownSession();
        }
    }
}
