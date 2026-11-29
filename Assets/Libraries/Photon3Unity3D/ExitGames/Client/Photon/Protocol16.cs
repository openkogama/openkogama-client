using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;

namespace ExitGames.Client.Photon
{
    public class Protocol16 : IProtocol
    {
        private readonly byte[] versionBytes;
        private readonly byte[] memShort;
        private readonly long[] memLongBlock;
        private readonly byte[] memLongBlockBytes;
        private static readonly float[] memFloatBlock;
        private static readonly byte[] memFloatBlockBytes;
        private readonly double[] memDoubleBlock;
        private readonly byte[] memDoubleBlockBytes;
        private readonly byte[] memInteger;
        private readonly byte[] memLong;
        private readonly byte[] memFloat;
        private readonly byte[] memDouble;
        private byte[] memString;

        public override string ProtocolType { get => default; }
        public override byte[] VersionBytes { get => default; }

        public enum GpType : byte
        {
            Unknown = 0,
            Null = 42,
            Dictionary = 68,
            StringArray = 97,
            Byte = 98,
            Custom = 99,
            Double = 100,
            EventData = 101,
            Float = 102,
            Hashtable = 104,
            Integer = 105,
            Short = 107,
            Long = 108,
            IntegerArray = 110,
            Boolean = 111,
            OperationResponse = 112,
            OperationRequest = 113,
            String = 115,
            ByteArray = 120,
            Array = 121,
            ObjectArray = 122
        }

        public Protocol16() { }
        static Protocol16() { }

        private bool SerializeCustom(StreamBuffer dout, object serObject) { return default; }
        private object DeserializeCustom(StreamBuffer din, byte customTypeCode) { return default; }
        private System.Type GetTypeOfCode(byte typeCode) { return default; }
        private GpType GetCodeOfType(System.Type type) { return default; }
        private Array CreateArrayByType(byte arrayType, short length) { return default; }
        private void SerializeOperationRequest(StreamBuffer stream, OperationRequest serObject, bool setType) { }
        public override void SerializeOperationRequest(StreamBuffer stream, byte operationCode, Dictionary<byte, object> parameters, bool setType) { }
        public override OperationRequest DeserializeOperationRequest(StreamBuffer din) { return default; }
        public override void SerializeOperationResponse(StreamBuffer stream, OperationResponse serObject, bool setType) { }
        public override OperationResponse DeserializeOperationResponse(StreamBuffer stream) { return default; }
        public override void SerializeEventData(StreamBuffer stream, EventData serObject, bool setType) { }
        public override EventData DeserializeEventData(StreamBuffer din, EventData target = null) { return default; }
        private void SerializeParameterTable(StreamBuffer stream, Dictionary<byte, object> parameters) { }
        private Dictionary<byte, object> DeserializeParameterTable(StreamBuffer stream, Dictionary<byte, object> target = null) { return default; }
        public override void Serialize(StreamBuffer dout, object serObject, bool setType) { }
        private void SerializeByte(StreamBuffer dout, byte serObject, bool setType) { }
        private void SerializeBoolean(StreamBuffer dout, bool serObject, bool setType) { }
        public override void SerializeShort(StreamBuffer dout, short serObject, bool setType) { }
        private void SerializeInteger(StreamBuffer dout, int serObject, bool setType) { }
        private void SerializeLong(StreamBuffer dout, long serObject, bool setType) { }
        private void SerializeFloat(StreamBuffer dout, float serObject, bool setType) { }
        private void SerializeDouble(StreamBuffer dout, double serObject, bool setType) { }
        public override void SerializeString(StreamBuffer dout, string serObject, bool setType) { }
        private void SerializeArray(StreamBuffer dout, Array serObject, bool setType) { }
        private void SerializeByteArray(StreamBuffer dout, byte[] serObject, bool setType) { }
        private void SerializeByteArraySegment(StreamBuffer dout, byte[] serObject, int offset, int count, bool setType) { }
        private void SerializeIntArrayOptimized(StreamBuffer inWriter, int[] serObject, bool setType) { }
        private void SerializeObjectArray(StreamBuffer dout, IList objects, bool setType) { }
        private void SerializeHashTable(StreamBuffer dout, Hashtable serObject, bool setType) { }
        private void SerializeDictionary(StreamBuffer dout, IDictionary serObject, bool setType) { }
        private void SerializeDictionaryHeader(StreamBuffer writer, System.Type dictType) { }
        private void SerializeDictionaryHeader(StreamBuffer writer, object dict, out bool setKeyType, out bool setValueType) { setKeyType = default; setValueType = default; }
        private void SerializeDictionaryElements(StreamBuffer writer, object dict, bool setKeyType, bool setValueType) { }
        public override object Deserialize(StreamBuffer din, byte type) { return default; }
        public override byte DeserializeByte(StreamBuffer din) { return default; }
        private bool DeserializeBoolean(StreamBuffer din) { return default; }
        public override short DeserializeShort(StreamBuffer din) { return default; }
        private int DeserializeInteger(StreamBuffer din) { return default; }
        private long DeserializeLong(StreamBuffer din) { return default; }
        private float DeserializeFloat(StreamBuffer din) { return default; }
        private double DeserializeDouble(StreamBuffer din) { return default; }
        private string DeserializeString(StreamBuffer din) { return default; }
        private Array DeserializeArray(StreamBuffer din) { return default; }
        private byte[] DeserializeByteArray(StreamBuffer din, int size = -1) { return default; }
        private int[] DeserializeIntArray(StreamBuffer din, int size = -1) { return default; }
        private string[] DeserializeStringArray(StreamBuffer din) { return default; }
        private object[] DeserializeObjectArray(StreamBuffer din) { return default; }
        private Hashtable DeserializeHashTable(StreamBuffer din) { return default; }
        private IDictionary DeserializeDictionary(StreamBuffer din) { return default; }
        private bool DeserializeDictionaryArray(StreamBuffer din, short size, out Array arrayResult) { arrayResult = default; return default; }
        private System.Type DeserializeDictionaryType(StreamBuffer reader, out byte keyTypeCode, out byte valTypeCode) { keyTypeCode = default; valTypeCode = default; return default; }
    }
}
