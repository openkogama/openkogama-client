using System;
using UnityEngine.Events;
using UnityEngine.EventSystems;

internal interface IHandleCubeModelEdit : IEventSystemHandler
{
    void Open(UnityAction closeCallback);
    void Close();
}
