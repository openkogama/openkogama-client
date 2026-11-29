using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.AntiCheat
{
    public class FileData
    {
        public List<byte> name;
        public uint crc;

        public FileData(byte[] name, uint crc) { }

        public string NameAsString() { return default; }
        public override bool Equals(object obj) { return default; }
        public override int GetHashCode() { return default; }
        public override string ToString() { return default; }
    }
}
