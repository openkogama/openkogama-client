using System;
using System.Collections.Generic;

public class MVGameModeChangeNotifier : IUpdatecontrollerSubscriberUpdate
{
    private UpdateCondition _currentState;
    private readonly List<IGameStateControllerSubscriber> UpdateList;

    public MVGameModeChangeNotifier() { }

    public void AddUpdateObject(IGameStateControllerSubscriber obj) { }
    public void RemoveObject(IGameStateControllerSubscriber obj) { }
    public void UpdateControllerFixedUpdate() { }
    public void UpdateControllerUpdate() { }
    private UpdateCondition GetPresentState() { return default; }
}
