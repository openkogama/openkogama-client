using System;
using System.Reflection;
using CodeStage.AntiCheat.ObscuredTypes;
using MV.WorldObject;
using UnityEngine;

public struct ObscuredIntVector
{
    public ObscuredShort x;
    public ObscuredShort y;
    public ObscuredShort z;
    public static readonly ObscuredIntVector One;

    public short this[int key] { get => default; set {} }

    public ObscuredIntVector(short x, short y, short z) : this() { }
    public ObscuredIntVector(int x, int y, int z) : this() { }
    public ObscuredIntVector(IntVector intVector) : this() { }
    public ObscuredIntVector(float x, float y, float z) : this() { }
    static ObscuredIntVector() { }

    public override bool Equals(object obj) { return default; }
    public bool Equals(ObscuredIntVector iV) { return default; }
    public override int GetHashCode() { return default; }
    public static bool operator ==(ObscuredIntVector a, ObscuredIntVector b) { return default; }
    public static bool operator !=(ObscuredIntVector a, ObscuredIntVector b) { return default; }
    public Vector3 ToVector3() { return default; }
    public override string ToString() { return default; }
    public static ObscuredIntVector operator +(ObscuredIntVector i1) { return default; }
    public static ObscuredIntVector operator -(ObscuredIntVector i1) { return default; }
    public static ObscuredIntVector operator +(ObscuredIntVector i1, ObscuredIntVector i2) { return default; }
    public static ObscuredIntVector operator -(ObscuredIntVector i1, ObscuredIntVector i2) { return default; }
    public static ObscuredIntVector operator *(int i, ObscuredIntVector iV) { return default; }
    public static ObscuredIntVector operator *(ObscuredIntVector iV, int i) { return default; }
    public static Vector3 operator *(ObscuredIntVector iV, Vector3 vector3) { return default; }
    public static ObscuredIntVector operator /(ObscuredIntVector iV, int i) { return default; }
    public int SquareMagnitude() { return default; }
    public static int ObscuredIntVectorToIndex(ObscuredIntVector ObscuredIntVector, int chunkSize) { return default; }
    public static ObscuredIntVector IndexToObscuredIntVector(int index, int chunkSize) { return default; }
}
