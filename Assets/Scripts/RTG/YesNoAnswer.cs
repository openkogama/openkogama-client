using System;

namespace RTG
{
    public class YesNoAnswer
    {
        private bool _hasYes;
        private bool _hasNo;

        public bool HasYes { get => default; }
        public bool HasNo { get => default; }
        public bool HasOnlyYes { get => default; }

        public YesNoAnswer() { }

        public void Yes() { }
        public void No() { }
    }
}
