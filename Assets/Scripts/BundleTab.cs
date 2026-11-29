using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking;
using UnityEngine.UI;

public class BundleTab : TabMenuButtonBase
{
    [SerializeField]
    private UnityEngine.UI.Button button;
    [SerializeField]
    private RectTransform rectTransform;
    [SerializeField]
    private float offsetX;
    [SerializeField]
    private float lerpTime;
    [SerializeField]
    private Image icon;
    [SerializeField]
    private RawImage levelBadge;
    [SerializeField]
    private UnityEngine.UI.Text timeLimitText;
    [SerializeField]
    private GameObject redDot;
    [SerializeField]
    private UnityEngine.UI.Text redDotCount;
    private Texture2D badgeTextureAsset;
    private float startPos;
    private float startTime;
    private int highlightId;

    public BundleTab() { }

    public override void Initialize(int tabId, string categoryName) { }
    private void SetLevelBadge() { }
    private void OnDestroy() { }
    private void OnBadgeLoaded(UnityWebRequest www) { }
    public override void SetAsSelected() { }
    public override void SetAsDeselected() { }
    private void OnDisable() { }
    private IEnumerator LerpToSize(float size) { return default; }
}
