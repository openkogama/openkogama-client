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
    private float toggleInterval = 0.1f;
    [SerializeField]
    private Image hitIndicatorImage;
    [SerializeField]
    private AnimationCurve fadeCurve;
    private float timeSinceLastToggle;
    private bool isFillOn = true;

    public bool Visible
    {
        get
        {
            return gameObject.activeSelf;
        }
        set
        {
            gameObject.SetActive(value);
        }
    }

    public CrossHair() { }

    public void ShowHasHitEffect()
    {
        if (hitIndicatorImage != null && gameObject.activeSelf)
        {
            StopAllCoroutines();
            StartCoroutine(HitIndicatorAnimation());
        }
    }

    private IEnumerator HitIndicatorAnimation()
    {
        float timer = 0f;
        float targetTime = fadeCurve.keys[fadeCurve.length - 1].time;
        Color hitIndicatorColor = crossHair.color;
        while (timer < targetTime)
        {
            hitIndicatorColor.a = fadeCurve.Evaluate(timer);
            hitIndicatorImage.color = hitIndicatorColor;
            timer += Time.deltaTime;
            yield return null;
        }
        hitIndicatorImage.color = Color.clear;
    }

    public void UpdateCrossHair(PickupItem pickupItem)
    {
        int quantity = pickupItem.Quantity;
        Color crossHairColor = pickupItem.CrossHairColor;
        float chargeState = pickupItem.ChargeState;
        if ((quantity == 0 && ammoCount.isActiveAndEnabled && !pickupItem.IsAmmoEmpty) || pickupItem.HasUnlimitedAmmo)
        {
            ammoCount.text = "∞";
        }
        else
        {
            ammoCount.text = quantity.ToString();
        }
        if (quantity > 0 && !ammoCount.isActiveAndEnabled)
        {
            ammoCount.gameObject.SetActive(value: true);
        }
        if (chargeState <= 0f)
        {
            isFillOn = true;
            if (chargeFill.isActiveAndEnabled)
            {
                chargeFill.gameObject.SetActive(value: false);
            }
        }
        if (chargeState > 0f && !chargeFill.isActiveAndEnabled)
        {
            chargeFill.gameObject.SetActive(value: true);
        }
        if (crossHair != null)
        {
            crossHair.color = crossHairColor;
        }
        if (!(chargeState > 0f))
        {
            return;
        }
        chargeFill.fillAmount = chargeState;
        chargeFill.enabled = isFillOn;
        if (chargeState >= 0.99f)
        {
            timeSinceLastToggle += Time.deltaTime;
            if (timeSinceLastToggle > toggleInterval)
            {
                isFillOn = !isFillOn;
                timeSinceLastToggle = 0f;
            }
        }
    }

    private void UpdateAmmoCount(PickupItem pickupItem)
    {
        int quantity = pickupItem.Quantity;
        if (quantity == 0 && !pickupItem.HasUnlimitedAmmo)
        {
            ammoCount.gameObject.SetActive(value: false);
            return;
        }
        ammoCount.gameObject.SetActive(value: true);
        bool hasUnlimitedAmmo = pickupItem.HasUnlimitedAmmo;
        string text = (hasUnlimitedAmmo ? "∞" : (pickupItem.HasPercentageAmmo ? string.Format("{0} %", quantity) : string.Format("{0} / {1}", quantity, pickupItem.MaxAmmo)));
        ammoCount.text = text;
        int num = (hasUnlimitedAmmo ? 200 : 60);
        ammoCount.fontSize = num;
        ammoCount.resizeTextMaxSize = num;
        float x = (hasUnlimitedAmmo ? 200f : 320f);
        RectTransform rectTransform = ammoRoot.transform as RectTransform;
        rectTransform.sizeDelta = new Vector2(x, rectTransform.sizeDelta.y);
    }

    private void UpdateChargeState(PickupItem pickupItem)
    {
        float chargeState = pickupItem.ChargeState;
        if (chargeState <= 0f)
        {
            isFillOn = true;
            chargeFill.gameObject.SetActive(value: false);
            return;
        }
        chargeFill.gameObject.SetActive(value: true);
        chargeFill.fillAmount = chargeState;
        chargeFill.enabled = isFillOn;
        if (chargeState >= 0.99f)
        {
            timeSinceLastToggle += Time.deltaTime;
            if (timeSinceLastToggle > toggleInterval)
            {
                timeSinceLastToggle = 0f;
                isFillOn = !isFillOn;
            }
        }
    }

    private void UpdateCrosshairColor(PickupItem pickupItem)
    {
        if (crossHair != null)
        {
            Color crossHairColor = pickupItem.CrossHairColor;
            crossHairColor.a = crossHair.color.a;
            crossHair.color = crossHairColor;
        }
    }
}
