using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking;
using UnityEngine.UI;

public class CustomTouristPromotion : TouristPromotion
{
    [SerializeField]
    private GameObject adContinueButton;
    [SerializeField]
    private Image graphics;

    public CustomTouristPromotion() { }

    protected override void Start() { }
    private void StreamingAssetCallback(UnityWebRequest www) { }
    public void Continue() { }
    public void Signup() { }
    public void CustomRedirect() { }
}
