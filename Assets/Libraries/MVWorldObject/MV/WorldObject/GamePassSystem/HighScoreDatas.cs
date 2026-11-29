using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.GamePassSystem
{
    public class HighScoreDatas
    {
        public List<HighScoreEntry> highScores;
        public int topRank;

        public HighScoreDatas() { }
        public HighScoreDatas(int topRank, List<HighScoreEntry> highScores) { }

        public override string ToString() { return default; }
    }
}
