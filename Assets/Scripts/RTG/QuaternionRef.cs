using System;
using UnityEngine;

namespace RTG
{
    public class QuaternionRef
    {
        private Quaternion _value;

        public Quaternion Value { get => default; set { } }

        public QuaternionRef() { }
        public QuaternionRef(Quaternion quat) { }
    }
}
