using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;

namespace ExitGames.Client.Photon
{
    public class OperationResponse
    {
        public byte OperationCode;
        public short ReturnCode;
        public string DebugMessage;
        public Dictionary<byte, object> Parameters;

        public object this[byte parameterCode] { get => default; }

        public OperationResponse() { }

        public override string ToString() { return default; }
        public string ToStringFull() { return default; }
    }
}
