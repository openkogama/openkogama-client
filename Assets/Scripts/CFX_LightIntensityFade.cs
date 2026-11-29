using System;
using UnityEngine;

[RequireComponent(typeof(Light))]
public class CFX_LightIntensityFade : MonoBehaviour
{
    public float duration;
    public float delay;
    public float finalIntensity;
    private float baseIntensity;
    public bool autodestruct;
    private float p_lifetime;
    private float p_delay;

    public CFX_LightIntensityFade() { }

    private void Start() { }
    private void OnEnable() { }
    private void Update() { }
}
