using System;
using UnityEngine.Events;
using UnityEngine.EventSystems;

internal interface IDeathPromotionSelector : IEventSystemHandler
{
    void TryShowPromotionOrAd(UnityAction<bool, bool> onPromotionPopped);
}
