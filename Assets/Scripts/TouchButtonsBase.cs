using System;
using UnityEngine;

public abstract class TouchButtonsBase : MonoBehaviour
{
    protected TouchButtonsBase() { }

    public abstract void ShowEUseIcon(ShowUseOption option);
    public abstract void HideEUseIcon();
}
