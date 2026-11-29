using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Versioning;

namespace MV.WorldObject
{
    [Serializable]
    public class EndOfStreamException : Exception
    {
        public EndOfStreamException() { }
        public EndOfStreamException(string message) { }
        protected EndOfStreamException(SerializationInfo info, StreamingContext context) { }
    }
}
