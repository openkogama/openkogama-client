using System;

namespace RTG
{
    public class Priority
    {
        private int _priority;

        public int Value
        {
            get
            {
                return _priority;
            }
            set
            {
                _priority = value;
            }
        }

        public static int Lowest => int.MaxValue;
        public static int Highest => int.MinValue;

        public Priority() { }

        public void MakeLowest()
        {
            _priority = int.MaxValue;
        }

        public void MakeHighest()
        {
            _priority = int.MinValue;
        }

        public void MakeLowerThan(Priority priority) { }
        public void MakeHigherThan(Priority priority) { }
        public override int GetHashCode() { return default; }
        public override bool Equals(object obj) { return default; }
        public int CompareTo(Priority other) { return default; }
        public static bool operator ==(Priority firstPriority, Priority secondPriority) { return default; }
        public static bool operator !=(Priority firstPriority, Priority secondPriority) { return default; }
        public static bool operator >(Priority firstPriority, Priority secondPriority) { return default; }
        public static bool operator >=(Priority firstPriority, Priority secondPriority) { return default; }
        public static bool operator <(Priority firstPriority, Priority secondPriority) { return default; }
        public static bool operator <=(Priority firstPriority, Priority secondPriority) { return default; }
    }
}
