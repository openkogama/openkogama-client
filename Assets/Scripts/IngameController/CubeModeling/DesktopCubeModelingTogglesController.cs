using System;
using UGUI.Desktop.Scripts.EditMode.ToolToggles;
using UnityEngine;

namespace IngameController.CubeModeling
{
    public class DesktopCubeModelingTogglesController : MonoBehaviour
    {
        [SerializeField]
        private ToggleDrawPlaneHandlerTerrain toggleDrawPlane;
        [SerializeField]
        private ToggleSnapToGrid toggleSnapToGrid;
        [SerializeField]
        private ToggleLogic toggleLogic;
        [SerializeField]
        private ToggleCameraEffects toggleCameraEffects;

        public DesktopCubeModelingTogglesController() { }

        private void Awake()
        {
            ToggleStatHandlerBase toggleStatHandlerBase = toggleCameraEffects.toggleStatHandlerBase;
            toggleStatHandlerBase.OnStartSetValue = (ToggleStateHandlerOnStartSetValue)Delegate.Combine(toggleStatHandlerBase.OnStartSetValue, new ToggleStateHandlerOnStartSetValue(StartSetValue));
            PostProcessingManager.OnIsPostProcessEffectsEnabledChanged = (Action<bool>)Delegate.Combine(PostProcessingManager.OnIsPostProcessEffectsEnabledChanged, new Action<bool>(CamEffectsUpdate));
            PostProcessingManager.OnGameHasPostProcessingChanged = (Action<bool>)Delegate.Combine(PostProcessingManager.OnGameHasPostProcessingChanged, new Action<bool>(OnGameCameraEffectsChange));
        }

        public void Initialize(CubeModelingStateMachine cubeModelingStateMachine)
        {
            if (!PostProcessingManager.HasGamePostProcessEffects)
            {
                toggleCameraEffects.gameObject.SetActive(value: false);
            }
        }

        private void OnGameCameraEffectsChange(bool obj)
        {
            toggleCameraEffects.gameObject.SetActive(obj);
        }

        private bool StartSetValue()
        {
            return PostProcessingManager.IsPostProcessEffectsEnabled;
        }

        private void CamEffectsUpdate(bool obj)
        {
            if (!toggleCameraEffects.ignoreCamEffectCallback)
            {
                toggleCameraEffects.toggleStatHandlerBase.ToggleState = obj;
            }
            toggleCameraEffects.ignoreCamEffectCallback = false;
            if (!toggleCameraEffects.gameObject.activeSelf)
            {
                toggleCameraEffects.gameObject.SetActive(value: true);
            }
        }

        private void OnDestroy()
        {
            ToggleStatHandlerBase toggleStatHandlerBase = toggleCameraEffects.toggleStatHandlerBase;
            toggleStatHandlerBase.OnStartSetValue = (ToggleStateHandlerOnStartSetValue)Delegate.Remove(toggleStatHandlerBase.OnStartSetValue, new ToggleStateHandlerOnStartSetValue(StartSetValue));
            PostProcessingManager.OnIsPostProcessEffectsEnabledChanged = (Action<bool>)Delegate.Remove(PostProcessingManager.OnIsPostProcessEffectsEnabledChanged, new Action<bool>(CamEffectsUpdate));
            PostProcessingManager.OnGameHasPostProcessingChanged = (Action<bool>)Delegate.Remove(PostProcessingManager.OnGameHasPostProcessingChanged, new Action<bool>(OnGameCameraEffectsChange));
        }
    }
}
