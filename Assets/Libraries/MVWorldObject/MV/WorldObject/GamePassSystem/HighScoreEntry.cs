using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.GamePassSystem
{
    public class HighScoreEntry
    {
        public int profileID;
        public string username;
        public int gamePoints;
        public bool isSubscriber;

        public HighScoreEntry() { }
        public HighScoreEntry(int profileID, string username, int gamePoints, bool isSubscriber) { }

        public override string ToString() { return default; }
    }
}
