using System;
using MV.Common;
using UnityEngine.Events;

public class TierUnlockedPopupContentAccess : TierUnlockedPopupContentBase
{
    private GamePassTier unlockedGamePassTier;

    public TierUnlockedPopupContentAccess() { }

    public override void Initialize(GamePassTier unlockedGamePassTier, UnityAction onDisplayDoneCallback) { }
    private void UpdateItemAmountText() { }
    private int GetItemAmount() { return default; }
    private bool IsTierItemAnAccessItem(MVWorldObjectDocumentationType worldObjectType, MVWorldObjectClient item) { return default; }
}
