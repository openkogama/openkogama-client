using System;
using UnityEngine;

public abstract class PlayModeControlsBase : MonoBehaviour
{
    [SerializeField]
    private CrossHair crossHair;
    [SerializeField]
    private GameObject crossHairGO;
    [SerializeField]
    protected ShowUse useButtonLarge;
    [SerializeField]
    private JoystickControllerStack joystickControllerStack;
    private PickupGUIFlags showingEquipableUI;
    private WaitForTicks waitForMs;
    private bool testForLowFPS;
    private bool waitedUntilPlaying;

    protected PlayModeControlsBase() { }

    private void OnEnable() { }
    private void Update() { }
    public void ShowEUseIcon(ShowUseOption option) { }
    public void HideEUseIcon() { }
    public IGUICrossHair GetCrossHair() { return default; }
}
