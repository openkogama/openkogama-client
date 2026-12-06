using System;
using System.Collections.Generic;
using MV.WorldObject;
using UnityEngine;
using Object = UnityEngine.Object;

public class CubeModelChunk
{
    public const bool UseAOShadows = true;
    private readonly IntVector chunkPos;
    private readonly Dictionary<Guid, ChunkInstances.ChunkInstanceVariables> instances;
    private SharedMeshData sharedMeshData = default;
    private Bounds meshBounds = default;
    private readonly string name;
    private int cubeCount;
    private int triangleCount;
    private int activeInstances;
    private Dictionary<IntVector, Cell> cells = new Dictionary<IntVector, Cell>();
    private static FaceData[] faceData = new FaceData[6]
    {
        new FaceData(),
        new FaceData(),
        new FaceData(),
        new FaceData(),
        new FaceData(),
        new FaceData()
    };

    public int TriangleCount => triangleCount;

    public int ActiveInstances
    {
        get
        {
            return activeInstances;
        }
        set
        {
            activeInstances = value;
        }
    }

    public int CubeCount => cubeCount;

    public CubeModelChunk(IntVector iVector)
    {
        name = "chunk" + iVector.x + "." + iVector.y + "." + iVector.z;
        chunkPos = iVector;
        Mesh mesh = new Mesh();
        sharedMeshData = new SharedMeshData(mesh);
    }

    static CubeModelChunk() { }

    public CubeModelChunk CloneGeometry(float scale) { return default; }

    public bool CompareGeometry(CubeModelChunk chunk)
    {
        if (cells.Count != chunk.cells.Count)
        {
            return false;
        }
        foreach (KeyValuePair<IntVector, Cell> cell in cells)
        {
            if (chunk.cells.TryGetValue(cell.Key, out var value))
            {
                if (cell.Value.cube != value.cube)
                {
                    return false;
                }
                continue;
            }
            return false;
        }
        return true;
    }

    public bool CompareGeometry(CubeModelChunk chunk, ref int matchingCubeCount, ref int investigatedCubeCount, bool visibleCubesOnly)
    {
        int num = 0;
        int num2 = 0;
        foreach (KeyValuePair<IntVector, Cell> cell in cells)
        {
            if (visibleCubesOnly && cell.Value.cube.HiddenSides == 63)
            {
                continue;
            }
            if (chunk != null && chunk.cells.TryGetValue(cell.Key, out var value))
            {
                bool flag = true;
                for (int i = 0; i < 8; i++)
                {
                    if (cell.Value.cube.ByteCorners[i] != value.cube.ByteCorners[i])
                    {
                        flag = false;
                        break;
                    }
                }
                if (flag)
                {
                    num++;
                }
            }
            num2++;
        }
        matchingCubeCount += num;
        investigatedCubeCount += num2;
        return num == num2;
    }

    public Cube GetCube(IntVector iVector)
    {
        if (cells.TryGetValue(iVector, out var value))
        {
            return value.cube;
        }
        return null;
    }

    public bool ContainsCube(IntVector iVector)
    {
        return cells.ContainsKey(iVector);
    }

    public void AddToChunk(IntVector iVector, Cube cube, bool setVisibility = true)
    {
        if (!cells.ContainsKey(iVector))
        {
            cubeCount++;
        }
        cells[iVector] = new Cell(cube);
        if (setVisibility)
        {
            SetCubeVisibilityWithNeighbors(iVector);
        }
    }

    public IntVector GetFirstSolidCubePos()
    {
        if (cells.Count > 0)
        {
            return cells.GetEnumerator().Current.Key;
        }
        Debug.LogError("No cube found in chunk. This is a problem");
        return IntVector.One;
    }

    public void RemoveFromChunk(IntVector iVector)
    {
        if (cells.ContainsKey(iVector))
        {
            cells.Remove(iVector);
            SetCubeVisibilityWithNeighbors(iVector);
            cubeCount--;
        }
    }

    public void Destroy()
    {
        foreach (ChunkInstances.ChunkInstanceVariables instance in instances)
        {
            Object.Destroy(instance.gameObject);
        }
        sharedMeshData.Destroy();
    }

    public string Guids() { return default; }
    public void RebuildChunk(float scale) { }

    public SharedMeshData GetMeshData()
    {
        return sharedMeshData;
    }

    private void EvaluateReferenceCount(int oldReferenceCount, int newReferenceCount)
    {
        if (oldReferenceCount == 0 && newReferenceCount > 0)
        {
            RebuildChunk(Vector3.one * 4f);
            RestoreSharedMeshOnInstances();
            Debug.Log("Loading mesh");
        }
        else if (oldReferenceCount > 0 && newReferenceCount == 0)
        {
            RevokeSharedMeshOnInstances();
            Debug.Log("Unloading mesh");
        }
    }

    private void RevokeSharedMeshOnInstances()
    {
        foreach (ChunkInstances.ChunkInstanceVariables instance in instances)
        {
            instance.filter.sharedMesh = null;
            instance.renderer.sharedMaterial = null;
            instance.renderer.enabled = false;
        }
    }

    private void RestoreSharedMeshOnInstances()
    {
        foreach (ChunkInstances.ChunkInstanceVariables instance in instances)
        {
            instance.filter.sharedMesh = sharedMeshData.mesh;
            instance.renderer.sharedMaterial = sharedMeshData.material;
        }
    }

    private void UpdateInstances()
    {
        List<int> list = new List<int>();
        for (int i = 0; i < instances.Count; i++)
        {
            if (instances[i].gameObject != null)
            {
                instances[i].renderer.sharedMaterial = sharedMeshData.material;
                MVGameControllerBase.WOCM.UpdateWorldBounds(meshBounds);
            }
            else
            {
                list.Add(i);
            }
        }
        for (int num = list.Count - 1; num >= 0; num--)
        {
            instances.RemoveAt(list[num]);
        }
        for (int j = 0; j < instances.Count; j++)
        {
            ChunkInstances.ChunkInstanceVariables value = instances[j];
            value.collider.size = meshBounds.size;
            value.collider.center = meshBounds.center;
            instances[j] = value;
        }
    }

    public void SetInstanceDataRef(IntVector chunkPos, MVCubeModelBase cubeInstance)
    {
        CubeModelChunkPrefab cubeModelChunkPrefab = Object.Instantiate(PrefabPool.Instance.CubeModelChunkPrefab);
        cubeModelChunkPrefab.gameObject.name = name;
        cubeModelChunkPrefab.MeshFilter.sharedMesh = sharedMeshData.mesh;
        cubeModelChunkPrefab.MeshRenderer.sharedMaterial = sharedMeshData.material;
        cubeModelChunkPrefab.transform.parent = cubeInstance.Transform;
        cubeModelChunkPrefab.transform.localPosition = Vector3.zero;
        cubeModelChunkPrefab.transform.localRotation = Quaternion.identity;
        cubeModelChunkPrefab.transform.localScale = Vector3.one;
        cubeModelChunkPrefab.BoxCollider.size = meshBounds.size;
        cubeModelChunkPrefab.BoxCollider.center = meshBounds.center;
        cubeModelChunkPrefab.gameObject.layer = cubeInstance.GameObject.layer;
        ChunkInstances.ChunkInstanceVariables chunkInstanceVariables = new ChunkInstances.ChunkInstanceVariables
        {
            gameObject = cubeModelChunkPrefab.gameObject,
            collider = cubeModelChunkPrefab.BoxCollider,
            filter = cubeModelChunkPrefab.MeshFilter,
            renderer = cubeModelChunkPrefab.MeshRenderer
        };
        instances.Add(chunkInstanceVariables);
        cubeInstance.ChunkInstances.Add(chunkPos, chunkInstanceVariables);
    }

    private void ChunkInstancesChanged(object sender, ChunkInstancesChanged e) { }

    private void SetCubeVisibilityWithNeighbors(IntVector pos)
    {
        IntVector cubeVisibility = new IntVector(pos.x, pos.y, pos.z);
        if (cells.TryGetValue(pos, out var value))
        {
            CubeBase.SetCubeFlags(value.cube);
        }
        SetCubeVisibility(cubeVisibility);
        cubeVisibility.x++;
        SetCubeVisibility(cubeVisibility);
        cubeVisibility.x -= 2;
        SetCubeVisibility(cubeVisibility);
        cubeVisibility.x++;
        cubeVisibility.y++;
        SetCubeVisibility(cubeVisibility);
        cubeVisibility.y -= 2;
        SetCubeVisibility(cubeVisibility);
        cubeVisibility.y++;
        cubeVisibility.z++;
        SetCubeVisibility(cubeVisibility);
        cubeVisibility.z -= 2;
        SetCubeVisibility(cubeVisibility);
        cubeVisibility.z++;
    }

    private void SetCubeVisibility(IntVector iVector)
    {
        if (cells.TryGetValue(iVector, out var value))
        {
            value.cube.HiddenSides = 0;
            SetCubeVisibility(cells, iVector, value.cube);
        }
    }

    public void SetCubeVisibility()
    {
        SetCubeVisibility(cells);
    }

    private static void SetCubeVisibility(Dictionary<IntVector, Cell> cells)
    {
        foreach (KeyValuePair<IntVector, Cell> cell in cells)
        {
            SetCubeVisibility(cells, cell.Key, cell.Value.cube);
        }
    }

    private static void SetCubeVisibility(Dictionary<IntVector, Cell> cells, IntVector pos, Cube cube)
    {
        if (!(cube == null) && cells.ContainsKey(pos))
        {
            IntVector key = new IntVector(pos.x, pos.y, pos.z);
            key.y++;
            if (cells.ContainsKey(key))
            {
                Cube neighborCube = cells[key].cube;
                SimpleFaceVisibilityTest(FaceFlags.Top, FaceFlags.Bottom, ref cube, ref neighborCube);
            }
            key.y -= 2;
            if (cells.ContainsKey(key))
            {
                Cube neighborCube = cells[key].cube;
                SimpleFaceVisibilityTest(FaceFlags.Bottom, FaceFlags.Top, ref cube, ref neighborCube);
            }
            key.y++;
            key.z++;
            if (cells.ContainsKey(key))
            {
                Cube neighborCube = cells[key].cube;
                SimpleFaceVisibilityTest(FaceFlags.Back, FaceFlags.Front, ref cube, ref neighborCube);
            }
            key.z -= 2;
            if (cells.ContainsKey(key))
            {
                Cube neighborCube = cells[key].cube;
                SimpleFaceVisibilityTest(FaceFlags.Front, FaceFlags.Back, ref cube, ref neighborCube);
            }
            key.z++;
            key.x++;
            if (cells.ContainsKey(key))
            {
                Cube neighborCube = cells[key].cube;
                SimpleFaceVisibilityTest(FaceFlags.Right, FaceFlags.Left, ref cube, ref neighborCube);
            }
            key.x -= 2;
            if (cells.ContainsKey(key))
            {
                Cube neighborCube = cells[key].cube;
                SimpleFaceVisibilityTest(FaceFlags.Left, FaceFlags.Right, ref cube, ref neighborCube);
            }
            key.x++;
        }
    }

    private static void SimpleFaceVisibilityTest(FaceFlags faceFlagCube, FaceFlags faceFlagOpposite, ref Cube cube, ref Cube neighborCube)
    {
        if (!(neighborCube == null) && ((uint)cube.HiddenSides & (uint)faceFlagCube) == 0)
        {
            if (((uint)cube.UnIndentedSides & (uint)faceFlagCube) != 0 && ((uint)neighborCube.UnIndentedSides & (uint)faceFlagOpposite) != 0)
            {
                cube.HiddenSides |= (byte)faceFlagCube;
                neighborCube.HiddenSides |= (byte)faceFlagOpposite;
            }
            else
            {
                AdvancedFaceVisibilityTest(faceFlagCube, faceFlagOpposite, ref cube, ref neighborCube);
            }
        }
    }

    private static bool AllFaceCornersIsTouchingCubeBorder(Face face, ref Vector3[] faceIndices)
    {
        int index = -1;
        float num = 0.5f;
        switch (face)
        {
        case Face.Top:
            index = 1;
            num = 0.5f;
            break;
        case Face.Bottom:
            index = 1;
            num = -0.5f;
            break;
        case Face.Front:
            index = 2;
            num = -0.5f;
            break;
        case Face.Back:
            index = 2;
            num = 0.5f;
            break;
        case Face.Left:
            index = 0;
            num = -0.5f;
            break;
        case Face.Right:
            index = 0;
            num = 0.5f;
            break;
        }
        Vector3[] array = faceIndices;
        foreach (Vector3 vector in array)
        {
            if (vector[index] != num)
            {
                return false;
            }
        }
        return true;
    }

    private static void AdvancedFaceVisibilityTest(FaceFlags faceFlagCube, FaceFlags faceFlagOpposite, ref Cube cube, ref Cube neighborCube)
    {
        Face face = CubeBase.FaceFlagToFace(faceFlagCube);
        Vector3[] faceIndices = Cube.GetFace(cube.Corners, face);
        if (!AllFaceCornersIsTouchingCubeBorder(face, ref faceIndices))
        {
            return;
        }
        Face face2 = CubeBase.FaceFlagToFace(faceFlagOpposite);
        Vector3[] faceIndices2 = Cube.GetFace(neighborCube.Corners, face2);
        if (!AllFaceCornersIsTouchingCubeBorder(face2, ref faceIndices2))
        {
            return;
        }
        switch (face)
        {
        case Face.Top:
        case Face.Bottom:
        {
            for (int i = 0; i < 4; i++)
            {
                if (faceIndices[i].x != faceIndices2[3 - i].x || faceIndices[i].z != faceIndices2[3 - i].z)
                {
                    return;
                }
            }
            cube.HiddenSides |= (byte)faceFlagCube;
            neighborCube.HiddenSides |= (byte)faceFlagOpposite;
            break;
        }
        case Face.Left:
        case Face.Right:
            if (faceIndices[0].z == faceIndices2[1].z && faceIndices[0].y == faceIndices2[1].y && faceIndices[1].z == faceIndices2[0].z && faceIndices[1].y == faceIndices2[0].y && faceIndices[2].z == faceIndices2[3].z && faceIndices[2].y == faceIndices2[3].y && faceIndices[3].z == faceIndices2[2].z && faceIndices[3].y == faceIndices2[2].y)
            {
                cube.HiddenSides |= (byte)faceFlagCube;
                neighborCube.HiddenSides |= (byte)faceFlagOpposite;
            }
            break;
        case Face.Front:
        case Face.Back:
            if (faceIndices[0].x == faceIndices2[1].x && faceIndices[0].y == faceIndices2[1].y && faceIndices[1].x == faceIndices2[0].x && faceIndices[1].y == faceIndices2[0].y && faceIndices[2].x == faceIndices2[3].x && faceIndices[2].y == faceIndices2[3].y && faceIndices[3].x == faceIndices2[2].x && faceIndices[3].y == faceIndices2[2].y)
            {
                cube.HiddenSides |= (byte)faceFlagCube;
                neighborCube.HiddenSides |= (byte)faceFlagOpposite;
            }
            break;
        }
    }

    private static void GetMeshBounds(ref Bounds bounds, Dictionary<IntVector, Cell> cells) { }
    private static int RebuildMesh(Dictionary<IntVector, Cell> cells, float scale) { return default; }
    private static Vector2[] GetFaceUvs(Vector3[] faceVertices, Face face, float scale) { return default; }
}
