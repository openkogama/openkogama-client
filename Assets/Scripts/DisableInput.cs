using System;
using UnityEngine;

public class DisableInput : MonoBehaviour
{
    public DisableInput() { }

    private void Update()
    {
        MVInputWrapper.SuppressShortcutKeys();
        MVInputWrapper.SuppressInGameInput();
        MVInputWrapper.SuppressAllInput();
    }
}
