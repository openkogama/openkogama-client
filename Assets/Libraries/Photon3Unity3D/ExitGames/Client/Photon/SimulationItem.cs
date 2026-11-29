using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;

namespace ExitGames.Client.Photon
{
    internal class SimulationItem
    {
        internal readonly Stopwatch stopw;
        public int TimeToExecute;
        public byte[] DelayedData;

        public int Delay { get; internal set; }

        public SimulationItem() { }
    }
}
