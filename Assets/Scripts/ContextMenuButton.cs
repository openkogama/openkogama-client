using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ContextMenuButton : MonoBehaviour, IPointerDownHandler
{
    [SerializeField]
    private UnityEngine.UI.Button button;
    [SerializeField]
    private UnityEngine.UI.Text text;

    public ContextMenuButton() { }

    public void Initialize(string buttonText, UnityAction onClickCallback)
    {
        text.text = buttonText;
        button.onClick.AddListener(onClickCallback);
    }

    public void Initialize(string buttonText)
    {
        text.text = buttonText;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IHandlePointerDownOnContextMenuButton x, BaseEventData y) =>
        {
            x.PointerIsDown();
        });
    }
}
