using System;
using UnityEngine;

public class TriggerBoxEvents : MonoBehaviour
{
    [SerializeField]
    [Tooltip("Will be fetched with GetComponent<Collider>(), if null.")]
    private Collider triggerCollider;
    private bool isInTrigger;

    public Collider Collider { get => default; }
    public bool IsInTrigger { get => default; }

    public event EventHandler<TriggerEventArgs> TriggerEnterOverride;
    public event EventHandler<TriggerEventArgs> TriggerExitOverride;
    public event EventHandler<TriggerEventArgs> TriggerEnter;
    public event EventHandler<TriggerEventArgs> TriggerExit;

    public TriggerBoxEvents() { }

    protected void OnValidate() { }
    public void OnMVTriggerEnter(Collider other) { }
    public void OnMVTriggerExit(Collider other) { }
    private MVWorldObjectClient GetValidWorldObject(Collider other) { return default; }
}
