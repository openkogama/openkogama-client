using System;
using UnityEngine;
using UnityEngine.UI;

public abstract class ManageItemPage : MonoBehaviour
{
    protected ManageItemPage() { }

    public abstract void Initialize(RawImage image, InventoryItem item);
}
