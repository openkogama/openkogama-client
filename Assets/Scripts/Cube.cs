using System;
using System.Collections.Generic;
using MV.WorldObject;
using UnityEngine;

public class Cube : CubeBase
{
    private static Vector3[] cornersBookkeeping;
    private byte hiddenSides;

    public byte HiddenSides { get => default; set { } }

    public Cube(byte[] byteCorners, byte[] faceMaterials) : base(default(byte)) { }
    public Cube(BytePacker bp, byte byteFlags) : base(default(byte)) { }
    static Cube() { }

    public Cube Clone() { return default; }
    private bool IsSideVisible(FaceFlags face) { return default; }
    public static Cube Clone(Cube original) { return default; }
    public static byte[] CreateMaterialArray(byte material) { return default; }
    public static Vector3[] GetCorners(Cube cube, Face face) { return default; }
    public static void SetMaterial(Cube cube, Face face, byte materialId) { }
    public static Vector3[] GetVertices(Cube cube) { return default; }
    public static IntVector GetCubePosAboveFace(IntVector localPos, Face face) { return default; }
    public static Face GetFaceIdentityFromLocalDir(Vector3 localDir) { return default; }
    public static Vector3 GetFaceAxis(Face face) { return default; }
    public static List<Vector3> GetCorners(List<Vector2> clockwiseCorners, Face direction) { return default; }
    public static void SetFace(Cube cube, Face face, Vector3[] faceVertices) { }
    public static bool IsFaceBoxSideAligened(Cube cube, Face face) { return default; }
    public static void UnIndentFace(Cube cube, Face face) { }
    public static Vector3[] GetVerticesWorldAxisAligned(Cube cube, IntVector iVector) { return default; }
    private static float CalculateAOLightCheap(Face face, int faceCornerIndex, Dictionary<IntVector, Cell> cells, IntVector cubePos, bool inside) { return default; }
    private static float CalculateAOLightExpensive(Face face, int faceCornerIndex, Dictionary<IntVector, Cell> cells, IntVector cubePos, int[] cornerIndexToVertex, Vector3 normal) { return default; }
    public static FaceData[] GenerateCubeFaces(Cube cube, IntVector cubePos, Dictionary<IntVector, Cell> cells) { return default; }
    private static FaceData[] GenerateCubeFacesExpensive(Cube cube, IntVector cubePos, Dictionary<IntVector, Cell> cells) { return default; }
    private static FaceData[] GenerateCubeFacesCheap(Cube cube, IntVector cubePos, Dictionary<IntVector, Cell> cells) { return default; }
    private static FaceData GenerateFaceDataExpensive(Face face, IntVector cubePos, Dictionary<IntVector, Cell> cells) { return default; }
    private static FaceData GenerateFaceDataCheap(Face face, IntVector cubePos, Dictionary<IntVector, Cell> cells, Func<int, bool> insideCheck) { return default; }
    private static float CalculateAOBleed(FaceData faceData, int index) { return default; }
    public static Face GetFace(Vector3[] corners, Vector3[] triangleVertices) { return default; }
    public static Vector3[] GetFace(Vector3[] corners, Face face) { return default; }
    public static Vector3[] GetFaceVerticesWorld(GameObject gameObject, Cube cube, Face face, IntVector iVector) { return default; }
    public static Vector3[] GetEdge(Cube cube, Face face, Edge edge) { return default; }
    public static void SetEdge(Cube cube, Face face, Edge edge, Vector3[] edgeVertices) { }
    public static Edge GetEdge(GameObject gameObject, Cube cube, Face face, Vector3 pos, IntVector iVector) { return default; }
    public static Vector3[] GetEdgeVerticesWorld(GameObject gameObject, Cube cube, Face face, Edge edge, IntVector iVector) { return default; }
    private static bool IsOutOfBound(Vector3[] corners) { return default; }
    public static void MoveVertex(CubePickingInfo info, float value, Vector3 axis, bool edgeIndex0, bool edgeIndex1, ref CubeOutOfBoundState coob) { }
    public static void MoveEdge(CubePickingInfo info, float value, Vector3 axis, ref CubeOutOfBoundState coob) { }
    private static bool FaceIsOutOfCubeBoundery(Vector3[] faceVertices) { return default; }
    private static void AddDeltaToFace(ref Vector3[] faceVertices, float delta, Vector3 axis) { }
    private static void ClampFace(ref Vector3[] faceVertices) { }
    public static void MoveFace(CubePickingInfo info, float delta, Vector3 axis, ref CubeOutOfBoundState outOfBoundState) { }
    private static List<Vector3> GetCorners(Vector3[] counterClockwiseFace, Face direction) { return default; }
    public static Vector3[] GetNormals(Vector3[] corners, Face face) { return default; }
    private static Vector3 GetDefaultNormal(Face face) { return default; }
    private static Vector3[] GetVertices(Vector3[] corners) { return default; }
    private static void SetFace(ref Vector3[] corners, Face face, Vector3[] faceVertices) { }
    private static List<Vector3> SquareCornersToCubeCorners(List<Vector2> corners, Face direction) { return default; }
    private static List<Vector3> CreateCubeCornersFromTopFace(List<Vector3> cubeCorners, Face direction) { return default; }
    private static Quaternion GetFromTopRotation(Face direction) { return default; }
    private static Vector3[] RotateFaceToTop(Cube cube, Face direction) { return default; }
    private static Quaternion GetToTopRotation(Face direction) { return default; }
    private static void SetEdge(ref Vector3[] corners, Face face, Edge edge, Vector3[] edgeVertices) { }
    private static bool IsFaceCollapsed(Vector3[] faceIndices) { return default; }
    private static bool IsFaceValid(Vector3[] faceIndices, Face face) { return default; }
    public static bool IsCollapsed(Vector3[] corners) { return default; }
    public static bool GetPlaneVertices(Vector3[] corners, ref Vector3[] planeVertices) { return default; }
    public static bool IsLegal(Vector3[] corners) { return default; }
    private static bool IsCornersValid(Vector3[] corners) { return default; }
    private static void GetTriangle(int triangleNr, Vector3[] triangleVertices, Vector3[] corners) { }
}
