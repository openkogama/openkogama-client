using System;
using UnityEngine;

public class FirstTimeActivatableRewardFirstLobby : FirstTimeActivatableSetEventOnShow
{
    public FirstTimeActivatableRewardFirstLobby() { }

    public override void OnShow()
    {
        base.OnShow();
        Debug.Log(FirstTimeEvent);
    }
}
