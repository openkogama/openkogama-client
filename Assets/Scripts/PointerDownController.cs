using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class PointerDownController : MonoBehaviour, IPointerDownHandler
{
    private bool isInitialized;
    private UnityAction pointerDownCallback;

    public PointerDownController() { }

    public void Initialize(UnityAction pointerDownCallback) { }
    public void OnPointerDown(PointerEventData eventData) { }
}
