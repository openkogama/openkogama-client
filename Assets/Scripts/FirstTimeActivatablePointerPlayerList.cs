using System;
using UnityEngine;

public class FirstTimeActivatablePointerPlayerList : FirstTimeActivatableGotItPointer
{
    [SerializeField]
    private int playersRequiredForShowingPlayerList;

    public override bool CanShow
    {
        get
        {
            if (MVGameControllerBase.Game.MVPlayerContainer.ActivePlayers.Count >= playersRequiredForShowingPlayerList)
            {
                foreach (MVPlayer value in MVGameControllerBase.Game.MVPlayerContainer.ActivePlayers)
                {
                    if (!value.IsTourist)
                    {
                        return base.CanShow;
                    }
                }
            }
            return false;
        }
    }

    public FirstTimeActivatablePointerPlayerList() { }
}
