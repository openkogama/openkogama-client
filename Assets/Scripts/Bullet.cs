using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private const float MaxAllowedBulletAirTime = 20f;
    private const float ColorOverTime = 0.01f;
    public OnHitDelegate onHit;
    public OnHitDelegate onHitLocal;
    public Action<Ray> onOutOfRange;
    private PoolEnums initiatedPoolType;
    private MonoBehaviour pooledObjectReference;
    private HashSet<int> ignoreWoIDs = new HashSet<int>();
    private bool isFired;
    private Ray lineOfFire;
    [SerializeField]
    private TrailRenderer trailRenderer;
    [SerializeField]
    private ParticleSystem pSystem;
    [SerializeField]
    private MeshRenderer[] meshRenderers;
    [SerializeField]
    private SpriteRenderer[] spriteRenderers;
    private CollisionBullet collisionBullet;
    private bool hit;
    private bool hasCleaned;
    private float currentAirTime;
    private float targetAirTime;
    private float maxAirTime;
    private float handToMuzzleDist;
    private Vector3 startPosition;
    private Vector3 targetPosition;
    private Color storedBulletColor;
    private Transform localTransform;
    private CullingSubscriberBase cullingSubscriberBase;
    private VoxelHit voxelHit = default;

    public PoolEnums InitiatedPoolType
    {
        get
        {
            return initiatedPoolType;
        }
        set
        {
            initiatedPoolType = value;
        }
    }

    public MonoBehaviour PooledObjectReference
    {
        get
        {
            return pooledObjectReference;
        }
        set
        {
            pooledObjectReference = value;
        }
    }

    private class CollisionBullet
    {
        private readonly float speed;
        private readonly float range;
        private float distanceTraveled;
        private Vector3 currentPos;
        private Vector3 prevPos;
        private Ray ray = default;
        private readonly HashSet<int> ignoreWoIDs;

        public enum State
        {
            Moving = 0,
            Hit = 1,
            OutOfRange = 2,
            Expiring = 3
        }

        public CollisionBullet(float range, float speed, Vector3 origin, Vector3 direction, HashSet<int> ignoreWoIDs)
        {
            currentPos = origin;
            prevPos = origin;
            ray.direction = direction;
            this.range = range;
            this.speed = speed;
            this.ignoreWoIDs = ignoreWoIDs;
        }

        public State Update(out VoxelHit voxelHit)
        {
            State result = State.Moving;
            prevPos = currentPos;
            float num = speed * Time.deltaTime;
            distanceTraveled += num;
            if (distanceTraveled > range)
            {
                float num2 = distanceTraveled - range;
                num -= num2;
                result = State.OutOfRange;
            }
            currentPos = ray.direction * num + prevPos;
            if (DoCollisionCheck(out voxelHit))
            {
                result = State.Hit;
            }
            return result;
        }

        private bool DoCollisionCheck(out VoxelHit voxelHit)
        {
            ray.origin = prevPos;
            return DoBulletCollision(ray, out voxelHit, speed * Time.deltaTime, ignoreWoIDs);
        }

        private static bool DoBulletCollision(Ray ray, out VoxelHit voxelHit, float distance, HashSet<int> ignoreWoIDs)
        {
            LayerMask layerMask = -5;
            layerMask = (int)layerMask & ~(1 << LayerMask.NameToLayer("Logic"));
            if (CollisionDetection.MVHit(ray, out voxelHit, distance, ignoreWoIDs, layerMask))
            {
                Debug.DrawLine(voxelHit.point, voxelHit.point + Vector3.up, Color.green, 10f);
                Debug.DrawLine(voxelHit.point, voxelHit.point + Vector3.right, Color.green, 10f);
                MVWorldObjectClient worldObjectClient = MVGameControllerBase.WOCM.GetWorldObjectClient(voxelHit.woId);
                if (worldObjectClient.PlayInteractionType == PlayInteractionType.Solid)
                {
                    return true;
                }
                MVWorldObjectClient hitInteractionHandlingWO = worldObjectClient.GetHitInteractionHandlingWO();
                if (hitInteractionHandlingWO == null)
                {
                    return false;
                }
                voxelHit.woId = hitInteractionHandlingWO.Id;
                return true;
            }
            return false;
        }
    }

    public delegate void OnHitDelegate(VoxelHit hit, Ray lineOfFire);

    public Bullet() { }

    private void Awake()
    {
        enabled = false;
    }

    private void Update()
    {
        CollisionBullet.State state = CollisionBullet.State.Expiring;
        if (!hit)
        {
            state = collisionBullet.Update(out voxelHit);
        }
        switch (state)
        {
        case CollisionBullet.State.Hit:
            hit = true;
            state = CollisionBullet.State.Expiring;
            if (onHit != null)
            {
                onHit(voxelHit, lineOfFire);
                onHit = null;
            }
            if (onHitLocal != null)
            {
                onHitLocal(voxelHit, lineOfFire);
                onHitLocal = null;
            }
            break;
        case CollisionBullet.State.OutOfRange:
            hit = true;
            state = CollisionBullet.State.Expiring;
            if (onOutOfRange != null)
            {
                onOutOfRange(lineOfFire);
                onOutOfRange = null;
            }
            break;
        }
        currentAirTime += Time.deltaTime;
        if (!hit && currentAirTime <= maxAirTime)
        {
            float t = currentAirTime / maxAirTime;
            localTransform.position = Vector3.Lerp(startPosition, targetPosition, t);
        }
        else
        {
            MeshRenderer[] array = meshRenderers;
            foreach (MeshRenderer meshRenderer in array)
            {
                meshRenderer.enabled = false;
            }
        }
        cullingSubscriberBase.Position = transform.position;
        if (state != CollisionBullet.State.Expiring)
        {
            return;
        }
        if (!hasCleaned)
        {
            MeshRenderer[] array2 = meshRenderers;
            foreach (MeshRenderer meshRenderer2 in array2)
            {
                meshRenderer2.enabled = false;
            }
            if (pSystem != null)
            {
                pSystem.Stop();
            }
            hasCleaned = true;
        }
        if (pSystem == null)
        {
            ReturnToPool(initiatedPoolType);
        }
        else if (!pSystem.IsAlive())
        {
            ReturnToPool(initiatedPoolType);
        }
    }

    private CollisionBullet.State UpdateBulletState() { return default; }
    private void Expire() { }
    public static Bullet CreateBullet(PoolEnums bulletType, Vector3 pos, float handToMuzzleDist = 0f) { return default; }
    public void SetBulletAndTrailSettings(Color bulletColor, Color trailColor, float speed, float size) { }

    public void ResetBullet()
    {
        onHit = null;
        onHitLocal = null;
        onOutOfRange = null;
        ignoreWoIDs.Clear();
        isFired = false;
        hit = false;
        hasCleaned = false;
        currentAirTime = 0f;
        maxAirTime = 0f;
    }

    public void ReturnToPool(PoolEnums bulletType)
    {
        ResetBullet();
        cullingSubscriberBase.Destroy();
        cullingSubscriberBase = null;
        PrefabPool.Instance.EnumPoolManager.Return(pooledObjectReference, bulletType);
    }

    public void Fire(float speed, float range, Ray lineOfFire, HashSet<int> ignoreWoIDs, bool thirdPersonWeapon = false) { }
    private void DoFire(float speed, float maxRange, bool thirdPersonWeapon) { }

    private void OnStateChanged(CullingGroupEvent cullingGroupEvent)
    {
        bool flag = CullingApiWrapper.Visible(cullingGroupEvent, cullingSubscriberBase.DistanceBandIndex);
        MeshRenderer[] array = meshRenderers;
        foreach (MeshRenderer meshRenderer in array)
        {
            meshRenderer.enabled = flag;
        }
        if (trailRenderer != null)
        {
            trailRenderer.enabled = flag;
        }
        if (pSystem != null)
        {
            ParticleSystem.EmissionModule emission = pSystem.emission;
            emission.enabled = flag;
        }
    }

    public Vector3 FindTargetPos(float maxRange)
    {
        LayerMask layerMask = -5;
        layerMask = (int)layerMask & ~(1 << LayerMask.NameToLayer("Logic"));
        if (CollisionDetection.MVHit(lineOfFire, out var voxelHit, maxRange, ignoreWoIDs, layerMask))
        {
            Debug.DrawLine(lineOfFire.origin, lineOfFire.GetPoint(voxelHit.distance), Color.yellow, 10f);
            return voxelHit.point;
        }
        return gameObject.transform.position + lineOfFire.direction * maxRange;
    }

    private Ray CalculateLineOfFireFromMuzzle(float maxRange) { return default; }
    private IEnumerator MakeVisibleOverTime() { return default; }
}
