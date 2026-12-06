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

        public static UserProfileData CreateRegisteredProfileData(bool admin, string username, int gold, System.DateTime? age)
        {
            bool isUnderAge = CheckUnderAge(admin, age);
            UserProfileData userProfileData = new UserProfileData();
            userProfileData.IsAdmin = admin;
            userProfileData.UserName = username;
            userProfileData.Gold = gold;
            userProfileData.IsUnderAge = isUnderAge;
            userProfileData.IsTourist = false;
            return userProfileData;
        }

        private static bool CheckUnderAge(bool admin, System.DateTime? age)
        {
            if (!admin && age.HasValue)
            {
                DateTime dateTime = new DateTime(age.Value.Year, age.Value.Month, 1).AddMonths(1);
                return DateTime.Today.AddYears(-13) < dateTime;
            }
            return false;
        }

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
