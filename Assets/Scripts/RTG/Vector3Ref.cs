using System;
using UnityEngine;

namespace RTG
{
    public class Vector3Ref
    {
        private Vector3 _value;

        public Vector3 Value { get => default; set { } }

        public Vector3Ref() { }
        public Vector3Ref(Vector3 vec) { }
    }
}
