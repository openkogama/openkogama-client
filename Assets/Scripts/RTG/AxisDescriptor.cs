using System;

namespace RTG
{
    public class AxisDescriptor
    {
        private AxisSign _sign;
        private int _index;

        public AxisSign Sign { get => default; }
        public int Index { get => default; }
        public bool IsPositive { get => default; }
        public bool IsNegative { get => default; }

        public AxisDescriptor(int axisIndex, AxisSign axisSign) { }
        public AxisDescriptor(int axisIndex, bool isNegative) { }

        public BoxFace GetAssociatedBoxFace() { return default; }
    }
}
