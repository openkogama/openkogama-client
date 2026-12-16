using System;
using UnityEngine.EventSystems;

namespace UGUI.Desktop.Scripts.PlayMode.LobbyState.MenuButtons
{
    public class AdminObserveButton : AdminMenuButton
    {
        public AdminObserveButton() { }

        protected override void DoAction()
        {
            MVGameControllerBase.OperationRequests.Observe();
            if (!MVGameControllerBase.WebPlayAsTouch)
            {
                MVGameControllerDesktop.LockCursorManager.CursorLock = true;
            }
            if (shouldPop)
            {
                ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
                {
                    x.Pop();
                });
            }
        }
    }
}
