using System;

namespace ThemeTimers
{
    public class Timer : ITimer
    {
        private float timeScale;

        public float Time { get; private set; }

        public Timer(float initialTime, float cycleLength) { }

        public void Update() { }
    }
}
