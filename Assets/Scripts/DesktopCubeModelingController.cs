using System;
using System.Collections;
using System.Collections.Generic;
using IngameController.CubeModeling;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DesktopCubeModelingController : MonoBehaviour
{
    [SerializeField]
    private RawImage materialsButtonImage;
    [SerializeField]
    private DesktopCubeModelingToolsController desktopCubeModelingController;
    [SerializeField]
    private DesktopCubeModelingTogglesController togglesController;
    [SerializeField]
    private Sprite errorSprite;
    [SerializeField]
    private UploadGameScreenshotHandler screenshotHandler;
    private IEnumerator setButtonTextureRoutine;

    public DesktopCubeModelingController() { }

    public void Initialize(CubeModelingStateMachine cubeModelingStateMachine) { }
    public void SetMaterial(byte materialId) { }
    private IEnumerator SetButtonTextureRoutine(byte materialId) { return default; }
    public void SwitchToDefaultTool() { }
    public void PublishGame() { }
    public void PublishCallback(bool confirmed, ConfirmationPopup popup) { }
    private void OnPublishPlanetFinished(string completionMessage) { }
    public void TakeScreenshot() { }
}
