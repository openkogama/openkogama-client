using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class PickHelper : MonoBehaviour
{
    public UnityAction<MVWorldObjectClient, MVWorldObjectClient> pickCallback;
    [SerializeField]
    private UnityEngine.UI.Text message;

    public PickHelper() { }

    public void Initialize(UnityAction<MVWorldObjectClient, MVWorldObjectClient> onPickCallback, string msg) { }
    private void Update() { }
    private bool MVObjectIsType(Transform t, System.Type type, out int woId) { woId = default; return default; }
}
