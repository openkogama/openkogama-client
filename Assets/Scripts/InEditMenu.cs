using System;
using UnityEngine;
using UnityEngine.EventSystems;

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

    public void Initialize() { }

    private void Update()
    {
        MVInputWrapper.SuppressInGameInput();
    }

    private void OnEnable() { }
    public void CloseInEditMenu() { }
}
