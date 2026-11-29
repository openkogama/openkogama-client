using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RailRay : MonoBehaviour
{
    public Vector3 target;
    public float radius;
    public Color startColor;
    public AnimationCurve implosionFade;
    [SerializeField]
    private LineRenderer rayRenderer;
    [SerializeField]
    private ParticleSystem particles;
    [SerializeField]
    private PoolEnums railEnumType;
    private Vector3 origin;
    private Vector3 hit;
    private Color endColor;
    private float time;
    private float elapsed;

    public LineRenderer RayRenderer { get => default; }
    public ParticleSystem Particles { get => default; set { } }

    public RailRay() { }

    private void Awake() { }
    public void Reset() { }
    private void Update() { }
    private IEnumerator DoShowRay(Vector3 hit) { return default; }
}
