using System;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject;
using MV.WorldObject.MetaData;
using UnityEngine;
using UnityEngine.Events;

namespace UnityEngine.EventSystems
{
    [Flags]
    public enum ActiveEditStateUI
    {
        None = 0,
        CubeModelTools = 1,
        AvatarManagement = 2,
        Third = 4,
        Fourth = 8,
    }
}
