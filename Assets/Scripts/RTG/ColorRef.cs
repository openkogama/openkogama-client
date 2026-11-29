using System;
using UnityEngine;

namespace RTG
{
    public class ColorRef
    {
        private Color _value;

        public Color Value { get => default; set { } }

        public ColorRef() { }
        public ColorRef(Color color) { }
    }
}
