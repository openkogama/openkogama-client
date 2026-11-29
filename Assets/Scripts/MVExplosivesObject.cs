using System;
using UnityEngine;

public class MVExplosivesObject : ObjectPrefab
{
    [SerializeField]
    private GameObject visualObject;

    public GameObject VisualObject { get => default; }

    public MVExplosivesObject() { }
}
