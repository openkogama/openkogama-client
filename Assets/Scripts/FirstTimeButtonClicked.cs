using System;
using MV.WorldObject.MetaData;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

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

    private void Start()
    {
        button.onClick.AddListener(Clicked);
        FirstTimeEventManager.SubscribeToFirstTimeState(FirstTimeStateReceiver);
    }

    private void FirstTimeStateReceiver(FirstTimeState firstTimeState, FirstTimeEvent latestFirstTimeEvent)
    {
        if (FirstTimeEventManager.HasFirstTimeEventOccured(firstTimeEvent))
        {
            Object.Destroy(this);
            return;
        }
        isReady = true;
        if (buttonHasBeenClicked)
        {
            HandleFirstTimeEvent();
        }
    }

    private void Clicked()
    {
        buttonHasBeenClicked = true;
        if (isReady)
        {
            HandleFirstTimeEvent();
        }
    }

    private void HandleFirstTimeEvent()
    {
        if (firstTimeActivatableElementBase != null && !FirstTimeEventManager.HasFirstTimeEventOccured(firstTimeActivatableElementBase.FirstTimeEvent))
        {
            FirstTimeEventManager.SetFirstTimeEvent(firstTimeActivatableElementBase.FirstTimeEvent);
        }
        FirstTimeEventManager.SetFirstTimeEvent(firstTimeEvent);
        Object.Destroy(this);
    }

    private void OnDestroy()
    {
        FirstTimeEventManager.UnSubscribeToFirstTimeState(FirstTimeStateReceiver);
        button.onClick.RemoveListener(Clicked);
    }
}
