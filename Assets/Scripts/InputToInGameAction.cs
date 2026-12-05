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

    public bool IgnorePickupOwner
    {
        get
        {
            return ignorePickupOwner;
        }
        set
        {
            ignorePickupOwner = true;
        }
    }

    public bool Fire
    {
        get
        {
            return fire;
        }
        set
        {
            fire = value;
        }
    }

    public bool Drop => drop;
    public bool Use => use;
    public bool Holster => holster;

    public InputToInGameAction() { }

    public void HandleInputState() { }
}
