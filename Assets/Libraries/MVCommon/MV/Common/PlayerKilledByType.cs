using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.Common
{
    public enum PlayerKilledByType : byte
    {
        None = 0,
        CenterGun = 1,
        BazookaGun = 2,
        RailGun = 3,
        Suicide = 4,
        Impact = 5,
        Environmental = 6,
        MeleeWeapon = 7,
        Explosive = 8,
        Fire = 9,
        FallOffWorld = 10,
        Mutant = 11,
        Shotgun = 12,
        FlameThrower = 13,
        Crushed = 14,
        Ghost = 15,
        AdvancedGhost = 16,
        SixShooter = 17,
        DoubleSixShooter = 18,
        ThrowingStar = 19,
        MultiThrowingStar = 20,
        SlapGun = 21,
        RayHealGun = 22,
        CustomGun = 23
    }
}
