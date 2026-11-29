using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryTurnPage : MonoBehaviour, IPointerEnterHandler
{
    [SerializeField]
    private bool pageForward;
    [SerializeField]
    private UnityEngine.UI.Button button;

    public InventoryTurnPage() { }

    private void Start() { }
    public void OnPointerEnter(PointerEventData eventData) { }
    private void TurnPage(IPagedTurned pagedTurned) { }
}
