using System;

[Flags]
public enum ShowUseOption
{
    Normal = 0,
    UsingGameCoins = 1,
    GameCoinsEnough = 2,
    GameCoinsInsufficient = 4,
    UsingLevels = 8,
    LevelEnough = 16,
    LevelInsufficient = 32,
    UsingStars = 64,
    StarsEnough = 128,
    StarsInsufficient = 256,
    UsingTeam = 512,
    TeamAllowed = 1024,
    TeamRestricted = 2048,
    UsingGameRank = 4096,
    GameRankEnough = 8192,
    GameRankInsufficient = 16384,
    RewardedAdPossible = 32768
}
