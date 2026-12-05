using System;
using UnityEngine;

public class TailDebug : MonoBehaviour
{
    public bool forceupdate;

    public TailDebug() { }

    private void OnValidate()
    {
        transform.up = transform.position;
    }
}
