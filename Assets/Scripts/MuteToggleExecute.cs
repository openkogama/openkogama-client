using System;
using UnityEngine.Events;

public class MuteToggleExecute : ToggleHandler
{
    public MuteToggleExecute() { }

    public override void ExecuteToggleState(bool toggleState, UnityAction<bool> toggleCallback)
    {
        MainCameraManager.Mute = toggleState;
        toggleCallback(toggleState);
    }
}
