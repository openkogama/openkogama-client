using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PickController : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text woIDText;
    [SerializeField]
    private UnityEngine.UI.Text parentType;
    [SerializeField]
    private UnityEngine.UI.Text woType;
    [SerializeField]
    private PickHelper pickHelperPrefab;
    private UnityAction<int> pickCallback;
    private bool shouldSetText;
    private int pickedWoId;

    public PickController() { }

    public void Initialize(UnityAction<int> onPickCallback, bool setText) { }
    public void SelectionChanged(MVWorldObjectClient wo, MVWorldObjectClient parent) { }
    public void Refresh() { }
    private int FindParentID(Transform t) { return default; }
}
