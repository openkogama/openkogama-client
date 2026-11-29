using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class FirstTimeActivatableBazookaPopup : FirstTimeActivatableElementBase
{
    private Dictionary<MVWorldObjectDocumentationType, int> priorityDictionary;
    [SerializeField]
    private TabMenu tabGroup;
    [SerializeField]
    private InventorySlots slots;
    private bool showing;

    public override bool CanShow { get => default; }

    public FirstTimeActivatableBazookaPopup() { }

    public override void OnShow() { }
    private void DoShowing() { }
    protected override void OnDestroy() { }
}
