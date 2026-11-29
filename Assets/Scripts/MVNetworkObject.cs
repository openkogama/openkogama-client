using System;

public abstract class MVNetworkObject
{
    protected MVWorldObjectClient worldObject;

    public abstract bool RemoveFromUpdate { get; }
    public MVWorldObjectClient WorldObject { get => default; }

    public MVNetworkObject(MVWorldObjectClient owner) { }

    public abstract void Update(MVNetworkGame game);
}
