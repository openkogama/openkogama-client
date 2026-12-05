using System;
using UnityEngine.EventSystems;

public class BriefingPlayButton : PlayButton
{
    public BriefingPlayButton() { }

    protected override void StartPlaying() { }

    protected override bool HandlePlayAvailable()
    {
        return base.HandlePlayAvailable();
    }
}
