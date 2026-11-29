using System;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UGUI.Portal.Scripts.Utils
{
    public class NestedScrollRect : ScrollRect
    {
        private bool routeToParent;

        public NestedScrollRect() { }

        private void DoForParents<T>(Action<T> action) where T : IEventSystemHandler { }
        public override void OnInitializePotentialDrag(PointerEventData eventData) { }
        public override void OnDrag(PointerEventData eventData) { }
        public override void OnBeginDrag(PointerEventData eventData) { }
        public override void OnEndDrag(PointerEventData eventData) { }
    }
}
