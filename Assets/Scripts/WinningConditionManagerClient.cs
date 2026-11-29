using System;

public class WinningConditionManagerClient : WinningConditionManager
{
    public WinningConditionManagerClient() { }

    protected override T Factory<T>(params object[] args) { return default; }
}
