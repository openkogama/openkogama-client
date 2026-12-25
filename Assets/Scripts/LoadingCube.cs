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

    private void Update()
    {
        if (MVGameControllerBase.Game != null)
        {
            time += Time.deltaTime;
            cube.transform.Rotate(Vector3.up, Time.deltaTime * 40f + Mathf.Sin(time) * cubeSpinSpeed);
            cube.transform.Rotate(Vector3.right, Time.deltaTime * 30f + Mathf.Sin(time * 2f) * cubeSpinSpeed);
            cube.transform.Rotate(Vector3.forward, Time.deltaTime * -100f + Mathf.Sin(time * 3f) * cubeSpinSpeed);
            Color.RGBToHSV(CubeMaterial.color, out float H, out float S, out float V);
            Color color = Color.HSVToRGB(H + Time.deltaTime * hueChangePerSecond, S, V);
            color.a = CubeMaterial.color.a;
            CubeMaterial.color = color;
        }
    }
}
