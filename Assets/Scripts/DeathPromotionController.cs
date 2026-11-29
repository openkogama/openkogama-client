using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class DeathPromotionController : MonoBehaviour, IDeathPromotionSelector
{
    [SerializeField]
    private TouristAdController touristAdController;
    [SerializeField]
    private RegisteredPromotionController registeredAdController;
    private IPromotionController adController;

    public DeathPromotionController() { }

    public void Initialize() { }
    public void TryShowPromotionOrAd(UnityAction<bool, bool> onPromotionPopped) { }
}
