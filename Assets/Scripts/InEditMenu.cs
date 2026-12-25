using System;
using UnityEngine;
using UnityEngine.EventSystems;
using Object = UnityEngine.Object;

public class InEditMenu : MonoBehaviour
{
    [SerializeField]
    private GamePassesUI gamePassesUIPrefab;
    [SerializeField]
    private GameObject claimGoldRewardPopupPrefab;
    [SerializeField]
    private GameObject adminObserveButton;
    private GamePassesUI gamePassesUI;

    public InEditMenu() { }

    public void Initialize()
    {
        adminObserveButton.SetActive(MVGameControllerBase.LocalPlayer.IsAdmin);
        if (GamePassesManager.GamePassesActive)
        {
            gamePassesUI = Object.Instantiate(gamePassesUIPrefab, transform, worldPositionStays: false);
            gamePassesUI.Initialize();
            if (!GamePassProgressionController.IsProgressionEnabled)
            {
                gamePassesUI.gameObject.SetActive(value: false);
            }
        }
    }

    private void Update()
    {
        MVInputWrapper.SuppressInGameInput();
    }

    private void OnEnable()
    {
        if (gamePassesUI != null)
        {
            gamePassesUI.gameObject.SetActive(GamePassProgressionController.IsProgressionEnabled && GamePassesManager.GamePassesActive);
        }
        if (MVGameControllerBase.GoldRewardManager.CanGetGoldReward() && MVGameControllerBase.GoldRewardManager.GetGoldRewardTimeLeft() <= 0f)
        {
            GameObject claimGoldRewardPopup = Object.Instantiate(claimGoldRewardPopupPrefab);
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
            {
                x.Push(claimGoldRewardPopup, UIPushOption.InvisibleBlocker, null, UIGroupFlags.InventoryUI);
            });
        }
    }

    public void CloseInEditMenu()
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
        {
            x.Pop();
        });
    }
}
