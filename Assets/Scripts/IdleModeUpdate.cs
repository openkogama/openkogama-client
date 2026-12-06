using System;
using UnityEngine;

public class IdleModeUpdate : MonoBehaviour
{
    public IdleModeUpdate() { }

    public void Update()
    {
        if (Input.touchCount > 0)
        {
            AwayMonitor.UpdateIdleAction();
        }
    }
}
