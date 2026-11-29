using System;
using UnityEngine;
using UnityEngine.UI;

public class GameCoinMeterBoostHandler : MonoBehaviour
{
    [SerializeField]
    private float ExpandAmount;
    [SerializeField]
    private LayoutElement elementToExpand;
    [SerializeField]
    private UnityEngine.UI.Text boostAmountText;

    public GameCoinMeterBoostHandler() { }

    private void Start() { }
}
