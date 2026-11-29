using System;
using UnityEngine;

public class MVComponent : MonoBehaviour
{
    public bool findWorldObjectParent;
    protected MVWorldObjectClient worldObjectParent;

    public MVComponent() { }

    protected virtual void Awake() { }
    public void FindWorldObjectParent() { }
}
