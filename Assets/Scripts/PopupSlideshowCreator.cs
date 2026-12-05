using System;
using UnityEngine;
using UnityEngine.EventSystems;
using Object = UnityEngine.Object;

public class PopupSlideshowCreator : MonoBehaviour
{
    [SerializeField]
    private PopupSlideshowController popupSlideshow;

    public PopupSlideshowCreator() { }

    public void OnClick()
    {
        PopupSlideshowController slideshow = Object.Instantiate(popupSlideshow);
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
        {
            x.Push(slideshow.gameObject, UIPushOption.InvisibleBlocker, null, UIGroupFlags.Popup);
        });
    }
}
