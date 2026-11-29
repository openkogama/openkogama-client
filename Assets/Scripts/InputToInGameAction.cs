using System;

public class InputToInGameAction
{
    private bool use;
    private bool fire;
    private bool drop;
    private bool holster;
    private bool ignorePickupOwner;
    private bool isInUI;
    private bool wentToGameFromUI;

    public bool IgnorePickupOwner { get => default; set { } }
    public bool Fire { get => default; set { } }
    public bool Drop { get => default; }
    public bool Use { get => default; }
    public bool Holster { get => default; }

    public InputToInGameAction() { }

    public void HandleInputState() { }
}
