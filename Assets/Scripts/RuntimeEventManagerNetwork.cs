using System;
using MV.WorldObject;
using MV.WorldObject.RuntimeEvents;

public class RuntimeEventManagerNetwork : RuntimeEventManager
{
    public RuntimeEventManagerNetwork(MVCubeModelPrototypeTerrain cubeModelPrototypeTerrain, MVCubeModelFineGrainedTerrain cubeModelFineGrainedTerrain) { }

    public void DeserializeRuntimeEvents(BytePacker bytePacker) { }
    public void HandleRuntimeEvent(RuntimeEvent runtimeEvent) { }
}
