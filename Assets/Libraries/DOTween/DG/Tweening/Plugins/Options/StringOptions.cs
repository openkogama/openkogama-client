using System;
using System.Reflection;
using System.Runtime.InteropServices;
using DG.Tweening;

namespace DG.Tweening.Plugins.Options
{
    public struct StringOptions : IPlugOptions
    {
        public bool richTextEnabled;
        public ScrambleMode scrambleMode;
        public char[] scrambledChars;
        internal int startValueStrippedLength;
        internal int changeValueStrippedLength;

        public void Reset() { }
    }
}
