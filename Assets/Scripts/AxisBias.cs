using System;
using UnityEngine;

public class AxisBias : MonoBehaviour
{
    [SerializeField]
    private AnimationCurve horizontalBias;

    public AxisBias() { }

    public Vector3 GetBiasedVector(Vector3 inputVector) { return default; }
    private Vector3 GetBiased(float dotVal, Vector3 normalizedInputVector, Vector3 biasVector) { return default; }
}
