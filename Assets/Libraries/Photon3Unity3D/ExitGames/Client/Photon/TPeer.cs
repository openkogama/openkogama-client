using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;

namespace ExitGames.Client.Photon
{
    internal class TPeer : PeerBase
    {
        private Queue<byte[]> incomingList;
        internal List<StreamBuffer> outgoingStream;
        private int lastPingResult;
        private byte[] pingRequest;
        internal static readonly byte[] tcpFramedMessageHead;
        internal static readonly byte[] tcpMsgHead;
        internal byte[] messageHeader;
        protected internal bool DoFraming;

        internal TPeer() { }
        static TPeer() { }

        internal override void InitPeerBase() { }
        internal override bool Connect(string serverAddress, string appID, object customData = null) { return default; }
        public override void OnConnect() { }
        internal override void Disconnect() { }
        internal override void StopConnection() { }
        internal override void FetchServerTimestamp() { }
        private void EnqueueInit(byte[] data) { }
        internal override bool DispatchIncomingCommands() { return default; }
        internal override bool SendOutgoingCommands() { return default; }
        internal override bool EnqueueOperation(Dictionary<byte, object> parameters, byte opCode, SendOptions sendParams, EgMessageType messageType) { return default; }
        internal override StreamBuffer SerializeOperationToMessage(byte opCode, Dictionary<byte, object> parameters, EgMessageType messageType, bool encrypt) { return default; }
        internal bool EnqueueMessageAsPayload(DeliveryMode deliveryMode, StreamBuffer opMessage, byte channelId) { return default; }
        internal void SendPing() { }
        internal void SendData(byte[] data, int length) { }
        internal override void ReceiveIncomingCommands(byte[] inbuff, int dataLength) { }
        private void ReadPingResult(byte[] inbuff) { }
        protected internal void ReadPingResult(OperationResponse operationResponse) { }
    }
}
