using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.Common
{
    public enum MVPurchaseReturnCode
    {
        Success = 0,
        InsufficientFunds = 1,
        AlreadyPurchased = 2,
        ProductSubtypeNotSold = 3,
        Failed = 4,
        TimeBasedAvailabilityExpired = 5,
        InsufficientLevel = 6
    }
}
