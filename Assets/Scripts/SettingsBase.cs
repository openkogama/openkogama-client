using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SettingsBase : MonoBehaviour
{
    public const string InfinitySign = "\u221E";
    [SerializeField]
    private UnityEngine.UI.Text headerText;
    private int woID;
    private Dictionary<object, object> result = new Dictionary<object, object>();

    public SettingsBase() { }

    public void Initialize(int woID, GameObject root, MVWorldObjectDocumentationType documentationType)
    {
        this.woID = woID;
        headerText.text = InventoryItem.localItemDescriptionOverride[documentationType].Name;
        InitializeHierarchy(woID, root);
    }

    public void Initialize(int woID, GameObject root, string header)
    {
        this.woID = woID;
        headerText.text = header;
        InitializeHierarchy(woID, root);
    }

    private void InitializeHierarchy(int woID, GameObject root)
    {
        UIGroupFlags GroupFlags = UIGroupFlags.GameObjectUISubMenu;
        UIPushOption PushOptions = UIPushOption.HideAll | UIPushOption.InvisibleBlocker | UIPushOption.SuppressInput;
        ExecuteEvents.ExecuteHierarchy(root, null, (IUIStack handler, BaseEventData data) =>
        {
            handler.PopGroups(GroupFlags);
        });
        ExecuteEvents.ExecuteHierarchy(root, null, (IUIStack handler, BaseEventData data) =>
        {
            handler.Push(gameObject, PushOptions, OnPop, GroupFlags);
        });
    }

    private void OnPop()
    {
        if (woID != -1)
        {
            MVWorldObjectClient worldObjectClient = MVGameControllerBase.WOCM.GetWorldObjectClient(woID);
            if (worldObjectClient != null && result.Count != 0)
            {
                MVGameControllerBase.OperationRequests.UpdateWorldObjectDataPartial(woID, result);
            }
        }
    }

    public void RemoveData(string key)
    {
        result.Remove(key);
    }

    public void OnSettingChanged(string key, object value)
    {
        if (woID == -1 || string.IsNullOrEmpty(key))
        {
            return;
        }
        MVWorldObjectClient worldObjectClient = MVGameControllerBase.WOCM.GetWorldObjectClient(woID);
        if (worldObjectClient != null)
        {
            WorldObjectDataValidator.Validate(worldObjectClient, key, value);
            if (!result.ContainsKey(key))
            {
                result.Add(key, value);
            }
            else
            {
                result[key] = value;
            }
            worldObjectClient.PartialUpdateWOData(new Dictionary<object, object> { { key, value } });
        }
    }

    private void Update()
    {
        if (woID != -1 && MVGameControllerBase.WOCM.GetWorldObjectClient(woID) == null)
        {
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack handler, BaseEventData data) =>
            {
                handler.Pop();
            });
        }
    }
}
