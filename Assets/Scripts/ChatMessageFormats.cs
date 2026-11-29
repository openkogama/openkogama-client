using System;

public class ChatMessageFormats
{
    public const string AdminMessageFormat = "<color=#{0}>{1}</color>";
    public const string ChatMessageFromFriend = "<color=#{0}>[{1}]: </color><color=#{2}>{3}</color>";
    public const string ChatMessageFromFriendAndroid = "<color=#{0}><b>[{1}]: </b></color><color=#{2}>{3}</color>";
    public const string ChatMessageFormat = "<color=#{0}>[{1}]: </color><color=#{2}>{3}</color>";
    public const string TeamMessageFormat = "<color=#{0}>[{1}] </color><color=#{2}>{3}: </color><color=#{4}>{5}</color>";
    public const string SayMessageFormat = "<color=#{0}>[{1}] </color><color=#{2}>{3}: </color><color=#{4}>{5}</color>";
    public const string WarningMessageFormat = "<color=#{0}>{1}</color>";

    public ChatMessageFormats() { }
}
