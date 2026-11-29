using System;
using UnityEngine;

public class WinningConditionControl : MonoBehaviour
{
    public WinningConditionControl() { }

    public static bool TryGetPrioritizedWinCondition(out WinningConditionType condition) { condition = default; return default; }
    public static bool IsWinConditionPresent(WinningConditionType condition) { return default; }
    public static bool TryGetPrioritizedStat(out GameStatCounterType statType) { statType = default; return default; }
    public static int GetPrioritizedStatLimit(GameStatCounterType gameStatType) { return default; }
    public static bool IsNewScoreBetter(int newScore, int oldScore, GameStatCounterType statType) { return default; }
    public static string MakeIntoScoreText(int score, GameStatCounterType statType) { return default; }
}
