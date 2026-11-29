using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace ExitGames.Client.Photon
{
    public class StreamBuffer
    {
        private const int DefaultInitialSize = 0;
        private int pos;
        private int len;
        private byte[] buf;

        public int Length { get => default; }
        public int Position { get => default; set { } }

        public StreamBuffer(int size = 0) { }
        public StreamBuffer(byte[] buf) { }

        public byte[] ToArray() { return default; }
        public byte[] ToArrayFromPos() { return default; }
        public void Compact() { }
        public byte[] GetBuffer() { return default; }
        public byte[] GetBufferAndAdvance(int length, out int offset) { offset = default; return default; }
        public long Seek(long offset, SeekOrigin origin) { return default; }
        public void SetLength(long value) { }
        public void SetCapacityMinimum(int neededSize) { }
        public int Read(byte[] buffer, int offset, int count) { return default; }
        public void Write(byte[] buffer, int srcOffset, int count) { }
        public byte ReadByte() { return default; }
        public void WriteByte(byte value) { }
        public void WriteBytes(byte v0, byte v1) { }
        private bool CheckSize(int size) { return default; }
    }
}
