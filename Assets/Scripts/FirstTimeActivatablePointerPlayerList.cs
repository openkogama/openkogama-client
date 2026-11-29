using System;
using UnityEngine;

public class FirstTimeActivatablePointerPlayerList : FirstTimeActivatableGotItPointer
{
    [SerializeField]
    private int playersRequiredForShowingPlayerList;

    public override bool CanShow { get => default; }

    public FirstTimeActivatablePointerPlayerList() { }
}
