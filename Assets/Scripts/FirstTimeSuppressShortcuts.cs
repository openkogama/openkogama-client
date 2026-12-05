using System;
using UnityEngine;

public class FirstTimeSuppressShortcuts : MonoBehaviour
{
    public FirstTimeSuppressShortcuts() { }

    private void Update()
    {
        MVInputWrapper.SuppressShortcutKeys();
    }
}
