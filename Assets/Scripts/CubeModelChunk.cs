using System;
using System.Collections.Generic;
using MV.WorldObject;
using UnityEngine;

public class CubeModelChunk
{
    public const bool UseAOShadows = true;
    private readonly IntVector chunkPos;
    private readonly Dictionary<Guid, ChunkInstances.ChunkInstanceVariables> instances;
    private SharedMeshData sharedMeshData;
    private Bounds meshBounds;
    private readonly string name;
    private int cubeCount;
    private int triangleCount;
    private int activeInstances;
    private readonly Dictionary<IntVector, Cell> cells;
    private static FaceData[] faceData;

    public int TriangleCount { get => default; }
    public int ActiveInstances { get => default; set { } }
    public int CubeCount { get => default; }

    public CubeModelChunk(IntVector iVector) { }
    static CubeModelChunk() { }

    public CubeModelChunk CloneGeometry(float scale) { return default; }
    public bool CompareGeometry(CubeModelChunk chunk) { return default; }
    public bool CompareGeometry(CubeModelChunk chunk, ref int matchingCubeCount, ref int investigatedCubeCount, bool visibleCubesOnly) { return default; }
    public Cube GetCube(IntVector iVector) { return default; }
    public bool ContainsCube(IntVector iVector) { return default; }
    public void AddToChunk(IntVector iVector, Cube cube, bool setVisibility = true) { }
    public IntVector GetFirstSolidCubePos() { return default; }
    public void RemoveFromChunk(IntVector iVector) { }
    public void Destroy() { }
    public string Guids() { return default; }
    public void RebuildChunk(float scale) { }
    public SharedMeshData GetMeshData() { return default; }
    private void EvaluateReferenceCount(int oldReferenceCount, int newReferenceCount) { }
    private void RevokeSharedMeshOnInstances() { }
    private void RestoreSharedMeshOnInstances() { }
    private void UpdateInstances() { }
    public void SetInstanceDataRef(IntVector chunkPos, MVCubeModelBase cubeInstance) { }
    private void ChunkInstancesChanged(object sender, ChunkInstancesChanged e) { }
    private void SetCubeVisibilityWithNeighbors(IntVector pos) { }
    private void SetCubeVisibility(IntVector iVector) { }
    public void SetCubeVisibility() { }
    private static void SetCubeVisibility(Dictionary<IntVector, Cell> cells) { }
    private static void SetCubeVisibility(Dictionary<IntVector, Cell> cells, IntVector pos, Cube cube) { }
    private static void SimpleFaceVisibilityTest(FaceFlags faceFlagCube, FaceFlags faceFlagOpposite, ref Cube cube, ref Cube neighborCube) { }
    private static bool AllFaceCornersIsTouchingCubeBorder(Face face, ref Vector3[] faceIndices) { return default; }
    private static void AdvancedFaceVisibilityTest(FaceFlags faceFlagCube, FaceFlags faceFlagOpposite, ref Cube cube, ref Cube neighborCube) { }
    private static void GetMeshBounds(ref Bounds bounds, Dictionary<IntVector, Cell> cells) { }
    private static int RebuildMesh(Dictionary<IntVector, Cell> cells, float scale) { return default; }
    private static Vector2[] GetFaceUvs(Vector3[] faceVertices, Face face, float scale) { return default; }
}
