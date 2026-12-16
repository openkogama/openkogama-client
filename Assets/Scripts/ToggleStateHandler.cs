using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(UnityEngine.UI.Button))]
public class ToggleStateHandler : ToggleStatHandlerBase
{
    [SerializeField]
    private Sprite toggleOn;
    [SerializeField]
    private Sprite toggleOff;

    public ToggleStateHandler() { }

    protected override void UpdateToggleState()
    {
        Image currentImage = CurrentImage;
        if (currentImage != null && currentImage.sprite != null)
        {
            currentImage.sprite = (toggleState ? toggleOn : toggleOff);
        }
    }
}
