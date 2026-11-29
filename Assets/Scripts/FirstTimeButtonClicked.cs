using System;
using MV.WorldObject.MetaData;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(UnityEngine.UI.Button))]
public class FirstTimeButtonClicked : FirstTimeEventHandler
{
    private bool isReady;
    private bool buttonHasBeenClicked;
    [SerializeField]
    private UnityEngine.UI.Button button;
    [SerializeField]
    private FirstTimeActivatableElementBase firstTimeActivatableElementBase;

    public FirstTimeButtonClicked() { }

    private void Start() { }
    private void FirstTimeStateReceiver(FirstTimeState firstTimeState, FirstTimeEvent latestFirstTimeEvent) { }
    private void Clicked() { }
    private void HandleFirstTimeEvent() { }
    private void OnDestroy() { }
}
