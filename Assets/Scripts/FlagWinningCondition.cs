using System;
using System.Collections.Generic;
using MV.WorldObject;
using UnityEngine;
using UnityEngine.UI;

public class FlagWinningCondition : WinningConditionBase
{
    [SerializeField]
    private Image flagIcon;
    [SerializeField]
    private GameObject graphics;
    [SerializeField]
    private UnityEngine.UI.Text score;
    private const float updateFlagFrequency = 10f;

    protected override GameStatCounterType StatType { get => default; }
    public override bool WinningConditionAbleToBeFulfilled { get => default; }

    public FlagWinningCondition() { }

    public override void InitializeGameUI(RectTransform lobbyState) { }
    public override void UpdateValue(int newValue) { }
    public override bool CanWinningConditionBeFullfilledForTeam(MVTeam team) { return default; }
    private void Update() { }
    private List<MVWorldObjectClient> GetClosestFlags(MVTeam team) { return default; }
    private void UpdateFlagGraphics() { }
    public override void RoundEndReset() { }
}
