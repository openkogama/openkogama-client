using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;

namespace ExitGames.Client.Photon
{
    public class NetworkSimulationSet
    {
        private bool isSimulationEnabled;
        private int outgoingLag;
        private int outgoingJitter;
        private int outgoingLossPercentage;
        private int incomingLag;
        private int incomingJitter;
        private int incomingLossPercentage;
        internal PeerBase peerBase;
        private Thread netSimThread;
        public readonly ManualResetEvent NetSimManualResetEvent;

        protected internal bool IsSimulationEnabled { get => default; set { } }
        public int OutgoingLag { get => default; }
        public int OutgoingJitter { get => default; }
        public int OutgoingLossPercentage { get => default; }
        public int IncomingLag { get => default; }
        public int IncomingJitter { get => default; }
        public int IncomingLossPercentage { get => default; }
        public int LostPackagesOut { get; internal set; }
        public int LostPackagesIn { get; internal set; }

        public NetworkSimulationSet() { }

        public override string ToString() { return default; }
    }
}
