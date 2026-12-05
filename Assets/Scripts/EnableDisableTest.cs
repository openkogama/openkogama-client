using System;
using UnityEngine;

public class EnableDisableTest : MonoBehaviour
{
    public EnableDisableTest() { }

    private void Start()
    {
    }

    private void Update()
    {
    }

    private void OnEnable()
    {
        Debug.Log("OnEnable");
    }

    private void OnDisable()
    {
        Debug.Log("OnDisable");
    }
}
