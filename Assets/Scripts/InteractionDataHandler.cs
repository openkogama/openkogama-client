using System;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject;

public class InteractionDataHandler : InteractionDataHandlerBase
{
    public override MVTeam Team => MVGameControllerBase.Game.TeamManager.GetTeamFromActorNr(worldObjectParent.OwnerActorNr);

    public MVWorldObjectClient WorldObjectParent
    {
        set
        {
            worldObjectParent = value;
        }
    }

    public InteractionDataHandler() { }

    public override bool HandleInteraction(MVPickupOwner interactor, InteractionData interaction, bool interactionIsLocal)
    {
        if (interactionIsLocal)
        {
            worldObjectParent.ReceiveInteractionPackage(interaction, null);
        }
        else if (!IsFriendlyFire(interactor))
        {
            worldObjectParent.SendPackage(new Dictionary<object, object> { 
            {
                (byte)0,
                interaction.ToByteArray()
            } });
        }
        return true;
    }

    private bool IsDead(InteractionData interaction)
    {
        if (worldObjectParent is MVAvatarRemote mVAvatarRemote)
        {
            return mVAvatarRemote.IsInMode(SpawnRoleModeType.Dead);
        }
        return false;
    }
}
