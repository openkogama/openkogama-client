using System;
using UnityEngine;

namespace GameMeterVisuals
{
    public abstract class GameMeterVisualEffect : MonoBehaviour
    {
        protected GameMeterVisualEffect() { }

        public abstract void ExecuteEffect();
    }
}
