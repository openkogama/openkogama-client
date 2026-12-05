using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class GameEarningDetailHoldTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField]
    private GameEarningsMenu earningsMenu;
    [SerializeField]
    private int earningToShowDetailsFor;

    public GameEarningDetailHoldTrigger() { }

    public void OnPointerEnter(PointerEventData eventData)
    {
        earningsMenu.OnHighlightEarning(earningToShowDetailsFor);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        earningsMenu.OnStopHighlightEarning(earningToShowDetailsFor);
    }
}
