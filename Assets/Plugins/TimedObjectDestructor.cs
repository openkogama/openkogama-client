using System;
using UnityEngine;
using Object = UnityEngine.Object;

public class TimedObjectDestructor : MonoBehaviour
{
    [SerializeField]
    private float timeOut = 1f;
    [SerializeField]
    private bool detachChildren;

    public TimedObjectDestructor() { }

    private void Awake()
    {
        Invoke("DestroyNow", timeOut);
    }

    private void DestroyNow()
    {
        if (detachChildren)
        {
            transform.DetachChildren();
        }
        Object.Destroy(gameObject);
    }
}
