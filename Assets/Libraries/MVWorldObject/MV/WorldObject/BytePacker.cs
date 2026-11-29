using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject
{
    public class BytePacker
    {
        private const int MaxCapacity = 2147483647;
        private const int DefaultCapacity = 32;
        private List<byte> _buffer;
        private int _position;

        public int Length { get => default; }
        public int Position { get => default; set { } }

        public BytePacker() { }
        public BytePacker(byte[] buffer) { }

        internal int Read7BitEncodedInt() { return default; }
        public byte[] ToArray() { return default; }
        public void Write(byte value) { }
        public void Write(byte[] buffer) { }
        public void Write(byte[] buffer, int index, int count) { }
        public void Write(ushort value) { }
        public void Write(short value) { }
        public void Write(uint value) { }
        public void Write(int value) { }
        public void Write(float value) { }
        public byte ReadByte() { return default; }
        public byte[] ReadBytes(int count) { return default; }
        public bool ReadBoolean() { return default; }
        public ushort ReadUInt16() { return default; }
        public short ReadInt16() { return default; }
        public int ReadInt32() { return default; }
        public ulong ReadUInt64() { return default; }
        public long ReadInt64() { return default; }
        public float ReadSingle() { return default; }
        public string ReadString() { return default; }
    }
}
