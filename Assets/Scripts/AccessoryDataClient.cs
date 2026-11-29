using System;
using MV.WorldObject.Accessories;

public class AccessoryDataClient : AccessoryData
{
    public bool ShowItem { get => default; }
    private bool IsWithinTimeLimit { get => default; }

    public AccessoryDataClient() { }
}
