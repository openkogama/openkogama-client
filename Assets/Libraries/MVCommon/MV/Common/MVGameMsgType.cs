using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.Common
{
    public enum MVGameMsgType
    {
        AvatarKilled = 0,
        UserJoined = 1,
        UserLeft = 2,
        AdminMsg = 3,
        CollectiblePickedUp = 4,
        AchievementUnlocked = 5,
        CheckpointReached = 6,
        Chat = 7,
        TeamChat = 8,
        SayChat = 9,
        JoinFlowStatus = 10,
        Warning = 11
    }
}
