using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameMeterVisuals
{
    public class GameMeterUpdatedEffect : GameMeterVisualEffect
    {
        [SerializeField]
        private float scaleStrength;
        [SerializeField]
        private float scaleTime;
        [SerializeField]
        private RectTransform scaleTarget;
        private Vector3 startSize;

        public GameMeterUpdatedEffect() { }

        private void OnEnable() { }
        public override void ExecuteEffect() { }
        private IEnumerator AnimateScale() { return default; }
        private void OnDisable() { }
    }
}
