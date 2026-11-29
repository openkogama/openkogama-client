using System;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices;

namespace ExitGames.Client.Photon
{
    internal class SocketUdp : IPhotonSocket, IDisposable
    {
        private Socket sock;
        private readonly object syncer;

        public SocketUdp(PeerBase npeer) : base(default(PeerBase)) { }

        ~SocketUdp() { }
        public void Dispose() { }
        public override bool Connect() { return default; }
        public override bool Disconnect() { return default; }
        public override PhotonSocketError Send(byte[] data, int length) { return default; }
        internal void DnsAndConnect() { }
        public void ReceiveLoop() { }
    }
}
