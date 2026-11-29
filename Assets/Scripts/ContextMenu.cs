using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class ContextMenu : MonoBehaviour
{
    private const float Padding = 10f;
    private bool linkMenu;
    private Vector3 worldPosition;
    private int woID;
    [SerializeField]
    private ContextMenuButton contextMenuButtonPrefab;
    [SerializeField]
    private ContextMenuButton contextMenuLockedButtonPrefab;
    [SerializeField]
    private RectTransform rectTransform;

    public ContextMenu() { }

    public void Initialize(int woID, Vector3 worldPosition) { }
    public void InitializeLink(int linkID, Vector3 worldPosition) { }
    private void PopWoDestroyed(object obj, WorldObjectDestroyedEventArgs args) { }
    public void Pop() { }
    public void AddButton(string buttonText, UnityAction onClickCallback) { }
    public void AddLockedButton(string buttonText) { }
    private void Update() { }
    private void SetToScreenPoint() { }
    private void LateUpdate() { }
    private void OnDestroy() { }
}
