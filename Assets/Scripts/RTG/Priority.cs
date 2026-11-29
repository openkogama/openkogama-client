using System;

namespace RTG
{
    public class Priority
    {
        private int _priority;

        public int Value { get => default; set { } }
        public static int Lowest { get => default; }
        public static int Highest { get => default; }

        public Priority() { }

        public void MakeLowest() { }
        public void MakeHighest() { }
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
