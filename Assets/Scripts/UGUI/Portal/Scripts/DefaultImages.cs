using System;
using System.Text;

namespace UGUI.Portal.Scripts
{
    public class DefaultImages : IEquatable<UGUI.Portal.Scripts.DefaultImages>
    {
        public readonly DefaultGameImages defaultGameImages = new DefaultGameImages();

        protected virtual System.Type EqualityContract { get; }

        protected DefaultImages(DefaultImages original) { }
        public DefaultImages() { }

        public override string ToString() { return default; }
        protected virtual bool PrintMembers(StringBuilder builder) { return default; }
        public static bool operator !=(DefaultImages left, DefaultImages right) { return default; }
        public static bool operator ==(DefaultImages left, DefaultImages right) { return default; }
        public override int GetHashCode() { return default; }
        public override bool Equals(object obj) { return default; }
        public virtual bool Equals(DefaultImages other) { return default; }
        public virtual DefaultImages _Clone__() { return default; }
    }
}
