using System;
using UnityEngine;
using UnityEngine.Events;

namespace UGUI.Desktop.Scripts.EditMode.ToolToggles
{
    public class ToggleCameraEffects : ToggleHandler
    {
        [SerializeField]
        public ToggleStatHandlerBase toggleStatHandlerBase;
        public bool ignoreCamEffectCallback;

        public ToggleCameraEffects() { }

        private void Update()
        {
            toggleStatHandlerBase.ToggleState = PostProcessingManager.IsPostProcessEffectsEnabled;
        }

        public override void ExecuteToggleState(bool toggleState, UnityAction<bool> toggleCallback)
        {
            ignoreCamEffectCallback = true;
            PostProcessingManager.IsPostProcessEffectsEnabled = toggleState;
            toggleCallback(toggleState);
            ignoreCamEffectCallback = false;
        }
    }
}
