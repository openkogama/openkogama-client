using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class HoverEnabler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField]
    private GameObject objectToEnable;
    [SerializeField]
    private GameObject objectToDisable;

    public HoverEnabler() { }

    public void OnPointerEnter(PointerEventData eventData) { }
    public void OnPointerExit(PointerEventData eventData) { }
    private void OnDisable() { }
}
