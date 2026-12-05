using System;
using UnityEngine;

public class CFX2_AutoRotate : MonoBehaviour
{
    public Vector3 speed = new Vector3(0f, 40f, 0f);

    public CFX2_AutoRotate() { }

    private void Start()
    {
    }

    private void Update()
    {
        transform.Rotate(speed * Time.deltaTime);
    }
}
