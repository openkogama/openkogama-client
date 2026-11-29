using System;
using MV.Common;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class TierTempUnlockedInformationPopupContent : TierUnlockedPopupContentBase
{
    [SerializeField]
    private UnityEngine.UI.Text tempUnlockInformationText;
    private string tempUnlockInformation;

    public TierTempUnlockedInformationPopupContent() { }

    public override void Initialize(GamePassTier unlockedGamePassTier, UnityAction onDisplayDoneCallback) { }
}
