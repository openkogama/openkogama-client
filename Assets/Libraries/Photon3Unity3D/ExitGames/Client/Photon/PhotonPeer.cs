using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using ExitGames.Client.Photon.Encryption;

namespace ExitGames.Client.Photon
{
    public class PhotonPeer
    {
        [Obsolete("Check QueuedOutgoingCommands and QueuedIncomingCommands on demand instead.")]
        public int WarningSize;
        public const bool NoSocket = false;
        [Obsolete("Where dynamic linking is available, this library will attempt to load it and fallback to a managed implementation. This value is always true.")]
        public const bool NativeDatagramEncrypt = true;
        public const bool DebugBuild = true;
        protected internal byte ClientSdkId;
        private string clientVersion;
        public Dictionary<ConnectionProtocol, System.Type> SocketImplementationConfig;
        public DebugLevel DebugOut;
        private bool reuseEventInstance;
        private byte quickResendAttempts;
        public int RhttpMinConnections;
        public int RhttpMaxConnections;
        public byte ChannelCount;
        private bool crcEnabled;
        public int SentCountAllowance;
        public int InitialResendTimeMax;
        public int TimePingInterval;
        public int DisconnectTimeout;
        public static int OutgoingStreamBufferSize;
        private int mtu;
        public static bool AsyncKeyExchange;
        internal bool RandomizeSequenceNumbers;
        internal byte[] RandomizedSequenceNumbers;
        private Stopwatch trafficStatsStopwatch;
        private bool trafficStatsEnabled;
        internal PeerBase peerBase;
        private readonly object SendOutgoingLockObject;
        private readonly object DispatchLockObject;
        private readonly object EnqueueLock;
        protected internal byte[] PayloadEncryptionSecret;
        private System.Type encryptorType;
        protected internal IPhotonEncryptor Encryptor;

        protected internal byte ClientSdkIdShifted { get => default; }
        public string ClientVersion { get => default; }
        public SerializationProtocol SerializationProtocolType { get; }
        public System.Type SocketImplementation { get; internal set; }
        public IPhotonPeerListener Listener { get; protected set; }
        public bool ReuseEventInstance { get => default; }
        public bool EnableServerTracing { get; }
        public byte QuickResendAttempts { get => default; }
        public bool CrcEnabled { get => default; }
        public int ServerTimeInMilliSeconds { get => default; }
        public int RoundTripTime { get => default; }
        public ConnectionProtocol TransportProtocol { get; set; }
        public int MaximumTransferUnit { get => default; }
        public bool IsSendingOnlyAcks { get; }
        public TrafficStats TrafficStatsIncoming { get; internal set; }
        public TrafficStats TrafficStatsOutgoing { get; internal set; }
        public TrafficStatsGameLevel TrafficStatsGameLevel { get; internal set; }
        public bool TrafficStatsEnabled { get => default; }

        public PhotonPeer(ConnectionProtocol protocolType) { }
        public PhotonPeer(IPhotonPeerListener listener, ConnectionProtocol protocolType) { }
        static PhotonPeer() { }

        internal void InitializeTrafficStats() { }
        public virtual bool Connect(string serverAddress, string applicationName) { return default; }
        public virtual bool Connect(string serverAddress, string applicationName, object custom) { return default; }
        private void CreatePeerBase() { }
        public virtual void Disconnect() { }
        public virtual void Service() { }
        public virtual bool SendOutgoingCommands() { return default; }
        public virtual bool DispatchIncomingCommands() { return default; }
        public virtual bool SendOperation(byte operationCode, Dictionary<byte, object> operationParameters, SendOptions sendOptions) { return default; }
    }
}
