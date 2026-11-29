using System;
using UnityEngine;
using UnityEngine.Events;

public class ToggleLogic : ToggleHandler
{
    [SerializeField]
    private ToggleStatHandlerBase toggleStatHandlerBase;

    public ToggleLogic() { }

    private void Update() { }
    public override void ExecuteToggleState(bool toggleState, UnityAction<bool> toggleCallback) { }
}
