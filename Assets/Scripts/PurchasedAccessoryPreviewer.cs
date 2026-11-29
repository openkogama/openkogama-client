using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PurchasedAccessoryPreviewer : MonoBehaviour
{
    [SerializeField]
    private Image image;
    [SerializeField]
    private StreamedSpriteToImageManual imageLoader;
    [SerializeField]
    private Image background;
    [SerializeField]
    private Image backgroundGlow;
    [SerializeField]
    private float imageDisplayTime;
    [SerializeField]
    private float imageBounceEffectTime;
    [SerializeField]
    private AnimationCurve bounceEffect;
    [SerializeField]
    private AnimationCurve fadeEffect;
    private float currentTime;
    private AccessoryDataClient[] previewData;
    private int currentStreamingAssetIndex;
    private Color targetColorBackground;
    private Color targetColorGlow;
    private int targetHeight;

    public PurchasedAccessoryPreviewer() { }

    public void Initialize(AccessoryDataClient[] previewAccessories) { }
    private void OnShow() { }
    private string GetImageUrl(AccessoryDataClient accessoryDataClient) { return default; }
    private IEnumerator DisplayAndFadeImages() { return default; }
    private void EvaluateImageAtTime(float bounceTime, float colorTime) { }
}
