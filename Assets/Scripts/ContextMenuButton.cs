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

    public void Initialize(string buttonText, UnityAction onClickCallback) { }
    public void Initialize(string buttonText) { }
    public void OnPointerDown(PointerEventData eventData) { }
}
