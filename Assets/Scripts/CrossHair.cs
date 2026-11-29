using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CrossHair : MonoBehaviour, IGUICrossHair
{
    [SerializeField]
    private Image crossHair;
    [SerializeField]
    private GameObject ammoRoot;
    [SerializeField]
    private UnityEngine.UI.Text ammoCount;
    [SerializeField]
    private Image chargeFill;
    [SerializeField]
    private float toggleInterval;
    [SerializeField]
    private Image hitIndicatorImage;
    [SerializeField]
    private AnimationCurve fadeCurve;
    private float timeSinceLastToggle;
    private bool isFillOn;

    public bool Visible { get => default; set { } }

    public CrossHair() { }

    public void ShowHasHitEffect() { }
    private IEnumerator HitIndicatorAnimation() { return default; }
    public void UpdateCrossHair(PickupItem pickupItem) { }
    private void UpdateAmmoCount(PickupItem pickupItem) { }
    private void UpdateChargeState(PickupItem pickupItem) { }
    private void UpdateCrosshairColor(PickupItem pickupItem) { }
}
