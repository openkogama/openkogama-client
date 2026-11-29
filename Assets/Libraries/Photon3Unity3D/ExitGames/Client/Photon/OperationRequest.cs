using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;

namespace ExitGames.Client.Photon
{
    public class OperationRequest
    {
        public byte OperationCode;
        public Dictionary<byte, object> Parameters;

        public OperationRequest() { }
    }
}
