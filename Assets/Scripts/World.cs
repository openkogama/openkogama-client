using System;

public abstract class World
{
    protected MVWorldObjectClientManagerNetwork worldObjectClientManager;
    protected MVWorldInventory worldInventory;
    protected RuntimeEventManagerNetwork runtimeEventManagerNetwork;
    public EventHandler<InitializedGameQueryDataEventArgs> InitializedGameQueryData;

    public MVWorldInventory WorldInventory { get => default; }
    public MVWorldObjectClientManager WorldObjectClientManager { get => default; }
    public RuntimeEventManager RuntimeEventManager { get => default; }

    protected World() { }
}
