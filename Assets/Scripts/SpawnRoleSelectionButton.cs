using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class SpawnRoleSelectionButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerUpHandler
{
    [SerializeField]
    private SpawnRoleMenu spawnRoleMenu;
    private bool isMouseOver;

    public SpawnRoleSelectionButton() { }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left && IsOver(eventData))
        {
            spawnRoleMenu.OnSelectButtonPressed();
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left && IsOver(eventData))
        {
            spawnRoleMenu.OnSelectButtonPressed();
        }
    }

    private bool IsOver(PointerEventData eventData)
    {
        GameObject target = eventData.pointerCurrentRaycast.gameObject;
        return isMouseOver || (target != null && target.transform.IsChildOf(transform));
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
