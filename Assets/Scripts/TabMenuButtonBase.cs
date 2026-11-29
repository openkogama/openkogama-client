using System;
using UnityEngine;

public abstract class TabMenuButtonBase : MonoBehaviour
{
    protected TabMenuButtonBase() { }

    public abstract void Initialize(int tabId, string categoryName);
    public abstract void SetAsDeselected();
    public abstract void SetAsSelected();
}
