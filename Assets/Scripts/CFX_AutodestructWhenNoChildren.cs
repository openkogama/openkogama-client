using System;
using UnityEngine;
using Object = UnityEngine.Object;

public class CFX_AutodestructWhenNoChildren : MonoBehaviour
{
    public CFX_AutodestructWhenNoChildren() { }

    private void Update()
    {
        if (transform.childCount == 0)
        {
            Object.Destroy(gameObject);
        }
    }
}
