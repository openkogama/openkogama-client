using System;
using System.Collections.Generic;
using MV.WorldObject;
using UnityEngine;

public class MVCubeModelBase : MVWorldObjectClient, ICubeModel, ICubeModelCollider
{
    private static readonly int TransparencyShaderProperty;
    protected RuntimePrototypeCubeModel prototypeCubeModel;
    protected readonly ChunkInstances chunkInstances;
    private bool beingEdited;
    private Queue<CubeModelChangedEventArgs> changedEventArgsQueue;
    public Action<CubeModelChangedEventArgs> Changed;
    public Action<HashSet<IntVector>> ChunksChanged;

    public ChunkInstances ChunkInstances { get => default; }
    public RuntimePrototypeCubeModel PrototypeCubeModel { get => default; set { } }
    public int Pid { get => default; }
    public Func<IModelingConstraint> ModelingConstraintBuilder { get; set; }
    public bool BeingEdited { get => default; set { } }
    public bool ContainsCubes { get => default; }
    public int CubeCount { get => default; }
    public float PrototypeScale { get => default; }
    public MeshFilter[] MeshFilters { get => default; }
    public override Vector3 WorldPivot { get => default; }
    int ICubeModelCollider.Id { get => default; }

    public event EventHandler<EditStateEventArgs> BeingEditedChanged;

    private struct CurrentTransparencySettings
    {
        public bool active;
        public float alphaToUse;
    }

    public MVCubeModelBase(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects, Dictionary<int, RuntimePrototypeCubeModel> prototypes) : base(default(Dictionary<object, object>), default(Dictionary<int, MVWorldObjectClient>)) { }
    static MVCubeModelBase() { }

    public override void Initialize() { }
    public override string ToString() { return default; }
    public void HandleDelta() { }
    public CubeBase GetCubeBase(IntVector pos) { return default; }
    public Cube GetCube(IntVector pos) { return default; }
    public bool ContainsCube(IntVector pos) { return default; }
    protected void MakeUnique() { }
    private bool HasInstances() { return default; }
    public void RemoveCube(IntVector pos) { }
    public void AddCube(IntVector pos, CubeBase cube) { }
    public void SetMaterial(IntVector iVector, Face face, byte material) { }
    public void ReplaceCube(IntVector iVector, byte materialId) { }
    public void CornersChangedDone(IntVector iVector, Cube cube) { }
    public void CornersChanged(IntVector iVector, Cube cube) { }
    public void UnIndentCubeFace(IntVector localPos, Face face, Cube cube) { }
    public virtual void RemoveCubeNetworkUpdate(IntVector pos) { }
    public virtual void AddCubeNetworkUpdate(IntVector pos, CubeBase cube) { }
    public void CubePosToChunkPos(ref IntVector pos) { }
    public Bounds GetWorldBounds() { return default; }
    public Bounds GetBounds() { return default; }
    public override Bounds GetLocalBounds(BoundsContext boundsContext) { return default; }
    public Vector3 GetWorldCenterPos() { return default; }
    public override void OnObjectLinkChanged(ObjectLinkChangeType changeType, ObjectLink objectLink) { }
    public void ObjectLinkChanged(bool visible) { }
    public void ObjectLinkTransparency() { }
    private CurrentTransparencySettings CalculateCurrentTransparencySettings() { return default; }
    protected virtual void DirtyChunksRegeneratedHandler(HashSet<IntVector> chunksChanged) { }
    public override void Destroy() { }
    public void UpdatePrototypeScale(float scale) { }
    public void AddToChunkInstances(IntVector chunkPos, ChunkInstances.ChunkInstanceVariables civ) { }
}
