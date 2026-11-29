using System;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject;
using MV.WorldObject.MetaData;
using UnityEngine;
using UnityEngine.Events;

namespace UnityEngine.EventSystems
{
    internal interface IEditModeController : IEventSystemHandler
    {
        void DeleteWoid(int woid);
        void DisableEditMode();
        void EnterPlayMode();
        void EnterBuildMode();
        IState GetCurrentState();
    }
}
