using System;
using MV.WorldObject;

internal class ClientSideLogicInteractionHandler : InteractionDataHandlerBase
{
    public override MVTeam Team { get => default; }

    public ClientSideLogicInteractionHandler() { }

    public override bool CanHandle(InteractionPackageType interactionPackageType, bool interactionIsLocal) { return default; }
    public override bool HandleInteraction(MVPickupOwner interactor, InteractionData interaction, bool interactionIsLocal) { return default; }
}
