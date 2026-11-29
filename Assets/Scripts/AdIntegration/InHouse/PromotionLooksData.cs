using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace AdIntegration.InHouse
{
    public class PromotionLooksData : MonoBehaviour
    {
        [SerializeField]
        private List<LooksData> promotionData;
        private int promotionIndex;
        private bool initialized;
        private List<int> portalsIndices;
        private List<int> embeddedIndices;

        [Serializable]
        private struct LooksData
        {
            public Image promotionImage;
            public string promotionText;
            public bool validOnKogamaPortal;
            public bool validOnAnonymousExternalPortal;
            [FormerlySerializedAs("inHouseActionType")]
            public PromotionActionType promotionActionType;
        }

        public PromotionLooksData() { }

        public void RandomizePromotion(bool embedded) { }
        public Image GetPromotionImage() { return default; }
        public string GetPromotionText() { return default; }
        public PromotionActionType GetActionType() { return default; }
        public string GetActionText(PromotionActionType promotionActionType) { return default; }
    }
}
