using System;
using UnityEngine.EventSystems;

public class BriefingPlayButtonTouch : PlayButtonTouch
{
    public BriefingPlayButtonTouch() { }

    protected override void OnCountdownEnd() { }
    public override void OnConfirmPlay() { }
    protected override void StartPlaying() { }
}
