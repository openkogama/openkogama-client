using System;
using MV.WorldObject;

public class InteractionDataHandler : InteractionDataHandlerBase
{
    public override MVTeam Team { get => default; }
    public MVWorldObjectClient WorldObjectParent { set { } }

    public InteractionDataHandler() { }

    public override bool HandleInteraction(MVPickupOwner interactor, InteractionData interaction, bool interactionIsLocal) { return default; }
    private bool IsDead(InteractionData interaction) { return default; }
}
