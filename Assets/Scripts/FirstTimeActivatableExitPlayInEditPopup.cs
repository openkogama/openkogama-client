using System;
using UnityEngine;
using Object = UnityEngine.Object;

public class FirstTimeActivatableExitPlayInEditPopup : FirstTimeActivatableMessage
{
    private bool setFirstTimeEventOnEnable;

    public FirstTimeActivatableExitPlayInEditPopup() { }

    protected override void OnDisable()
    {
        base.OnDisable();
        if (!IsEventAllowedInMode)
        {
            Object.Destroy(this);
        }
        else if (firstTimeEventMessage != null)
        {
            setFirstTimeEventOnEnable = true;
        }
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        if (setFirstTimeEventOnEnable)
        {
            DestroyMessage();
            FirstTimeEventManager.SetFirstTimeEvent(firstTimeEvent);
            setFirstTimeEventOnEnable = false;
        }
    }
}
