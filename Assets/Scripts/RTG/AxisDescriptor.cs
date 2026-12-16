using System;

namespace RTG
{
    public class AxisDescriptor
    {
        private AxisSign _sign;
        private int _index;

        public AxisSign Sign => _sign;
        public int Index => _index;
        public bool IsPositive { get => default; }
        public bool IsNegative { get => default; }

        public AxisDescriptor(int axisIndex, AxisSign axisSign)
        {
            _index = axisIndex;
            _sign = axisSign;
        }

        public AxisDescriptor(int axisIndex, bool isNegative)
        {
            _index = axisIndex;
            _sign = isNegative ? AxisSign.Negative : AxisSign.Positive;
        }

        public BoxFace GetAssociatedBoxFace() { return default; }
    }
}
