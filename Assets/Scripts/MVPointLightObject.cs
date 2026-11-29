using System;
using UnityEngine;

public class MVPointLightObject : ObjectPrefab
{
    [SerializeField]
    private Light pointLight;
    [SerializeField]
    private GameObject visualObject;
    [SerializeField]
    private StreamedTextureToMeshRenderer streamedTexture;
    [SerializeField]
    private MeshRenderer pointLightPlaneMesh;
    [SerializeField]
    private Transform pointLightPlaneTransform;

    public GameObject VisualObject { get => default; }
    public Light PointLight { get => default; }
    public StreamedTextureToMeshRenderer StreamedTexture { get => default; }
    public MeshRenderer PointLightPlaneMesh { get => default; }
    public Transform PointLightPlaneTransform { get => default; }

    public MVPointLightObject() { }
}
