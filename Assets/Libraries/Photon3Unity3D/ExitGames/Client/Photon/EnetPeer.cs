using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;

namespace ExitGames.Client.Photon
{
    internal class EnetPeer : PeerBase
    {
        private List<NCommand> sentReliableCommands;
        private StreamBuffer outgoingAcknowledgementsPool;
        internal readonly int[] unsequencedWindow;
        internal int outgoingUnsequencedGroupNumber;
        internal int incomingUnsequencedGroupNumber;
        private byte udpCommandCount;
        private byte[] udpBuffer;
        private int udpBufferIndex;
        private int udpBufferLength;
        private byte[] bufferForEncryption;
        private int commandBufferSize;
        internal int challenge;
        internal int reliableCommandsRepeated;
        internal int reliableCommandsSent;
        internal int serverSentTime;
        internal static readonly byte[] udpHeader0xF3;
        internal static readonly byte[] messageHeader;
        protected bool datagramEncryptedConnection;
        private EnetChannel[] channelArray;
        private Queue<int> commandsToRemove;
        private int fragmentLength;
        private int fragmentLengthDatagramEncrypt;
        private int fragmentLengthMtuValue;
        private Queue<NCommand> commandsToResend;
        private Queue<NCommand> CommandQueue;

        internal EnetPeer() { }
        static EnetPeer() { }

        internal override void InitPeerBase() { }
        internal void ApplyRandomizedSequenceNumbers() { }
        internal override bool Connect(string ipport, string appID, object custom = null) { return default; }
        public override void OnConnect() { }
        internal override void Disconnect() { }
        internal override void StopConnection() { }
        internal override void FetchServerTimestamp() { }
        internal override bool DispatchIncomingCommands() { return default; }
        private int GetFragmentLength() { return default; }
        private int CalculateBufferLen() { return default; }
        private int CalculateInitialOffset() { return default; }
        internal override bool SendOutgoingCommands() { return default; }
        private bool AreReliableCommandsInTransit() { return default; }
        internal override bool EnqueueOperation(Dictionary<byte, object> parameters, byte opCode, SendOptions sendParams, EgMessageType messageType = EgMessageType.Operation) { return default; }
        private EnetChannel GetChannel(byte channelNumber) { return default; }
        internal bool CreateAndEnqueueCommand(byte commandType, StreamBuffer payload, byte channelNumber) { return default; }
        internal override StreamBuffer SerializeOperationToMessage(byte opCode, Dictionary<byte, object> parameters, EgMessageType messageType, bool encrypt) { return default; }
        internal int SerializeAckToBuffer() { return default; }
        internal int SerializeToBuffer(Queue<NCommand> commandList) { return default; }
        internal void SendData(byte[] data, int length) { }
        private void SendToSocket(byte[] data, int length) { }
        private void SendDataEncrypted(byte[] data, int length) { }
        internal void QueueSentCommand(NCommand command) { }
        internal void QueueOutgoingReliableCommand(NCommand command) { }
        internal void QueueOutgoingUnreliableCommand(NCommand command) { }
        internal void QueueOutgoingAcknowledgement(NCommand readCommand, int sendTime) { }
        internal override void ReceiveIncomingCommands(byte[] inBuff, int dataLength) { }
        internal bool ExecuteCommand(NCommand command) { return default; }
        internal bool QueueIncomingCommand(NCommand command) { return default; }
        internal NCommand RemoveSentReliableCommand(int ackReceivedReliableSequenceNumber, int ackReceivedChannel, bool isUnsequenced) { return default; }
    }
}
