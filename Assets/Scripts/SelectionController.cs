using System;
using System.Collections.Generic;

public class SelectionController : ISelectionController
{
    private HashSet<int> selectedIDs;
    private Stack<int> parentGroups;

    private MVWorldObjectClientManager WOCM { get => default; }
    public int ParentGroupID { get => default; }
    public bool ParentGroupIsRoot { get => default; }
    public MVGroup ParentGroup { get => default; }
    public HashSet<int> SelectedIDs { get => default; }
    public HashSet<MVWorldObjectClient> SelectedWOs { get => default; }
    public MVWorldObjectClient SingleSelectedWO { get => default; }

    public event EventHandler<WorldObjectDestroyedEventArgs> SelectedWorldObjectDeleted;

    public SelectionController() { }

    private void WOCM_WorldObjectDestroyedHandler(object sender, WorldObjectDestroyedEventArgs e) { }
    private void PushWOParents(MVWorldObjectClient wo, bool addAsParent = false) { }
    public WorldObjectClientRef SelectWO(int id, bool addToSelection = false, bool showVisuals = true) { return default; }
    public WorldObjectClientRef Select(bool addToSelection = false, bool showVisuals = true, int layerMask = -5) { return default; }
    public WorldObjectClientRef Select(VoxelHit hit, bool addToSelection = false, bool showVisuals = true) { return default; }
    public bool SelectParent(bool showVisuals = true) { return default; }
    public void DeSelectAll() { }
    public void DeSelectAllExcept(int id) { }
    public void DeSelectWorldObject(MVWorldObjectClient wo) { }
    public void EnterGroup(MVGroup group) { }
    public int ExitGroup() { return default; }
    public int ExitGroupToRoot() { return default; }
    public bool IsSelected(int id) { return default; }
    public bool IsChildOf(int childId, int parentId) { return default; }
    public bool IsChildOf(MVWorldObjectClient child, MVWorldObjectClient parent) { return default; }
}
