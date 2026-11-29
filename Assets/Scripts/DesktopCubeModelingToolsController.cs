using System;
using UnityEngine;
using UnityEngine.UI;

public class DesktopCubeModelingToolsController : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Button defaultTool;
    [Header("Buttons")]
    [SerializeField]
    protected UnityEngine.UI.Button editCube;
    [SerializeField]
    protected UnityEngine.UI.Button deletecube;
    [SerializeField]
    protected UnityEngine.UI.Button paintCube;
    [SerializeField]
    protected UnityEngine.UI.Button pickCubeColor;
    [Header("Settings")]
    [SerializeField]
    private float disabledAlpha;
    [SerializeField]
    private float enabledAlpha;
    private CubeModelingStateMachine cubeModelingStateMachine;

    public CubeModelingEvent ActiveTool { get; private set; }

    public DesktopCubeModelingToolsController() { }

    private void Awake() { }
    public CubeModelingStateMachine.HoverType CurrentlyHovered() { return default; }
    public virtual void SetupButtons() { }
    public void Initialize(CubeModelingStateMachine cubeModelingStateMachine) { }
    private void Start() { }
    protected void SetToolActive(CubeModelingEvent cubeTool) { }
    private void SetButtonTransparency(CubeModelingEvent cubeTool) { }
    public void Select(CubeModelingEvent tool) { }
    public void SetAllToTransparent() { }
    private void SetAlpha(Image image, float alpha) { }
    public void SwitchToDefaultTool() { }
}
