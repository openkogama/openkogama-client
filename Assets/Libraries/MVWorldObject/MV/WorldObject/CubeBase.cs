using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using UnityEngine;

namespace MV.WorldObject
{
    public class CubeBase
    {
        protected byte unIndentedSides;
        protected static byte[] identityByteCorners;
        protected byte[] byteCorners;
        protected byte[] faceMaterials;
        private static readonly FaceFlags[] faceFlagsArray;

        public byte[] ByteCorners { get => default; }
        public byte[] FaceMaterials { get => default; }
        public static byte[] IdentityByteCorners { get => default; }
        public static Vector3[] IdentityCorners { get => default; }
        public Vector3[] Corners { get => default; set { } }
        public static FaceFlags[] FaceFlagsArray { get => default; }
        public byte UnIndentedSides { get => default; set { } }

        public CubeBase(byte[] byteCorners, byte[] faceMaterials) { }
        public CubeBase(BytePacker bp, byte byteFlags) { }
        public CubeBase(byte material) { }
        static CubeBase() { }

        public static void GetCorners(CubeBase cube, ref Vector3[] corners) { }
        public static byte GetMaterial(CubeBase cube, Face face) { return default; }
        public override bool Equals(object obj) { return default; }
        public bool Equals(CubeBase cube) { return default; }
        public static bool operator ==(CubeBase a, CubeBase b) { return default; }
        public static bool operator !=(CubeBase a, CubeBase b) { return default; }
        public override int GetHashCode() { return default; }
        public static void SetCubeFlags(CubeBase cube) { }
        public static Face FaceFlagToFace(FaceFlags faceFlag) { return default; }
        public static FaceFlags FaceToFaceFlag(Face face) { return default; }
        public static void GetFace(ref Vector3[] corners, ref Vector3[] faceVertices, Face face) { }
    }
}
