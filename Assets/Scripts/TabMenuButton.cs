using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TabMenuButton : TabMenuButtonBase
{
    [SerializeField]
    private UnityEngine.UI.Text buttonText;
    [SerializeField]
    private UnityEngine.UI.Button button;

    public TabMenuButton() { }

    public override void Initialize(int tabId, string categoryName) { }
    public override void SetAsSelected() { }
    public override void SetAsDeselected() { }
}
