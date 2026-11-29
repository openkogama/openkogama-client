using System;

public class FirstTimeActivatableSetEventOnShow : FirstTimeActivatableElementBase
{
    private bool setFirstTimeEvent;

    public override bool CanShow { get => default; }

    public FirstTimeActivatableSetEventOnShow() { }

    private void Update() { }
    public override void OnShow() { }
}
