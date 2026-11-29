using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;

namespace ExitGames.Client.Photon
{
    public class EventData
    {
        public byte Code;
        public Dictionary<byte, object> Parameters;
        public byte SenderKey;
        private int sender;
        public byte CustomDataKey;
        private object customData;

        public object this[byte key] { get => default; }
        public int Sender { get => default; }

        public EventData() { }

        internal void Reset() { }
        public override string ToString() { return default; }
    }
}
