using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using UnityEngine;

namespace MV.WorldObject
{
    public static class CubeDataPacker
    {
        private static Vector3[] bytePositionLookUpTable;
        private static Dictionary<Vector3, byte> positionByteLookUpTable;
        private static readonly byte[] IdentityByteCorners;
        private static int rowMaxLength;

        static CubeDataPacker() { }

        public static byte Vector3ToByte(Vector3 corner) { return default; }
        public static byte[] CornersToByteArray(Vector3[] corners) { return default; }
        public static Vector3 ByteToVector3(byte key) { return default; }
        public static void ByteToVector3(ref byte key, ref Vector3 vector) { }
        public static Vector3[] ByteArrayToCorners(byte[] byteArray) { return default; }
        public static void ByteArrayToCorners(ref byte[] byteArray, ref Vector3[] corners) { }
        public static void WriteCompressedCube(BytePacker bp, short x, short y, short z, byte[] byteCorners, byte[] materials) { }
        private static void GetCompressionFlags(ref byte compressionFlags, byte[] byteCorners, byte[] materials) { }
        public static void WriteCompressedCubeData(BytePacker bp, byte[] byteCorners, byte[] materials) { }
        public static void ReadCompressedCube(byte cubeFlags, BytePacker bp, ref byte[] byteCorners, ref byte[] materials) { }
        public static int GetCubesInRow(byte cubeFlags) { return default; }
    }
}
