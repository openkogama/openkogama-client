using System;
using MV.Common;
using UnityEngine.Events;

public class TierUnlockedPopupContentLoot : TierUnlockedPopupContentBase
{
    private GamePassTier unlockedGamePassTier;

    public TierUnlockedPopupContentLoot() { }

    public override void Initialize(GamePassTier unlockedGamePassTier, UnityAction onDisplayDoneCallback) { }
    private void UpdateItemAmountText() { }
    private int GetItemAmount() { return default; }
    private bool IsTierItemALootItem(MVWorldObjectClient item) { return default; }
}
