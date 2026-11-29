using System;
using System.Collections.Generic;
using MV.WorldObject;
using UnityEngine;

public class RuntimePrototypeCubeModel
{
    public Action<IntVector> OnChunkRebuilt;
    public float? PendingScaleUpdate;
    public Action<HashSet<IntVector>> DirtyChunksRegenerated;
    protected int prototypeId;
    private ILogger logger;
    private readonly HashSet<IntVector> dirtyChunks;
    private MeshGeneratePriority meshGeneratePriority;
    private bool useMeshGeneratePrioritySystem;
    private int chunkSize;
    private PrototypeState prototypeState;
    private readonly List<byte> pendingDeltaCubes;
    private DeltaCubes deltaCubes;
    private readonly Dictionary<IntVector, CubeModelChunk> chunks;
    private readonly HashSet<int> instances;

    public int ChunkSize { get => default; }
    public MeshGeneratePriority MeshGeneratePriority { get => default; }
    public float Scale { get; private set; }
    public int PrototypeId { get => default; set { } }
    public int AuthorProfileID { get; private set; }
    public int InstancesCount { get => default; }
    public int DeltaCubesCount { get => default; }
    public DeltaCubes DeltaCubes { get => default; }
    public Dictionary<IntVector, CubeModelChunk> Chunks { get => default; }
    public HashSet<int> Instances { get => default; }
    public bool ContainsCubes { get => default; }
    public int CubeCount { get => default; }
    public PrototypeState PrototypeState { get => default; set { } }

    private RuntimePrototypeCubeModel() { }
    public RuntimePrototypeCubeModel(int id, int authorProfileId, float scale, byte[] data) { }
    public RuntimePrototypeCubeModel(int id, int authorProfileId, float scale, byte[] data, int chunkSize) { }

    private void Create(int id, int authorProfileId, float scale, byte[] data) { }
    private void FineGrainedTerrainOverrideChunkSize(int size) { }
    public RuntimePrototypeCubeModel CloneGeometry(bool withDeltaCubes = false) { return default; }
    public void RemoveAllCubesLocal() { }
    public bool MeshGenerateDirtyChunksAll(ref int meshUpdates) { return default; }
    public bool MeshGenerateDirtyChunks(ref int meshUpdates) { return default; }
    private bool MeshGenerateStatus(HashSet<IntVector> generatedChunks) { return default; }
    public GameObject GetMesh() { return default; }
    private void SetVisibility() { }
    public Vector3 GetRandomCubePos(GameObject go) { return default; }
    public Cube GetCube(IntVector cubePos) { return default; }
    public bool AddCube(IntVector pos, Cube cube) { return default; }
    public void UnIndentCubeFace(IntVector localPos, Face face, Cube cube) { }
    public void SetMaterial(IntVector iVector, Face face, byte materialId) { }
    public void ReplaceCube(IntVector iVector, byte materialId) { }
    public void CornersChangedDone(IntVector iVector, Cube cube) { }
    public void CornersChanged(IntVector iVector, Cube cube) { }
    public bool RemoveCube(IntVector iVector) { return default; }
    public void CreateInstance(MVCubeModelBase cm) { }
    public void RemoveInstance(int id) { }
    public void ResetSharedMaterials(MVCubeModelInstance cm) { }
    private static void DecodeBytePacker(BytePacker bp, RuntimePrototypeCubeModel rpcm) { }
    public void UpdatePrototype(BytePacker bp) { }
    public void UpdatePrototypeScale(float scale) { }
    public void AddCubeNetworkUpdate(IntVector iVector, Cube cube, MeshGeneratePriority priority) { }
    public void RemoveCubeNetworkUpdate(IntVector iVector, MeshGeneratePriority priority) { }
    public void HandleDelta() { }
    private void RebuildChunk(IntVector chunkPos, float scale) { }
    private void RebuildPrototypeMesh() { }
    private void AddChunk(IntVector chunkPos) { }
    private void RemoveChunk(IntVector chunkPos) { }
    private void SetInstanceDataRef(IntVector chunkPos, MVCubeModelBase cubeInstance) { }
    private void CreateFromBytePackage(BytePacker bp) { }
    private void AddToChunk(IntVector iVector, Cube cube, MeshGeneratePriority meshGeneratePriority, bool setVisibility = true) { }
    private CubeModelChunk GetChunkFromCubePos(IntVector cubePos) { return default; }
    private void RemoveFromChunk(IntVector iVector, MeshGeneratePriority meshGeneratePriority) { }
    private void AddToDirtyChunks(IntVector chunkPos, MeshGeneratePriority meshGeneratePriority) { }
    public static BytePacker GetBytePackerFromCubeDict(Dictionary<IntVector, Cube> cubesDict, bool addCount) { return default; }
    public void CubePosToChunkPos(ref IntVector cubePos) { }
    public void AddRefenceToChunk(ref IntVector chunkPosition) { }
    public void RemoveRefenceFromChunk(ref IntVector chunkPosition) { }
    public int GetRefenceCountFromChunk(ref IntVector chunkPosition) { return default; }
    public void AddReferenceToAllChunks() { }
    public void RemoveReferenceFromAllChunks() { }
    public bool CompareGeometry(RuntimePrototypeCubeModel rpcm) { return default; }
    public void CompareGeometryDetailed(RuntimePrototypeCubeModel rpcm, bool visibleCubesOnly, ref int matchingCubeCount, ref int investigatedCubeCount) { }
    public void Destroy() { }
    public void RebuildChunks() { }
    public string Guids() { return default; }
}
