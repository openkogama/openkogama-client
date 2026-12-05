using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class FirstTimeRequestEvaluateElementsDelayed : MonoBehaviour
{
    public FirstTimeRequestEvaluateElementsDelayed() { }

    private void OnEnable()
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IFirstTimeElementActivator x, BaseEventData y) =>
        {
            x.RequestEvaluateActivatableElements();
        });
    }
}
