using System.Collections.Generic;
using System;
using System.Text;

namespace UGUI.Portal.Scripts
{
    public class DefaultImages : IEquatable<UGUI.Portal.Scripts.DefaultImages>
    {
        public readonly DefaultGameImages defaultGameImages = new DefaultGameImages();

        protected virtual System.Type EqualityContract => typeof(DefaultImages);

        protected DefaultImages(DefaultImages original)
        {
            defaultGameImages = original.defaultGameImages;
        }

        public DefaultImages() { }

        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("DefaultImages");
            stringBuilder.Append(" { ");
            if (PrintMembers(stringBuilder))
            {
                stringBuilder.Append(' ');
            }
            stringBuilder.Append('}');
            return stringBuilder.ToString();
        }

        protected virtual bool PrintMembers(StringBuilder builder)
        {
            builder.Append("defaultGameImages = ");
            builder.Append((object)defaultGameImages);
            return true;
        }

        public static bool operator !=(DefaultImages left, DefaultImages right)
        {
            return !(left == right);
        }

        public static bool operator ==(DefaultImages left, DefaultImages right)
        {
            return (object)left == right || ((object)left != null && left.Equals(right));
        }

        public override int GetHashCode()
        {
            return EqualityComparer<System.Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<DefaultGameImages>.Default.GetHashCode(defaultGameImages);
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as DefaultImages);
        }

        public virtual bool Equals(DefaultImages other)
        {
            return (object)this == other || ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<DefaultGameImages>.Default.Equals(defaultGameImages, other.defaultGameImages));
        }

        public virtual DefaultImages _Clone__()
        {
            return new DefaultImages(this);
        }
    }
}
