using System;
using UnityEngine;

public class LoadingCube : MonoBehaviour
{
    private const float hueChangePerSecond = 0.2f;
    private const float cubeSpinSpeed = 0.75f;
    [SerializeField]
    private GameObject cube;
    private float time;

    public Material CubeMaterial { get; private set; }

    public LoadingCube() { }

    private void Awake()
    {
        CubeMaterial = cube.GetComponent<MeshRenderer>().material;
    }

    private void Update() { }
}
