using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HamburgerMenuControl : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private GameObject sideMenu;
    [SerializeField]
    private GameObject overlay;
    [Header("Settings")]
    [SerializeField]
    private float animationTime = 0.3f;
    private bool isHamburgerMenuOpen;

    public HamburgerMenuControl() { }

    public void OpenHamburgerMenu() { }
    private IEnumerator CloseHamburgerMenuFunction() { return default; }
    public void CloseHamburgerMenu() { }

    public void ExitApplication()
    {
        Application.Quit();
    }
}
