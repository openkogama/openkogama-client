using System;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices;

namespace ExitGames.Client.Photon
{
    internal class SocketTcp : IPhotonSocket, IDisposable
    {
        private Socket sock;
        private readonly object syncer;

        public SocketTcp(PeerBase npeer) : base(default(PeerBase)) { }

        ~SocketTcp() { }
        public void Dispose() { }
        public override bool Connect() { return default; }
        public override bool Disconnect() { return default; }
        public override PhotonSocketError Send(byte[] data, int length) { return default; }
        internal void DnsAndConnect() { }
        public void ReceiveLoop() { }
    }
}
