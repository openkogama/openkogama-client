using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace ExitGames.Client.Photon
{
    public enum DeliveryMode
    {
        Unreliable = 0,
        Reliable = 1,
        UnreliableUnsequenced = 2,
        ReliableUnsequenced = 3
    }
}
