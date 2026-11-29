using System;
using UnityEngine;

public class InventoryItemMetaData : MonoBehaviour
{
    private int slotIndex;

    public int SlotIndex { get => default; }

    public InventoryItemMetaData() { }

    public void Initialize(int slotIndex) { }
}
