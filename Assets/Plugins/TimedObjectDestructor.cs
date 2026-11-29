using System;
using UnityEngine;

public class TimedObjectDestructor : MonoBehaviour
{
    [SerializeField]
    private float timeOut;
    [SerializeField]
    private bool detachChildren;

    public TimedObjectDestructor() { }

    private void Awake() { }
    private void DestroyNow() { }
}
