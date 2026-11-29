using System;
using System.Collections.Generic;
using MV.WorldObject;
using MV.WorldObject.RuntimeEvents;

public class RuntimeEventManager
{
    protected MVCubeModelPrototypeTerrain cubeModelPrototypeTerrain;
    protected MVCubeModelFineGrainedTerrain cubeModelFineGrainedTerrain;
    private readonly AccumulatedCubeDamages localAccumulatedCubeDamages;
    protected bool doEffects;

    private class AccumulatedCubeDamages : IUpdatecontrollerSubscriberUpdate
    {
        private Dictionary<IntVector, AccumulatedCubeDamage> accumulatedCubeDamages;

        private class AccumulatedCubeDamage
        {
            private const float intervalInSecondsBeforeReset = 5f;
            private float lastReceivedDamage;
            private float damage;

            public bool Expired { get => default; }

            public AccumulatedCubeDamage() { }

            public float AddDamage(float damageDelta) { return default; }
        }

        public AccumulatedCubeDamages() { }

        public float AddDamageToCube(float damage, IntVector position) { return default; }
        public void UpdateControllerUpdate() { }
        public void Clear() { }
        public void UpdateControllerFixedUpdate() { }
    }

    public RuntimeEventManager() { }

    public void ResetTerrain() { }
    public void SendRuntimeEvent(ExplosionEvent explosion) { }
    public void ExecuteRuntimeEventLocal(ExplosionEvent explosion) { }
    public bool SendRemoveOneFineGrainedCube(VoxelHit voxelHit, float damage) { return default; }
    public void SendRuntimeEvent(SingleCubeFineGrainedEvent singleCubeFineGrainedEvent) { }
    private bool IsRemovingAddedFineGrainedCube(SingleCubeFineGrainedEvent singleCubeFineGrainedEvent) { return default; }
    protected bool HandleEvent(SingleCubeFineGrainedEvent singleCubeFineGrainedEvent) { return default; }
    protected bool HandleEvent(ExplosionEvent explosion) { return default; }
}
