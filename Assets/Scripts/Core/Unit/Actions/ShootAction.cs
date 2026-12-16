using System;
using System.Collections.Generic;
using UnityEngine;

public class ShootAction : BaseAction {
    private const float SHOOT_DISTANCE_OFFSET_GUN_LENGTH = 0.5f;
    private const float ROTATION_TOLERANCE = 0.01f;

    public enum State {
        None,
        Aiming,
        Shooting,
        Reloading
    }

    public event EventHandler<OnAimingStartedEventArgs> OnAimingStarted;
    public class OnAimingStartedEventArgs : EventArgs {
        public Vector3 shootPosition;
    }
    public event EventHandler<OnShootingStartedEventArgs> OnShootingStarted;
    public class OnShootingStartedEventArgs : EventArgs {
        public float recoilDuration;
    }
    public event EventHandler<OnReloadingStartedEventArgs> OnReloadingStarted;
    public class OnReloadingStartedEventArgs : EventArgs {
        public float reloadingDuration;
    }
    public event EventHandler OnReloadingEnded;

    [SerializeField] private BulletProjectile bulletProjectilePrefab;
    [SerializeField] private Transform shootPointTransform;
    [SerializeField] private LayerMask unitLayerMask;
    [SerializeField] private LayerMask hitLayerMask;
    [SerializeField] private int baseDamage = 40;
    [SerializeField] private int maxGridShootDistance = 4;
    [SerializeField] private float rotateSpeed = 540f;
    [SerializeField] private int shotAmount = 1;
    [SerializeField] private float aimingTransitionStateTime = .5f;
    [SerializeField] private float reloadingStateTime = 3f;
    [SerializeField] private float recoilDuration = .3f;
    [SerializeField] private bool friendlyFire = false;
    [SerializeField] private bool stopOnAnyUnitDead = false;
    [SerializeField] private int colliderBufferSize = 50;

    private Collider[] colliderArray;
    private State state = State.None;
    private float stateTimer;
    private float recoilCooldownTimer;
    private Unit targetUnit;
    private Vector3 shootPosition;
    private Quaternion targetRotation;
    private float maxShootDistance;
    private bool isRotatedToTarget = false;
    private bool isKilledAnyUnit = false;
    private int remainingShots = 0;

    protected override void Awake() {
        base.Awake();

        colliderArray = new Collider[colliderBufferSize];
    }

    private void Start() {
        maxShootDistance =
            maxGridShootDistance * GridManager.Instance.GetCellSize() +
            SHOOT_DISTANCE_OFFSET_GUN_LENGTH;
    }

    private void Update() {
        if (!isActive) {
            return;
        }

        switch (state) {
            case State.None:
                break;
            case State.Aiming:
                if (!isRotatedToTarget) {
                    transform.rotation = Quaternion.RotateTowards(
                        transform.rotation,
                        targetRotation,
                        rotateSpeed * Time.deltaTime
                    );

                    if (Quaternion.Angle(transform.rotation, targetRotation) < ROTATION_TOLERANCE) {
                        isRotatedToTarget = true;
                        stateTimer = aimingTransitionStateTime;
                    }
                } else {
                    stateTimer -= Time.deltaTime;

                    if (stateTimer <= 0f) {
                        ChangeState(State.Shooting);
                    }
                }

                break;
            case State.Shooting:
                HandleShooting();

                break;
            case State.Reloading:
                stateTimer -= Time.deltaTime;

                if (stateTimer <= 0f) {
                    ChangeState(State.None);
                }

                break;
            default:
                throw new NotImplementedException($"State {state} not implemented!");
        }
    }

    private void HandleShooting() {
        recoilCooldownTimer -= Time.deltaTime;

        if (recoilCooldownTimer <= 0f) {
            if (remainingShots > 0 && !(stopOnAnyUnitDead && isKilledAnyUnit)) {
                recoilCooldownTimer = recoilDuration;
                remainingShots--;

                BulletProjectile bulletProjectile = Instantiate(
                    bulletProjectilePrefab,
                    shootPointTransform.position,
                    Quaternion.identity
                );

                bulletProjectile.OnUnitHit += BulletProjectile_OnUnitHit;

                bulletProjectile.Initialize(
                    shootPosition,
                    baseDamage,
                    unit.IsEnemy(),
                    friendlyFire
                );
            } else {
                ChangeState(State.Reloading);
            }
        }
    }

    private void BulletProjectile_OnUnitHit(object sender, BulletProjectile.OnUnitHitEventArgs e) {
        e.hitUnit.OnDead += HitUnit_OnDead;
    }

    private void HitUnit_OnDead(object sender, Unit.OnDeadEventArgs e) {
        isKilledAnyUnit = true;
    }

    private void ChangeState(State state) {
        switch (this.state) {
            case State.Reloading:
                OnReloadingEnded?.Invoke(this, EventArgs.Empty);

                break;
        }

        this.state = state;

        switch (state) {
            case State.None:
                SetInactive();

                break;
            case State.Aiming:
                OnAimingStarted?.Invoke(this, new OnAimingStartedEventArgs {
                    shootPosition = shootPosition
                });

                break;
            case State.Shooting:
                remainingShots = shotAmount;
                recoilCooldownTimer = 0f;

                OnShootingStarted?.Invoke(this, new OnShootingStartedEventArgs {
                    recoilDuration = recoilDuration
                });

                break;
            case State.Reloading:
                stateTimer = reloadingStateTime;

                OnReloadingStarted?.Invoke(this, new OnReloadingStartedEventArgs {
                    reloadingDuration = reloadingStateTime
                });

                break;
        }
    }

    private List<GridPosition> GetValidActionGridPositionList(
        List<GridPosition> candidateGridPositionList
    ) {
        List<GridPosition> validActionGridPositionList = new();

        foreach (GridPosition testGridPosition in candidateGridPositionList) {
            if (IsValidActionGridPosition(testGridPosition)) {
                validActionGridPositionList.Add(testGridPosition);
            }
        }

        return validActionGridPositionList;
    }

    protected override ActionSO GetActionSORef() {
        return GameReferences.GetGameReferencesSO().actionReferencesSO.shootActionSO;
    }

    public override void TakeAction(GridPosition gridPosition, Action onActionComplete) {
        state = State.None;
        targetUnit = GridManager.Instance.GetUnitAtGridPosition(gridPosition);

        Vector3 shootDirection =
            (targetUnit.GetWorldPosition() - unit.GetWorldPosition()).normalized;

        shootPosition = targetUnit.GetShotPositionTransform().position;
        targetRotation = Quaternion.LookRotation(shootDirection);

        UnitAimPointHandler.Instance.SetPosition(shootPosition);

        isKilledAnyUnit = false;
        isRotatedToTarget = false;

        SetActive(onActionComplete);
        ChangeState(State.Aiming);
    }

    public override bool IsValidActionGridPosition(GridPosition testGridPosition) {
        if (!base.IsValidActionGridPosition(testGridPosition)) {
            return false;
        }

        if (GridManager.Instance.TryGetUnitAtGridPosition(
            testGridPosition,
            out Unit targetUnit
        )) {
            if (unit.IsEnemy() == targetUnit.IsEnemy() && !friendlyFire) {
                return false;
            }
        } else {
            return false;
        }

        Vector3 unitWorldPosition = unit.GetWorldPosition();
        Vector3 shootDirection =
            (targetUnit.GetWorldPosition() - unitWorldPosition).normalized;

        if (Physics.Raycast(
            unitWorldPosition,
            shootDirection,
            out RaycastHit hit,
            maxShootDistance + SHOOT_DISTANCE_OFFSET_GUN_LENGTH,
            hitLayerMask
        )) {
            if (hit.collider.TryGetComponent(out IDamageable damageable)) {
                if (damageable is Unit hitUnit) {
                    return hitUnit == targetUnit;
                } else {
                    return false;
                }
            } else {
                return false;
            }
        } else {
            return false;
        }
    }

    public override List<GridPosition> GetInRangeGridPositionList() {
        List<GridPosition> candidateGridPositionList = new();
        Vector3 unitWorldPosition = unit.GetWorldPosition();

        Vector3 originPosition = new(
            unitWorldPosition.x,
            shootPointTransform.position.y,
            unitWorldPosition.z
        );

        float shootPointOffset = Vector3.Distance(
            originPosition,
            shootPointTransform.position
        );

        float searchRadius = maxShootDistance + shootPointOffset;

        int colliderCount = Physics.OverlapSphereNonAlloc(
            originPosition,
            searchRadius,
            colliderArray,
            hitLayerMask
        );

        if (colliderCount == colliderArray.Length) {
            Debug.LogWarning("Collider buffer size limit reached. It might be insufficient.");
        }

        for (int index = 0; index < colliderCount; index++) {
            Collider collider = colliderArray[index];

            if (collider.TryGetComponent(out IDamageable damageable)) {
                if (damageable is Unit unit) {
                    candidateGridPositionList.Add(unit.GetGridPosition());
                }
            }
        }

        return candidateGridPositionList;
    }

    public override List<GridPosition> GetValidActionGridPositionList() {
        return GetValidActionGridPositionList(GetInRangeGridPositionList());
    }
}
