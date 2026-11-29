using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class FirstTimeActivatablePopup : FirstTimeActivatableElementBase
{
    [SerializeField]
    private FirstTimeEventPopup popupPrefab;
    [SerializeField]
    private List<UIPushOption> pushOptions;
    [SerializeField]
    protected bool skipAllowed;
    protected FirstTimeEventPopup popup;

    public override bool CanShow { get => default; }

    public FirstTimeActivatablePopup() { }

    public override void OnShow() { }
    protected virtual new void DoShow() { }
    protected void CreatePopup() { }
    private void PushToStack() { }
    private void OnPop() { }
}
