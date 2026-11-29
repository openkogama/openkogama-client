using System;
using UnityEngine.Events;

public interface IPromotionController
{
    bool IsPromotionOrAdWithoutPromotionAvailable { get; }

    void Initialize();
    void ShowPromotionOrAd(UnityAction<bool, bool> onPop);
}
