using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class CFX_AutoDestructShuriken : MonoBehaviour
{
    public bool OnlyDeactivate;

    public CFX_AutoDestructShuriken() { }

    private void OnEnable() { }
    private IEnumerator CheckIfAlive() { return default; }
}
