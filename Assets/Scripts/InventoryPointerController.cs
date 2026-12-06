using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryPointerController : MonoBehaviour
{
    private int bubbleId;
    [SerializeField]
    protected UnityEngine.UI.Button button;
    [SerializeField]
    protected RectTransform pointToTransform;
    [SerializeField]
    protected Vector2 pointerBodyDirectionOffset;
    [SerializeField]
    protected List<RectTransform> bubbleContent;
    [SerializeField]
    protected float bubbleLifetimeWhileShown = float.MaxValue;
    [SerializeField]
    private UnityEngine.UI.Button openButton;
    private int slotToHighlight;
    private int categoryToOpen;
    private UnityEngine.UI.Button open;

    public InventoryPointerController() { }

    private void Start()
    {
        PlayerInventoryRepository playerInventoryRepository = MVGameControllerBase.EditModeUI.PlayerInventoryRepository;
        playerInventoryRepository.OnInventoryItemAdded = (Action<int, int>)Delegate.Combine(playerInventoryRepository.OnInventoryItemAdded, new Action<int, int>(CreateBubble));
    }

    public void CreateBubble(int category, int slot, bool showBubble) { }

    private void RemoveBubbles()
    {
        ClearImmediate();
    }

    private void OpenAtSlot()
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IPlayerInventory x, BaseEventData y) =>
        {
            x.ActivateAtCategoryWithSlot(UIPushOption.Blocking, categoryToOpen, slotToHighlight);
        });
        ClearImmediate();
    }

    private void ClearImmediate()
    {
        button.onClick.RemoveListener(RemoveBubbles);
        if (open != null)
        {
            open.onClick.RemoveListener(OpenAtSlot);
        }
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (TextBubbleController x, BaseEventData y) =>
        {
            x.ClearBubblesOfTypeImmediately(bubbleId);
        });
    }
}
