using System;
using UnityEngine;

public class MVExplosivesObject : ObjectPrefab
{
    [SerializeField]
    private GameObject visualObject;

    public GameObject VisualObject => visualObject;

    public MVExplosivesObject() { }
}
