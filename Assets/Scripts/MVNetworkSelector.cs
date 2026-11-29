using System;
using System.Collections.Generic;

public class MVNetworkSelector
{
    private readonly EditorStateMachine esm;
    private Queue<int> pendingRequestedOwnershipIds;

    private static MVWorldObjectClientManager WOCM { get => default; }

    public MVNetworkSelector(EditorStateMachine esm) { }

    public bool RequestOwnership(HashSet<int> selectionSet) { return default; }
    public bool CanRequestOwnerShip(int id) { return default; }
    public void RequestReleaseOwnership(HashSet<int> selectionSet) { }
    private static bool CanRequestOwnership(HashSet<int> selectionSet) { return default; }
    private static bool OwnershipTest(int id) { return default; }
    private void RequestOwnership(int id) { }
    private static void RequestReleaseOwnership(int id) { }
    private void Instance_OnWorldObjectTransferOwnershipResponse(object sender, OnTransferOwnershipResponseEventArgs e) { }
}
