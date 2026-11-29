using System;
using UnityEngine;

public class ToggleStateHandlerTransparent : ToggleStatHandlerBase
{
    [SerializeField]
    private float toggled;
    [SerializeField]
    private float notToggled;

    public ToggleStateHandlerTransparent() { }

    protected override void UpdateToggleState() { }
}
