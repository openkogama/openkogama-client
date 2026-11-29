using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TabMenuButtonAccessory : TabMenuButtonBase, IHighlightedElement
{
    [SerializeField]
    private UnityEngine.UI.Button button;
    [SerializeField]
    private LayoutElement layoutElement;
    [SerializeField]
    private List<AccessoryTabDef> tabDefs;
    [SerializeField]
    private float selectedTabHeight;
    [SerializeField]
    private float lerpTime;
    [SerializeField]
    private GameObject redDot;
    [SerializeField]
    private UnityEngine.UI.Text redDotCount;
    private float startTime;
    private Graphic icon;
    private float defaultHeight;
    private AccessoryCategoryClient category;

    [Serializable]
    private struct AccessoryTabDef
    {
        public AccessoryCategoryClient tabID;
        public Graphic streamedImagePrefab;
    }

    public TabMenuButtonAccessory() { }

    public override void Initialize(int tabId, string categoryName) { }
    public void UpdateHighlightState() { }
    public override void SetAsSelected() { }
    public override void SetAsDeselected() { }
    private IEnumerator LerpToSize(float size) { return default; }
}
