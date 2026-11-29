using System;
using MV.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GamePassesXPRewardOption : MonoBehaviour
{
    [SerializeField]
    private Slider slider;
    [SerializeField]
    private InputField inputField;
    [SerializeField]
    private UnityEngine.UI.Text bonusXPAmountText;
    private GamePassTier gamePassTier;

    public GamePassesXPRewardOption() { }

    public void Initialize(GamePassesXpRewardInfo rewardInfo, GamePassTier gpt) { }
    public void OnSliderChange() { }
    public void OnInputFieldChange() { }
    public void UpdateXPData(int xpAmount) { }
    public void OnOkayPressed() { }
    private void UpdateBonusXpAmountText(int xpRewardAmount) { }
}
