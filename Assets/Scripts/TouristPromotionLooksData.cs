using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TouristPromotionLooksData : MonoBehaviour
{
    [SerializeField]
    private List<PromotionLooksData> promotionData;
    private int promotionIndex;
    private bool initialized;
    private List<int> portalsIndices;
    private List<int> embeddedIndices;

    [Serializable]
    private struct PromotionLooksData
    {
        public Image PromotionImage;
        public string PromotionText;
        public bool ValidOnKogamaPortal;
        public bool ValidOnAnonymousExternalPortal;
    }

    public TouristPromotionLooksData() { }

    public void RandomizePromotion(bool embedded) { }
    public Image GetPromotionImage() { return default; }
    public string GetPromotionText() { return default; }
}
