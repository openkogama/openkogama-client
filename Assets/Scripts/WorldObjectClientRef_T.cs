using System;

public class WorldObjectClientRef<T>
    where T : MVWorldObjectClient
{
    private readonly int woId;

    public T WorldObjectClient { get => default; }

    protected WorldObjectClientRef(int woId) { }
}
