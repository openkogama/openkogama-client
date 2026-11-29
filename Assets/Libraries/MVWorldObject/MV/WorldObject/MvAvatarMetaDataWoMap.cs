using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject
{
    public class MvAvatarMetaDataWoMap
    {
        private Dictionary<int, MvAvatarMetaData> avatarWOIDAvatarMetaData;

        public MvAvatarMetaDataWoMap() { }
        public MvAvatarMetaDataWoMap(BytePacker bp) { }

        public bool TryGetValue(int woID, out MvAvatarMetaData avatarMetaData) { avatarMetaData = default; return default; }
        public void Add(int woID, MvAvatarMetaData avatarMetaData) { }
        public void ResetAvatar(int prevAvatarWoID, int newAvatarWoID) { }
        public override string ToString() { return default; }
    }
}
