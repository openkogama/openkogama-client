using System;
using System.Collections.Generic;
using UnityEngine;

public class TouristPromotionExternalEvaluator : MonoBehaviour
{
    [SerializeField]
    private TouristPromotion creyGamesPrefab;
    [SerializeField]
    private TouristPromotion customPromotionPrefab;
    private List<TouristPromotionExternalDef> availablePromotions = new List<TouristPromotionExternalDef>();

    private class TouristPromotionExternalDef
    {
        public TouristPromotion Promotion { get; private set; }
        public int FrequencyPercent { get; private set; }

        public TouristPromotionExternalDef(TouristPromotion promotion, int frequencyPercent)
        {
            Promotion = promotion;
            FrequencyPercent = frequencyPercent;
        }
    }

    public TouristPromotionExternalEvaluator() { }

    public void Start()
    {
        availablePromotions.Add(new TouristPromotionExternalDef(creyGamesPrefab, MVGameControllerBase.Game.CreySettings.TouristPromotionCreyFrequencyPercent));
        availablePromotions.Add(new TouristPromotionExternalDef(customPromotionPrefab, MVGameControllerBase.Game.CustomTouristPromotionSettings.FrequencyPercent));
    }

    public bool TryGetExternalPromotion(out TouristPromotion externalPromotion)
    {
        externalPromotion = null;
        if (MVGameControllerBase.GameSessionData.embedded)
        {
            return false;
        }
        return externalPromotion != null;
    }
}
