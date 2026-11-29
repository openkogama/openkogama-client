using System;
using UnityEngine;

public class AllWorldObjectTriggerBoxEvents : MonoBehaviour
{
    public event EventHandler<TriggerEventArgs> TriggerEnter;
    public event EventHandler<TriggerEventArgs> TriggerExit;

    public AllWorldObjectTriggerBoxEvents() { }

    private void OnTriggerEnter(Collider other) { }
    private void OnTriggerExit(Collider other) { }
}
