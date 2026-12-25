using System;
using System.Collections.Generic;
using Assets.Scripts.AdIntegration;
using MV.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public class ReviveUIHandlerBoosts : ReviveUIHandlerBase
{
    [SerializeField]
    private GameObject defaultUI;
    [SerializeField]
    private GameObject tempClassUI;
    [SerializeField]
    private CurrentSpawnRolePreviewer spawnRolePreviewer;
    [SerializeField]
    private GameObject backgroundTier1;
    [SerializeField]
    private GameObject backgroundTier2;
    [SerializeField]
    private GameObject backgroundTier3;
    [SerializeField]
    private BoostImageController boostImageSelector;
    [SerializeField]
    private GameObject boostContent;
    private GamePassTier tier;

    protected override AdContext AdContext => AdContext.Reboost;

    public ReviveUIHandlerBoosts() { }

    public override void Initialize(UnityAction onContinueClicked)
    {
        base.Initialize(onContinueClicked);
        if (GamePassesManager.GamePassesActive)
        {
            tier = GamePassesManager.PlayerPlanetData.previewGamePassTier;
        }
        bool flag = GamePassesManager.GamePassesActive && IsInTempClass();
        bool flag2 = GamePassesManager.GamePassesActive && IsInTempTier();
        defaultUI.SetActive(!flag && flag2);
        tempClassUI.SetActive(flag || !flag2);
        foreach (Boost activeBoost in MVGameControllerBase.LocalPlayer.BoostController.GetActiveBoosts())
        {
            Object.Instantiate(boostImageSelector.GetBoostVisualization(activeBoost.Type), boostContent.transform, worldPositionStays: false);
        }
        if (flag || !flag2)
        {
            Rect rect = targetTexture.rectTransform.rect;
            spawnRolePreviewer.SetupPreviewer((int)rect.width, (int)rect.height);
            ChangeBackground();
        }
    }

    private void ChangeBackground()
    {
        backgroundTier1.SetActive(GamePassesManager.GamePassesActive && tier == GamePassTier.Tier1);
        backgroundTier2.SetActive(GamePassesManager.GamePassesActive && tier == GamePassTier.Tier2);
        backgroundTier3.SetActive(GamePassesManager.GamePassesActive && tier == GamePassTier.Tier3);
    }

    protected override void OnAdFinishedContinue()
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
        {
            x.Pop();
        });
        MVGameControllerBase.GameEventManager.AvatarCommandsPlayMode.EnterPlayingState();
    }

    private bool IsInTempClass()
    {
        if (!GamePassesManager.GamePassesActive)
        {
            return false;
        }
        GamePassTier gamePassTier = MVGameControllerBase.LocalPlayer.SpawnRoleDataMediator.TierRequirement;
        GamePassTier gamePassTier2 = GamePassesManager.PlayerPlanetData.gamePassTier;
        return (int)gamePassTier > (int)gamePassTier2;
    }

    private bool IsInTempTier()
    {
        if (!GamePassesManager.GamePassesActive)
        {
            return false;
        }
        GamePassTier gamePassTier = MVGameControllerBase.LocalPlayer.SpawnRoleDataMediator.TierRequirement;
        GamePassTier previewGamePassTier = GamePassesManager.PlayerPlanetData.previewGamePassTier;
        return (int)gamePassTier > (int)previewGamePassTier;
    }

    protected override void Update()
    {
        bool isBlocked = false;
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
        {
            isBlocked = x.IsUIElementBlocked(gameObject);
        });
        if (!isBlocked)
        {
            base.Update();
        }
    }

    protected override void OnRewardedAdWatched(RewardedAdResult result)
    {
        switch (result)
        {
        case RewardedAdResult.RewardUnlocked:
            break;
        case RewardedAdResult.ErrorTimeout:
            continueButton.onClick.Invoke();
            break;
        case RewardedAdResult.ErrorClient:
        case RewardedAdResult.ErrorInternal:
        case RewardedAdResult.RewardNotUnlocked:
        {
            NotificationPopup popup = Object.Instantiate(errorNotification);
            popup.Initialize(MVGameControllerBase.AdManager.RewardedAdNotAvailableText, TM._("No Ad Available"));
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
            {
                x.Push(popup.gameObject, UIPushOption.Blocking, () =>
                {
                    continueButton.onClick.Invoke();
                }, UIGroupFlags.Popup);
            });
            break;
        }
        }
    }
}
