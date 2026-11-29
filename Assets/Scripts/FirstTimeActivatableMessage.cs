using System;
using UnityEngine;

public abstract class FirstTimeActivatableMessage : FirstTimeActivatableElementBase
{
    [SerializeField]
    private FirstTimeEventMessage firstTimeEventMessagePrefab;
    [SerializeField]
    private Transform firstTimeMessageParentTransform;
    protected FirstTimeEventMessage firstTimeEventMessage;

    public override bool CanShow { get => default; }

    protected FirstTimeActivatableMessage() { }

    public override void OnShow() { }
    public void FadeOut() { }
    public void DoDisabled() { }
    private void OnFinished(GameObject firstTimeEventMessage) { }
    protected void DestroyMessage() { }
}
