using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PurchaseSoundManager : MonoBehaviour, IPurchaseSoundManager
{
    [SerializeField]
    private AudioSource purchaseSound;
    private bool surpressSound;

    public PurchaseSoundManager() { }

    private void Start() { }
    private void ProductPurchaseResponseHandler(int returnCode, Dictionary<object, object> purchaseResponseData) { }
    public void SurpressSoundOnce() { }
    public void PlayPurchaseSound() { }
}
