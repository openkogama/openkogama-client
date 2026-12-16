using System;
using UnityEngine;
using UnityEngine.UI;

public class ToggleStateHandlerTransparent : ToggleStatHandlerBase
{
    [SerializeField]
    private float toggled = 1f;
    [SerializeField]
    private float notToggled = 0.3f;

    public ToggleStateHandlerTransparent() { }

    protected override void UpdateToggleState()
    {
        Image currentImage = CurrentImage;
        Color color = currentImage.color;
        color.a = (toggleState ? toggled : notToggled);
        currentImage.color = color;
    }
}
