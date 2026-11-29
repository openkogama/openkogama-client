using System;
using System.Collections.Generic;
using UnityEngine;

public class TouristPromotionExternalEvaluator : MonoBehaviour
{
    [SerializeField]
    private TouristPromotion creyGamesPrefab;
    [SerializeField]
    private TouristPromotion customPromotionPrefab;
    private List<TouristPromotionExternalDef> availablePromotions;

    private class TouristPromotionExternalDef
    {
        public TouristPromotion Promotion { get; private set; }
        public int FrequencyPercent { get; private set; }

        public TouristPromotionExternalDef(TouristPromotion promotion, int frequencyPercent) { }
    }

    public TouristPromotionExternalEvaluator() { }

    public void Start() { }
    public bool TryGetExternalPromotion(out TouristPromotion externalPromotion) { externalPromotion = default; return default; }
}
