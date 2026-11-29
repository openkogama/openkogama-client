using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace ExitGames.Client.Photon
{
    internal class CustomType
    {
        public readonly byte Code;
        public readonly System.Type Type;
        public readonly SerializeMethod SerializeFunction;
        public readonly DeserializeMethod DeserializeFunction;
        public readonly SerializeStreamMethod SerializeStreamFunction;
        public readonly DeserializeStreamMethod DeserializeStreamFunction;
    }
}
