using System;
using System.Text;

namespace UGUI.Portal.Scripts
{
    public class DefaultGameImages : IEquatable<UGUI.Portal.Scripts.DefaultGameImages>
    {
        public readonly string small;
        public readonly string medium;
        public readonly string large;

        protected virtual System.Type EqualityContract { get; }

        protected DefaultGameImages(DefaultGameImages original) { }
        public DefaultGameImages() { }

        public override string ToString() { return default; }
        protected virtual bool PrintMembers(StringBuilder builder) { return default; }
        public static bool operator !=(DefaultGameImages left, DefaultGameImages right) { return default; }
        public static bool operator ==(DefaultGameImages left, DefaultGameImages right) { return default; }
        public override int GetHashCode() { return default; }
        public override bool Equals(object obj) { return default; }
        public virtual bool Equals(DefaultGameImages other) { return default; }
        public virtual DefaultGameImages _Clone__() { return default; }
    }
}
