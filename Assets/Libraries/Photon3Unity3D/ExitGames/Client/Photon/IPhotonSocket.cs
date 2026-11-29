using System;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;

namespace ExitGames.Client.Photon
{
    public abstract class IPhotonSocket
    {
        protected internal PeerBase peerBase;
        protected readonly ConnectionProtocol Protocol;
        public bool PollReceive;

        protected IPhotonPeerListener Listener { get => default; }
        protected internal int MTU { get => default; }
        public PhotonSocketState State { get; protected set; }
        public bool Connected { get => default; }
        public string ServerAddress { get; protected set; }
        protected static string ServerIpAddress { get; set; }
        public int ServerPort { get; protected set; }
        public bool AddressResolvedAsIpv6 { get; protected internal set; }
        protected string UrlProtocol { get; set; }
        protected string UrlPath { get; set; }

        public IPhotonSocket(PeerBase peerBase) { }

        public virtual bool Connect() { return default; }
        public abstract bool Disconnect();
        public abstract PhotonSocketError Send(byte[] data, int length);
        public void HandleReceivedDatagram(byte[] inBuffer, int length, bool willBeReused) { }
        public bool ReportDebugOfLevel(DebugLevel levelOfMessage) { return default; }
        public void EnqueueDebugReturn(DebugLevel debugLevel, string message) { }
        protected internal void HandleException(StatusCode statusCode) { }
        protected internal bool TryParseAddress(string url, out string address, out ushort port, out string urlProtocol, out string urlPath) { address = default; port = default; urlProtocol = default; urlPath = default; return default; }
        protected internal IPAddress[] GetIpAddresses(string hostname) { return default; }
        private int AddressSortComparer(IPAddress x, IPAddress y) { return default; }
    }
}
