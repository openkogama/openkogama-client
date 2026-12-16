using System;

internal struct PendingPrototypeData
{
    public int prevPrototypeId;
    public RuntimePrototypeCubeModel pendingRuntimePrototype;

    public PendingPrototypeData(int prevPrototypeId, RuntimePrototypeCubeModel pendingRuntimePrototype)
    {
        this.prevPrototypeId = prevPrototypeId;
        this.pendingRuntimePrototype = pendingRuntimePrototype;
    }
}
