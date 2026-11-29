using System;
using UnityEngine.EventSystems;

public class FirstTimeActivatableCubeTutorialPointer : FirstTimeActivatableButtonPointer
{
    private bool skipRequested;

    public override bool CanShow { get => default; }

    public FirstTimeActivatableCubeTutorialPointer() { }

    protected override void Start() { }
    public override void OnShow() { }
    private new void CreateBubble() { }
    protected override void OnDestroy() { }
    private new void Clear() { }
    private void OnSkipPressed() { }
}
