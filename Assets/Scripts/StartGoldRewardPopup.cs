using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StartGoldRewardPopup : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text goldRewardAmountText;

    public StartGoldRewardPopup() { }

    private void Start()
    {
        goldRewardAmountText.text = 2.ToString();
    }

    public void StartGoldRewardCountdown()
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
        {
            x.Pop();
        });
    }
}
