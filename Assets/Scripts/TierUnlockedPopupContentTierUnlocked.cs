using System;
using MV.Common;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class TierUnlockedPopupContentTierUnlocked : TierUnlockedPopupContentBase
{
    [SerializeField]
    private UnityEngine.UI.Text tierRankText;

    public TierUnlockedPopupContentTierUnlocked() { }

    public override void Initialize(GamePassTier unlockedGamePassTier, UnityAction onDisplayDoneCallback) { }
}
