using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject.Subscription;

namespace MV.WorldObject.Subscription.SubscriptionRules
{
    public class GameCoinBooster : SubscriptionRule
    {
        public int GameCoinBoost { get; private set; }

        public GameCoinBooster(int gameCoinBoost)
        {
            GameCoinBoost = gameCoinBoost;
        }

        public int GetBoostedGameCoins(int gameCoins)
        {
            return gameCoins + gameCoins * (int)((float)GameCoinBoost / 100f);
        }
    }
}
