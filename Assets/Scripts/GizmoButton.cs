using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class GizmoButton : MonoBehaviour, IPointerDownHandler
{
    [SerializeField]
    private GizmoAction gizmoAction;

    public GizmoButton() { }

    public void OnPointerDown(PointerEventData eventData) { }
}
