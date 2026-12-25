using System.Collections.Generic;
using System;
using System.Text;

namespace UGUI.Portal.Scripts
{
    public class DefaultGameImages : IEquatable<UGUI.Portal.Scripts.DefaultGameImages>
    {
        public readonly string small = "placeholder/game_small_180x100.jpg";
        public readonly string medium = "placeholder/game_medium_350x194.jpg";
        public readonly string large = "placeholder/game_large_600x240.jpg";

        protected virtual System.Type EqualityContract => typeof(DefaultGameImages);

        protected DefaultGameImages(DefaultGameImages original)
        {
            small = original.small;
            medium = original.medium;
            large = original.large;
        }

        public DefaultGameImages() { }

        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("DefaultGameImages");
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
            builder.Append("small = ");
            builder.Append(small);
            builder.Append(", medium = ");
            builder.Append(medium);
            builder.Append(", large = ");
            builder.Append(large);
            return true;
        }

        public static bool operator !=(DefaultGameImages left, DefaultGameImages right)
        {
            return !(left == right);
        }

        public static bool operator ==(DefaultGameImages left, DefaultGameImages right)
        {
            return (object)left == right || ((object)left != null && left.Equals(right));
        }

        public override int GetHashCode()
        {
            return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(small)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(medium)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(large);
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as DefaultGameImages);
        }

        public virtual bool Equals(DefaultGameImages other)
        {
            return (object)this == other || ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(small, other.small) && EqualityComparer<string>.Default.Equals(medium, other.medium) && EqualityComparer<string>.Default.Equals(large, other.large));
        }

        public virtual DefaultGameImages _Clone__()
        {
            return new DefaultGameImages(this);
        }
    }
}
