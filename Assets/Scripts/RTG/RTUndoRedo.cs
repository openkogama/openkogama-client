using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class RTUndoRedo : MonoSingleton<RTG.RTUndoRedo>
    {
        [SerializeField]
        private bool _isEnabled = true;
        [SerializeField]
        private int _actionLimit = 50;
        private List<ActionGroup> _actionGroupStack = new List<ActionGroup>();
        private int _stackPointer = -1;

        public bool IsEnabled => _isEnabled;
        public int ActionLimit { get => default; set { } }

        public event UndoStartHandler UndoStart;
        public event UndoEndHandler UndoEnd;
        public event RedoStartHandler RedoStart;
        public event RedoEndHandler RedoEnd;
        public event CanUndoRedoHandler CanUndoRedo;

        private class ActionGroup
        {
            public List<IUndoRedoAction> Actions;

            public ActionGroup(IUndoRedoAction action) { }
        }

        public RTUndoRedo() { }

        public void SetEnabled(bool isEnabled)
        {
            _isEnabled = isEnabled;
        }

        public void ClearActions() { }
        public void RecordAction(IUndoRedoAction action) { }
        public void Update_SystemCall() { }
        private void Undo() { }
        private void Redo() { }
        private void RemoveGroups(int startIndex, int count) { }
        private void OnValidate() { }
    }
}
