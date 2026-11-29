using System;
using UnityEngine;

public class InGameButtons : MonoBehaviour
{
    [SerializeField]
    private RectTransform fire;
    [SerializeField]
    private RectTransform point;
    [SerializeField]
    private RectTransform dropWeapon;
    [SerializeField]
    private RectTransform leaveVehicle;
    [SerializeField]
    private GameObject respawnButton;
    [SerializeField]
    private RectTransform holsterButton;
    [SerializeField]
    private RectTransform jumpButton;
    private PickupGUIFlags showingEquipableUI;

    public InGameButtons() { }

    private void Update() { }
    private void HandleFireVisibility() { }
    private void HandleInPlayMode() { }
    private void HandleNotInPlayMode() { }
}
