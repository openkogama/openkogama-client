using System;
using MV.WorldObject;
using UnityEngine;

public class FaceData
{
    public Vector3[] faceVertices = new Vector3[4];
    public float[] lightValues = new float[4];
    public Face face;

    public FaceData() { }
}
