using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.MetaData
{
    public class UserProfileData
    {
        public bool IsAdmin;
        public string UserName;
        public int Gold;
        public bool IsTourist;
        public bool IsUnderAge;
        public SubscriptionData SubscriptionData;

        public UserProfileData() { }

        public static UserProfileData CreateRegisteredProfileData(bool admin, string username, int gold, System.DateTime? age) { return default; }
        private static bool CheckUnderAge(bool admin, System.DateTime? age) { return default; }

        public static UserProfileData GetTouristProfileData(string userName)
        {
            UserProfileData userProfileData = new UserProfileData();
            userProfileData.IsAdmin = false;
            userProfileData.UserName = userName;
            userProfileData.Gold = 0;
            userProfileData.SubscriptionData = SubscriptionData.GetTouristProfileData();
            return userProfileData;
        }
    }
}
