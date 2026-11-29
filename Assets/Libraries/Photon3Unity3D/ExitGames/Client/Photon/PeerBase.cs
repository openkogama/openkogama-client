using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using Photon.SocketServer.Security;

namespace ExitGames.Client.Photon
{
    public abstract class PeerBase
    {
        internal PhotonPeer photonPeer;
        public IProtocol SerializationProtocol;
        internal ConnectionProtocol usedTransportProtocol;
        internal IPhotonSocket PhotonSocket;
        internal ConnectionStateValue peerConnectionState;
        internal int ByteCountLastOperation;
        internal int ByteCountCurrentDispatch;
        internal NCommand CommandInCurrentDispatch;
        internal int packetLossByCrc;
        internal int packetLossByChallenge;
        internal readonly Queue<MyAction> ActionQueue;
        internal short peerID;
        internal int serverTimeOffset;
        internal bool serverTimeOffsetIsAvailable;
        internal int roundTripTime;
        internal int roundTripTimeVariance;
        internal int lastRoundTripTime;
        internal int lowestRoundTripTime;
        internal int lastRoundTripTimeVariance;
        internal int highestRoundTripTimeVariance;
        internal int timestampOfLastReceive;
        internal static short peerCount;
        internal long bytesOut;
        internal long bytesIn;
        internal object CustomInitData;
        public string AppId;
        internal EventData reusableEventData;
        internal int timeBase;
        internal int timeoutInt;
        internal int timeLastAckReceive;
        internal int longestSentCall;
        internal int timeLastSendAck;
        internal int timeLastSendOutgoing;
        internal bool ApplicationIsInitialized;
        internal bool isEncryptionAvailable;
        internal int outgoingCommandsInStream;
        protected internal static Queue<StreamBuffer> MessageBufferPool;
        internal ICryptoProvider CryptoProvider;
        private readonly Random lagRandomizer;
        internal readonly LinkedList<SimulationItem> NetSimListOutgoing;
        internal readonly LinkedList<SimulationItem> NetSimListIncoming;
        private readonly NetworkSimulationSet networkSimulationSettings;
        internal int TrafficPackageHeaderSize;
        private int commandLogSize;
        internal Queue<CmdLogItem> CommandLog;
        internal Queue<CmdLogItem> InReliableLog;

        internal System.Type SocketImplementation { get => default; }
        public string ServerAddress { get; internal set; }
        internal IPhotonPeerListener Listener { get => default; }
        public DebugLevel debugOut { get => default; }
        internal int DisconnectTimeout { get => default; }
        internal int timePingInterval { get => default; }
        internal byte ChannelCount { get => default; }
        internal int timeInt { get => default; }
        internal bool IsSendingOnlyAcks { get => default; }
        internal int mtu { get => default; }
        protected internal bool IsIpv6 { get => default; }
        public NetworkSimulationSet NetworkSimulationSettings { get => default; }
        internal bool TrafficStatsEnabled { get => default; }
        internal TrafficStats TrafficStatsIncoming { get => default; }
        internal TrafficStats TrafficStatsOutgoing { get => default; }
        internal TrafficStatsGameLevel TrafficStatsGameLevel { get => default; }
        internal int CommandLogSize { get => default; }

        internal delegate void MyAction();

        protected PeerBase() { }
        static PeerBase() { }

        public static StreamBuffer MessageBufferPoolGet() { return default; }
        public static void MessageBufferPoolPut(StreamBuffer buff) { }
        internal virtual void InitPeerBase() { }
        internal abstract bool Connect(string serverAddress, string appID, object customData = null);
        private string GetHttpKeyValueString(Dictionary<string, string> dic) { return default; }
        internal byte[] PrepareConnectData(string serverAddress, string appID, object custom) { return default; }
        internal string PepareWebSocketUrl(string serverAddress, string appId, object customData) { return default; }
        public abstract void OnConnect();
        internal void InitCallback() { }
        internal abstract void Disconnect();
        internal abstract void StopConnection();
        internal abstract void FetchServerTimestamp();
        internal abstract bool EnqueueOperation(Dictionary<byte, object> parameters, byte opCode, SendOptions sendParams, EgMessageType messageType = EgMessageType.Operation);
        internal abstract StreamBuffer SerializeOperationToMessage(byte opCode, Dictionary<byte, object> parameters, EgMessageType messageType, bool encrypt);
        internal abstract bool SendOutgoingCommands();
        internal abstract void ReceiveIncomingCommands(byte[] inBuff, int dataLength);
        internal abstract bool DispatchIncomingCommands();
        internal virtual bool DeserializeMessageAndCallback(StreamBuffer stream) { return default; }
        internal void UpdateRoundTripTimeAndVariance(int lastRoundtripTime) { }
        internal void DeriveSharedKey(OperationResponse operationResponse) { }
        internal virtual void InitEncryption(byte[] secret) { }
        internal void EnqueueActionForDispatch(MyAction action) { }
        internal void EnqueueDebugReturn(DebugLevel level, string debugReturn) { }
        internal void EnqueueStatusCallback(StatusCode statusValue) { }
        internal void SendNetworkSimulated(byte[] dataToSend) { }
        internal void ReceiveNetworkSimulated(byte[] dataReceived) { }
        protected internal void NetworkSimRun() { }
        internal void CommandLogResize() { }
        internal void CommandLogInit() { }
    }
}
