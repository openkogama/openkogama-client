using System;
using UnityEngine;

public class PortalPrefabPool : MonoBehaviour
{
    [Header("Materials")]
    [SerializeField]
    public Material RoundedRectangleMaterial;

    public static PortalPrefabPool Instance { get; private set; }

    public PortalPrefabPool() { }

    private void Awake()
    {
        Instance = this;
    }
}
