using System;
using UnityEngine;

public class AvatarEnabledChangeHandler : MonoBehaviour
{
    public Action OnEnabled;
    public Action OnDisabled;

    public AvatarEnabledChangeHandler() { }

    private void OnEnable() { }
    private void OnDisable() { }
}
