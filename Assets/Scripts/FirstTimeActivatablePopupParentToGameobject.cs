using System;

public class FirstTimeActivatablePopupParentToGameobject : FirstTimeActivatablePopup
{
    public FirstTimeActivatablePopupParentToGameobject() { }

    protected override void DoShow() { }
    protected override void OnDestroy() { }
    private void OnGameObjectDestroyed() { }
    private void ParentToTransform() { }
}
