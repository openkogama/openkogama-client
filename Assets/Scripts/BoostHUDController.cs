using System;
using System.Collections.Generic;
using GameMeterVisuals;
using UnityEngine;
using UnityEngine.UI;

public class BoostHUDController : MonoBehaviour
{
    [SerializeField]
    private HorizontalLayoutGroup content;
    [SerializeField]
    private CanvasGroup canvasGroup;
    [SerializeField]
    private SlideOnClick slideOnClick;
    [SerializeField]
    private BoostImageController boostImageController;
    [SerializeField]
    private int boosterWidth = 100;
    private List<GameObject> currentBoosts = new List<GameObject>();

    public BoostHUDController() { }

    private void Start() { }

    private void SetupHUD()
    {
        CreateActiveBoosts();
        SetupTransform();
    }

    private void SetupTransform() { }
    private void CreateActiveBoosts() { }

    private void OnDestroy()
    {
        if (MVGameControllerBase.IsAlive)
        {
            BoostController boostController = MVGameControllerBase.LocalPlayer.BoostController;
            boostController.BoostCountChanged = (Action)Delegate.Remove(boostController.BoostCountChanged, new Action(CreateActiveBoosts));
        }
    }
}
