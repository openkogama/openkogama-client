using System;
using MV.WorldObject;
using UnityEngine;

public class AvatarLimbManagerRemote : AvatarLimbManager
{
    private AvatarHeadRotationHandlerRemote headRotationHandler;
    private AvatarPointingHandlerRemote pointingHandler;
    private AvatarLimbDataManagerRemote dataManager;

    private class AvatarHeadRotationHandlerRemote : AvatarLimbManager.AvatarHeadRotationHandler
    {
        private Quaternion remoteYawRotation;
        private Quaternion remotePitchRotation;

        public AvatarHeadRotationHandlerRemote() { }

        public override void Initialize(AvatarLimbManager limbManager, AvatarLimbManager.LimbRotator limbRotator, AvatarLimbManager.AvatarLookDirectionHandler lookDirectionHandler)
        {
            remoteYawRotation = Quaternion.identity;
            remotePitchRotation = Quaternion.identity;
            lookDirectionHandler.OnRotationChange = (Action)Delegate.Combine(lookDirectionHandler.OnRotationChange, new Action(ResetIdleTimer));
            base.Initialize(limbManager, limbRotator, lookDirectionHandler);
        }

        public override void UpdateRotation()
        {
            RotateTorso(remoteYawRotation, remotePitchRotation);
            RotateHead(remoteYawRotation, remotePitchRotation);
            base.UpdateRotation();
        }

        public void SetRotationRemotely(float yaw, float pitch)
        {
            ResetIdleTimer();
            remoteYawRotation.eulerAngles = new Vector3(0f, yaw, 0f);
            remoteYawRotation = ClampQuaternion(remoteYawRotation);
            remotePitchRotation.eulerAngles = new Vector3(pitch, 0f, 0f);
            remotePitchRotation = ClampQuaternion(remotePitchRotation);
        }
    }

    private class AvatarLimbDataManagerRemote
    {
        private float newHeadYawValue;
        private float newHeadPitchValue;
        private float newPointYawValue;
        private float newPointPitchValue;
        private bool newPointingWeaponValue;
        private AvatarLimbManagerRemote limbManager;

        public AvatarLimbDataManagerRemote() { }

        public void Initialize(LimbRotationRuntimeData limbRotationRuntimeData, AvatarLimbManagerRemote limbManager)
        {
            this.limbManager = limbManager;
            MVRuntimeDataVariable headRotationYaw = limbRotationRuntimeData.HeadRotationYaw;
            headRotationYaw.OnChange = (MVRuntimeDataVariable.OnChangeDelegate)Delegate.Combine(headRotationYaw.OnChange, new MVRuntimeDataVariable.OnChangeDelegate(OnHeadYawChange));
            MVRuntimeDataVariable headRotationPitch = limbRotationRuntimeData.HeadRotationPitch;
            headRotationPitch.OnChange = (MVRuntimeDataVariable.OnChangeDelegate)Delegate.Combine(headRotationPitch.OnChange, new MVRuntimeDataVariable.OnChangeDelegate(OnHeadPitchChange));
            MVRuntimeDataVariable pointRotationYaw = limbRotationRuntimeData.PointRotationYaw;
            pointRotationYaw.OnChange = (MVRuntimeDataVariable.OnChangeDelegate)Delegate.Combine(pointRotationYaw.OnChange, new MVRuntimeDataVariable.OnChangeDelegate(OnPointYawChange));
            MVRuntimeDataVariable pointRotationPitch = limbRotationRuntimeData.PointRotationPitch;
            pointRotationPitch.OnChange = (MVRuntimeDataVariable.OnChangeDelegate)Delegate.Combine(pointRotationPitch.OnChange, new MVRuntimeDataVariable.OnChangeDelegate(OnPointPitchChange));
            MVRuntimeDataVariable emote = limbRotationRuntimeData.Emote;
            emote.OnChange = (MVRuntimeDataVariable.OnChangeDelegate)Delegate.Combine(emote.OnChange, new MVRuntimeDataVariable.OnChangeDelegate(OnEmoteDataChange));
        }

        private void OnHeadYawChange(object headYaw)
        {
            newHeadYawValue = (float)headYaw;
            UpdateHeadRotation();
        }

        private void OnHeadPitchChange(object headPitch)
        {
            newHeadPitchValue = (float)headPitch;
            UpdateHeadRotation();
        }

        private void UpdateHeadRotation()
        {
            limbManager.UpdateHeadRotationRemotely(newHeadYawValue, newHeadPitchValue);
        }

        private void OnPointYawChange(object pointYaw)
        {
            newPointYawValue = (float)pointYaw;
            UpdatePointRotation();
        }

        private void OnPointPitchChange(object pointPitch)
        {
            newPointPitchValue = (float)pointPitch;
            UpdatePointRotation();
        }

        private void OnPointingWeaponChange(object isPointingWeapon)
        {
            newPointingWeaponValue = (bool)isPointingWeapon;
        }

        private void UpdatePointRotation()
        {
            limbManager.UpdatePointingRemotely(newPointYawValue, newPointPitchValue, newPointingWeaponValue);
        }

        private void OnEmoteDataChange(object newEmoteData)
        {
            EmoteTypes emoteType = (EmoteTypes)(int)newEmoteData;
            limbManager.StartEmote(emoteType);
        }
    }

    private class AvatarPointingHandlerRemote : AvatarLimbManager.AvatarPointingHandler
    {
        private Quaternion remoteYawRotation;
        private Quaternion remotePitchRotation;

        public AvatarPointingHandlerRemote() { }

        public override void Initialize(AvatarLimbManager limbManager, AvatarLimbManager.LimbRotator limbRotator, AvatarEnabledChangeHandler enableChangeHandler)
        {
            base.Initialize(limbManager, limbRotator, enableChangeHandler);
            remoteYawRotation = Quaternion.identity;
            remotePitchRotation = Quaternion.identity;
            pointingDuration = 1.5f;
            pointState = PointState.None;
        }

        public override void UpdatePointing(Vector3 localLookDirection)
        {
            switch (pointState)
            {
            case PointState.PointWeapon:
                HandleWeaponPointing(remoteYawRotation, remotePitchRotation);
                break;
            case PointState.PointFinger:
                HandlePointing(remoteYawRotation, remotePitchRotation);
                break;
            default:
                StopPointing();
                break;
            }
            base.UpdatePointing(localLookDirection);
        }

        public void SetRotationRemotely(float yaw, float pitch, bool isPointingWeapon)
        {
            if (!isActive)
            {
                return;
            }
            pointState = isPointingWeapon ? PointState.PointWeapon : PointState.PointFinger;
            if (!isPointingWeapon && yaw == Quaternion.identity.eulerAngles.y && pitch == Quaternion.identity.eulerAngles.x)
            {
                pointState = PointState.None;
            }
            remoteYawRotation.eulerAngles = new Vector3(0f, yaw, 0f);
            remotePitchRotation.eulerAngles = new Vector3(pitch, 0f, 0f);
            elapsedPointingTime = pointingDuration;
        }
    }

    public AvatarLimbManagerRemote() { }

    public override void Initialize(MVWorldObjectClient avatarWO, MVBody body, AvatarEnabledChangeHandler enabledChangeHandler, LimbRotationRuntimeData limbRotationRuntimeData)
    {
        base.Initialize(avatarWO, body, enabledChangeHandler, limbRotationRuntimeData);
        headRotationHandler = new AvatarHeadRotationHandlerRemote();
        headRotationHandler.Initialize(this, limbRotator, lookDirectionHandler);
        pointingHandler = new AvatarPointingHandlerRemote();
        pointingHandler.Initialize(this, limbRotator, enabledChangeHandler);
        emoteHandler = new AvatarEmoteHandler();
        emoteHandler.Initialize(this, lookDirectionHandler, pointingHandler, headRotationHandler, limbRotator, enabledChangeHandler);
        AvatarEmoteHandler avatarEmoteHandler = emoteHandler;
        avatarEmoteHandler.OnEmoteStart = (Action<string>)Delegate.Combine(avatarEmoteHandler.OnEmoteStart, new Action<string>(OnStartEmote));
        dataManager = new AvatarLimbDataManagerRemote();
        dataManager.Initialize(limbRotationRuntimeData, this);
    }

    public override void UpdateLimbRotations(Vector3 lookDirection)
    {
        base.UpdateLimbRotations(lookDirection);
        Vector3 localLookDirection = lookDirectionHandler.LocalLookDirection;
        emoteHandler.UpdateEmotes();
        headRotationHandler.UpdateRotation();
        pointingHandler.UpdatePointing(localLookDirection);
        CheckAvatarRotation();
        limbRotator.UpdateLimbs();
    }

    public void UpdateHeadRotationRemotely(float yaw, float pitch)
    {
        headRotationHandler.SetRotationRemotely(yaw, pitch);
    }

    public void UpdatePointingRemotely(float yaw, float pitch, bool isPointingWeapon)
    {
        pointingHandler.SetRotationRemotely(yaw, pitch, isPointingWeapon);
    }

    public override void StartEmote(EmoteTypes emoteType)
    {
        emoteHandler.TryStartEmote(emoteType);
    }
}
