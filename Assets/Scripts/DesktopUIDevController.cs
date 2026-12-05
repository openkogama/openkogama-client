using System;
using UnityEngine;

public class DesktopUIDevController : MonoBehaviour
{
    [SerializeField]
    private UIStack uiStack;
    [SerializeField]
    private GameObject stackBottom;

    public DesktopUIDevController() { }

    private void Awake()
    {
        uiStack.Push(stackBottom);
    }
}
