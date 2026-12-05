using System;
using UnityEngine;

public class FirstTimeChildDestroyedCallback : MonoBehaviour
{
    private Action Destroyed;

    public FirstTimeChildDestroyedCallback() { }

    public void SubscribeToOnDestroyed(Action onDestroyed)
    {
        Destroyed = onDestroyed;
    }

    private void OnDestroy()
    {
        if (Destroyed != null)
        {
            Destroyed();
        }
    }
}
