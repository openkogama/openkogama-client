using System;

public class FirstFrameUpdateActorReady : IUpdatecontrollerSubscriberUpdate
{
    private bool localPlayerIsReady;
    private bool firstFrameCallbackDone;
    public Action callbacks;

    public FirstFrameUpdateActorReady() { }

    private void OnLocalPlayerReady() { }
    public void UpdateControllerUpdate() { }
    public void UpdateControllerFixedUpdate() { }
}
