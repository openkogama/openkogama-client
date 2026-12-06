using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UGUI.Desktop.Scripts.PlayMode.LobbyState.MenuButtons
{
    public abstract class AdminMenuButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerUpHandler
    {
        [SerializeField]
        protected bool shouldPop;
        private bool isMouseOver;

        protected AdminMenuButton() { }

        protected abstract void DoAction();
        public void OnPointerUp(PointerEventData eventData) { }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (isMouseOver && eventData.button == PointerEventData.InputButton.Left)
            {
                DoAction();
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            isMouseOver = true;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            isMouseOver = false;
        }
    }
}
