using UnityStandardAssets.CrossPlatformInput;
using System;
using System.Collections.Generic;
using UnityEngine;

public class TouchInputMap : IKogamaInputMap
{
    private Dictionary<KogamaControls, string[]> ButtonMapping = new Dictionary<KogamaControls, string[]>
    {
        { KogamaControls.Jump, new string[] { "Jump" } },
        { KogamaControls.Use, new string[] { "Use" } },
        { KogamaControls.Fire, new string[] { "Fire" } },
        { KogamaControls.Respawn, new string[] { "Respawn" } },
        { KogamaControls.DropCurrentItem, new string[] { "DropWeapon" } },
        { KogamaControls.Holster, new string[] { "Holster" } },
        { KogamaControls.PointerSelect, new string[] { "PointerSelect" } },
        { KogamaControls.PointerSelectAlt, new string[] { "PointerSelectAlt" } },
        { KogamaControls.FocusOnSelectedModel, new string[] { "FocusOnSelectedModel" } },
        { KogamaControls.Deprecated_ToggleHD, new string[] { "ToggleHD" } },
        { KogamaControls.MoveForward, new string[] { "MoveForward" } },
        { KogamaControls.EditMoveForward, new string[] { "EditMoveForward" } },
        { KogamaControls.EditMoveBackwards, new string[] { "EditMoveBackwards" } },
        { KogamaControls.EditMoveLeft, new string[] { "EditMoveLeft" } },
        { KogamaControls.EditMoveRight, new string[] { "EditMoveRight" } },
        { KogamaControls.EditMoveUp, new string[] { "EditMoveUp" } },
        { KogamaControls.EditMoveDown, new string[] { "EditMoveDown" } },
        { KogamaControls.EditMoveFast, new string[] { "EditMoveFast" } },
        { KogamaControls.ToggleDrawPlane, new string[] { "ToggleDrawPlane" } },
        { KogamaControls.ChangeMaterial, new string[] { "ChangeMaterial" } },
        { KogamaControls.OpenInventory, new string[] { "OpenInventory" } },
        { KogamaControls.ActivateEditCubeTool, new string[] { "ActivateEditCubeTool" } },
        { KogamaControls.ActivateDeleteCubeTool, new string[] { "ActivateDeleteCubeTool" } },
        { KogamaControls.ActivatePaintCubeTool, new string[] { "ActivatePaintCubeTool" } },
        { KogamaControls.ActivatePickColorTool, new string[] { "ActivatePickColorTool" } },
        { KogamaControls.TogglePlayInEditor, new string[] { "TogglePlayInEditor" } },
        { KogamaControls.ToggleGripdSnapSize, new string[] { "ToggleGripdSnapSize" } },
        { KogamaControls.ToggleLogicRendering, new string[] { "ToggleLogicRendering" } },
        { KogamaControls.ToggleFullScreen, new string[] { "ToggleFullScreen" } },
        { KogamaControls.ShowPlayerWindow, new string[] { "ShowPlayerWindow" } },
        { KogamaControls.CreateNewModel, new string[] { "CreateNewModel" } },
        { KogamaControls.ShowChat, new string[] { "ShowChat" } },
        { KogamaControls.MoveDrawPlaneUp, new string[] { "MoveDrawPlaneUp" } },
        { KogamaControls.MoveDrawPlaneDown, new string[] { "MoveDrawPlaneDown" } },
        { KogamaControls.ToggleCameraEffects, new string[] { "ToggleCameraEffects" } }
    };
    private Dictionary<KogamaControls, KeyCode> KeyCodeMapping = new Dictionary<KogamaControls, KeyCode>
    {
        { KogamaControls.Escape, KeyCode.Escape }
    };

    public TouchInputMap() { }

    public bool GetBooleanControl(KogamaControls control, KeyState keyState)
    {
        if (ButtonMapping.ContainsKey(control))
        {
            string[] array = ButtonMapping[control];
            foreach (string name in array)
            {
                switch (keyState)
                {
                case KeyState.Up:
                    return CrossPlatformInputManager.GetButtonUp(name);
                case KeyState.Down:
                    return CrossPlatformInputManager.GetButtonDown(name);
                case KeyState.Pressed:
                    return CrossPlatformInputManager.GetButton(name);
                }
            }
            return false;
        }
        if (KeyCodeMapping.ContainsKey(control))
        {
            switch (keyState)
            {
            case KeyState.Up:
                return Input.GetKeyUp(KeyCodeMapping[control]);
            case KeyState.Down:
                return Input.GetKeyDown(KeyCodeMapping[control]);
            case KeyState.Pressed:
                return Input.GetKey(KeyCodeMapping[control]);
            default:
                return false;
            }
        }
        Debug.LogWarning("Not implemented on mobile " + control);
        return false;
    }
}
