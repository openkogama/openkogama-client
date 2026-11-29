using System;
using MV.WorldObject.MetaData;
using UnityEngine;
using UnityEngine.EventSystems;

public class FirstTimeEventSkipPopup : MonoBehaviour
{
    private FirstTimeActivatableElementBase targetElement;
    private FirstTimeEvent eventToSkip;

    public FirstTimeEventSkipPopup() { }

    public void Initialize(FirstTimeEvent firstTimeEvent, FirstTimeActivatableElementBase elementToSkip) { }
    public void Ok() { }
    public void Cancel() { }
}
