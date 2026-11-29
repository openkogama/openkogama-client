using System;

public class FirstTimeEventSetActiveOnEnable : FirstTimeActivatableElementBase
{
    public override bool CanShow { get => default; }

    public FirstTimeEventSetActiveOnEnable() { }

    public override void OnShow() { }
}
