using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CFX_ShurikenThreadFix : MonoBehaviour
{
    private ParticleSystem[] systems;

    public CFX_ShurikenThreadFix() { }

    private void Awake() { }
    private IEnumerator WaitFrame() { return default; }
}
