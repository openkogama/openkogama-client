using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class EnterCubeModelTutorial : MonoBehaviour
{
    public EnterCubeModelTutorial() { }

    public void OnClick()
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IEditStateCommands x, BaseEventData y) =>
        {
            x.SetState(EditorEvent.ESEnterCubeTutorial);
        });
    }
}
