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

    public void Initialize()
    {
        if (MVGameControllerBase.IsTouristSession)
        {
            adController = touristAdController;
        }
        else
        {
            adController = registeredAdController;
        }
        if (adController != null)
        {
            adController.Initialize();
        }
    }

    public void TryShowPromotionOrAd(UnityAction<bool, bool> onPromotionPopped)
    {
        if (adController != null && adController.IsPromotionOrAdWithoutPromotionAvailable)
        {
            adController.ShowPromotionOrAd(onPromotionPopped);
        }
        else
        {
            onPromotionPopped(false, false);
        }
    }
}
