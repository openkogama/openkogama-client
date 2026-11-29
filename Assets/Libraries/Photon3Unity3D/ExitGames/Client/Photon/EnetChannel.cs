using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;

namespace ExitGames.Client.Photon
{
    internal class EnetChannel
    {
        internal byte ChannelNumber;
        internal Dictionary<int, NCommand> incomingReliableCommandsList;
        internal Dictionary<int, NCommand> incomingUnreliableCommandsList;
        internal Queue<NCommand> incomingUnsequencedCommandsList;
        internal Dictionary<int, NCommand> incomingUnsequencedFragments;
        internal Queue<NCommand> outgoingReliableCommandsList;
        internal Queue<NCommand> outgoingUnreliableCommandsList;
        internal int incomingReliableSequenceNumber;
        internal int incomingUnreliableSequenceNumber;
        internal int outgoingReliableSequenceNumber;
        internal int outgoingUnreliableSequenceNumber;
        internal int outgoingReliableUnsequencedNumber;
        private int reliableUnsequencedNumbersCompletelyReceived;
        private HashSet<int> reliableUnsequencedNumbersReceived;

        public EnetChannel(byte channelNumber, int commandBufferSize) { }

        public bool ContainsUnreliableSequenceNumber(int unreliableSequenceNumber) { return default; }
        public bool ContainsReliableSequenceNumber(int reliableSequenceNumber) { return default; }
        public NCommand FetchReliableSequenceNumber(int reliableSequenceNumber) { return default; }
        public bool TryGetFragment(int reliableSequenceNumber, bool isSequenced, out NCommand fragment) { fragment = default; return default; }
        public void RemoveFragment(int reliableSequenceNumber, bool isSequenced) { }
        public void clearAll() { }
        public bool QueueIncomingReliableUnsequenced(NCommand command) { return default; }
    }
}
