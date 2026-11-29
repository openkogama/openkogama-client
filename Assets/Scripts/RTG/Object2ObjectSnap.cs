using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public static class Object2ObjectSnap
    {
        private static List<GameObject> _nearbyObjectBuffer;
        private static Config _defaultConfig;

        public static int MaxSourceObjects { get => default; }
        public static Config DefaultConfig { get => default; }

        [Flags]
        public enum Prefs
        {
            None = 0,
            TryMatchArea = 1,
            All = 1
        }

        public enum SnapFailReson
        {
            None = 0,
            MaxObjectsExceeded = 1,
            InvalidSourceObjects = 2,
            NoDestinationFound = 3
        }

        public struct SnapResult
        {
            private bool _success;
            private Vector3 _snapPivot;
            private Vector3 _snapDestination;
            private float _snapDistance;
            private SnapFailReson _failReason;

            public bool Success { get => default; }
            public Vector3 SnapPivot { get => default; }
            public Vector3 SnapDestination { get => default; }
            public float SnapDistance { get => default; }
            public SnapFailReson FailReason { get => default; }

            public SnapResult(SnapFailReson failReson) : this() { }
            public SnapResult(Vector3 snapPivot, Vector3 snapDestination, float snapDistance) : this() { }
        }

        public struct Config
        {
            private float _areaMatchEps;
            public List<GameObject> IgnoreDestObjects;
            public int DestinationLayers;
            public float SnapRadius;
            public Prefs Prefs;

            public float AreaMatchEps { get => default; set { } }
        }

        private struct SnapSortData
        {
            public GameObject SrcObject;
            public GameObject DestObject;
            public BoxFace SrcSnapFace;
            public BoxFace DestSnapFace;
            public bool FaceAreasMatch;
            public float FaceAreaDiff;
            public Vector3 SnapPivot;
            public Vector3 SnapDest;
            public float SnapDistance;
        }

        static Object2ObjectSnap() { }

        public static SnapResult Snap(List<GameObject> roots, Config snapConfig) { return default; }
        public static SnapResult Snap(GameObject root, Config snapConfig) { return default; }
        public static SnapResult CalculateSnapResult(GameObject root, Config snapConfig) { return default; }
    }
}
