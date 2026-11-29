using System;
using MV.Common;
using MV.WorldObject.AntiCheat;

public static class GamePassProgressionController
{
    private static MVGamePassProgressionDataObject progressionDataObject;
    private static bool isInitialized;
    public static Action OnGamePassesProgressionUpdate;

    public static bool IsProgressionEnabled { get => default; }

    public static void Initialize() { }
    public static int GetXPReward(GamePassTier tier) { return default; }
    public static void SetXPReward(GamePassTier tier, int xpReward) { }
    public static RangeValidator<int> GetXPRewardRangeValidator(GamePassTier tier) { return default; }
}
