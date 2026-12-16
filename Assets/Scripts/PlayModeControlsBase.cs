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
    private bool testForLowFPS = true;
    private bool waitedUntilPlaying;

    protected PlayModeControlsBase() { }

    private void OnEnable()
    {
        if (testForLowFPS)
        {
            waitForMs = new WaitForTicks(5000);
            testForLowFPS = false;
        }
    }

    private void Update()
    {
        if (!waitedUntilPlaying && waitForMs.TimeIsUp)
        {
            waitedUntilPlaying = true;
        }
        if (PickupGUI.ShowEquipableUI != showingEquipableUI)
        {
            crossHairGO.SetActive((PickupGUI.ShowEquipableUI & PickupGUIFlags.ShowCrosshair) != 0);
            showingEquipableUI = PickupGUI.ShowEquipableUI;
        }
    }

    public void ShowEUseIcon(ShowUseOption option)
    {
        useButtonLarge.gameObject.SetActive(true);
        useButtonLarge.CalculateUseGraphics(option);
    }

    public void HideEUseIcon()
    {
        useButtonLarge.gameObject.SetActive(false);
    }

    public IGUICrossHair GetCrossHair()
    {
        return crossHair;
    }
}
