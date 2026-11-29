using System;
using UnityEngine;

public class FirstTimeChildDestroyedCallback : MonoBehaviour
{
    private Action Destroyed;

    public FirstTimeChildDestroyedCallback() { }

    public void SubscribeToOnDestroyed(Action onDestroyed) { }
    private void OnDestroy() { }
}
