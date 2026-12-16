using System;
using UnityEngine;
using UnityEngine.Events;

namespace UGUI.Desktop.Scripts.PlayMode.LobbyState.MenuButtons
{
    public class CameraEffectsToggleExecute : ToggleHandler
    {
        [SerializeField]
        private ToggleStateHandler toggleStateHandler;
        [SerializeField]
        private ToolTip toolTip;
        private bool hasCallbacks;
        private bool ignoreCamEffectCallback;

        public CameraEffectsToggleExecute() { }

        private void Awake()
        {
            if (!PostProcessingManager.HasGamePostProcessEffects)
            {
                gameObject.SetActive(value: false);
                return;
            }
            hasCallbacks = true;
            ToggleStateHandler obj = toggleStateHandler;
            obj.OnStartSetValue = (ToggleStateHandlerOnStartSetValue)Delegate.Combine(obj.OnStartSetValue, new ToggleStateHandlerOnStartSetValue(StartSetValue));
            PostProcessingManager.OnIsPostProcessEffectsEnabledChanged = (Action<bool>)Delegate.Combine(PostProcessingManager.OnIsPostProcessEffectsEnabledChanged, new Action<bool>(CamEffectsUpdate));
        }

        private void CamEffectsUpdate(bool obj)
        {
            if (!ignoreCamEffectCallback)
            {
                toggleStateHandler.ToggleState = obj;
            }
        }

        private static bool StartSetValue()
        {
            return PostProcessingManager.IsPostProcessEffectsEnabled;
        }

        public override void ExecuteToggleState(bool toggleState, UnityAction<bool> toggleCallback)
        {
            ignoreCamEffectCallback = true;
            toolTip.SetText(toggleState ? "Disable Camera Effects" : "Enable Camera Effects");
            toggleCallback(toggleState);
            PostProcessingManager.IsPostProcessEffectsEnabled = toggleState;
            ignoreCamEffectCallback = false;
        }

        private void OnDestroy()
        {
            if (hasCallbacks)
            {
                ToggleStateHandler obj = toggleStateHandler;
                obj.OnStartSetValue = (ToggleStateHandlerOnStartSetValue)Delegate.Remove(obj.OnStartSetValue, new ToggleStateHandlerOnStartSetValue(StartSetValue));
                PostProcessingManager.OnIsPostProcessEffectsEnabledChanged = (Action<bool>)Delegate.Remove(PostProcessingManager.OnIsPostProcessEffectsEnabledChanged, new Action<bool>(CamEffectsUpdate));
            }
        }
    }
}
