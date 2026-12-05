using System;

public class FirstTimeActivatablePopupTimedParentToGameobject : FirstTimeActivatablePopupTimed
{
    public FirstTimeActivatablePopupTimedParentToGameobject() { }

    public override void OnShow()
    {
        if (!isShown)
        {
            isShown = true;
            CreatePopup();
            ParentPopupToGameObject();
        }
    }
}
