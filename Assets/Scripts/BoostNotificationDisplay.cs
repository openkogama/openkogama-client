using System;
using UnityEngine;
using UnityEngine.UI;

public class BoostNotificationDisplay : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text boostsActive;
    [SerializeField]
    private Image backgroundColor;
    [SerializeField]
    private Color boostActiveColor;
    [SerializeField]
    private Color boostInactiveColor;

    public BoostNotificationDisplay() { }

    private void Start()
    {
        BoostController boostController = MVGameControllerBase.Game.LocalPlayer.BoostController;
        boostController.BoostCountChanged = (Action)Delegate.Combine(boostController.BoostCountChanged, new Action(OnBoostCountChanged));
        OnBoostCountChanged();
    }

    private void OnBoostCountChanged()
    {
        int count = MVGameControllerBase.Game.LocalPlayer.BoostController.GetActiveBoosts().Count;
        if (count > 0)
        {
            if (!boostsActive.gameObject.activeSelf)
            {
                boostsActive.gameObject.SetActive(value: true);
            }
            if (!backgroundColor.gameObject.activeSelf)
            {
                backgroundColor.gameObject.SetActive(value: true);
            }
            boostsActive.text = count.ToString();
            backgroundColor.color = boostActiveColor;
        }
        else
        {
            boostsActive.gameObject.SetActive(value: false);
            backgroundColor.gameObject.SetActive(value: false);
        }
    }

    private void OnDestroy()
    {
        if (MVGameControllerBase.IsAlive)
        {
            BoostController boostController = MVGameControllerBase.Game.LocalPlayer.BoostController;
            boostController.BoostCountChanged = (Action)Delegate.Remove(boostController.BoostCountChanged, new Action(OnBoostCountChanged));
        }
    }
}
