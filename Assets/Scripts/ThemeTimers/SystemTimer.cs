using System;

namespace ThemeTimers
{
    public class SystemTimer : ITimer
    {
        public float Time { get; private set; }

        public SystemTimer() { }

        public void Update() { }
    }
}
