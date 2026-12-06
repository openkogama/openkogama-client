using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BoostHUDControllerDesktop : MonoBehaviour
{
    [SerializeField]
    private HorizontalLayoutGroup content;
    [SerializeField]
    private BoostImageController boostImageController;
    private List<GameObject> currentBoosts = new List<GameObject>();

    public BoostHUDControllerDesktop() { }

    private void Start()
    {
        BoostController boostController = MVGameControllerBase.LocalPlayer.BoostController;
        boostController.BoostCountChanged = (Action)Delegate.Combine(boostController.BoostCountChanged, new Action(CreateActiveBoosts));
    }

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
