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

    [SerializeField] private LayerMask hitLayerMask;
    [SerializeField] private float rotateSpeed = 540f;
    [SerializeField] private int shotAmount = 5;
    [SerializeField] private float aimingTransitionStateTime = .5f;
    [SerializeField] private float reloadingStateTime = 3f;
    [SerializeField] private int colliderBufferSize = 50;

    private Collider[] colliderArray;
    private State state = State.None;
    private float stateTimer;
    private Unit targetUnit;
    private Gun gun;
    private Vector3 targetShootPosition;
    private Quaternion targetRotation;
    private float maxShootDistance;
    private bool isRotatedToTarget = false;
    private int remainingShots = 0;

    protected override void Awake() {
        base.Awake();

        colliderArray = new Collider[colliderBufferSize];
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
        if (gun.TryShoot(targetShootPosition)) {
            remainingShots--;

            if (remainingShots <= 0) {
                ChangeState(State.Reloading);
            }
        }

        //recoilCooldownTimer -= Time.deltaTime;

        //if (recoilCooldownTimer <= 0f) {
        //    if (remainingShots > 0 && !(stopOnAnyUnitDead && isKilledAnyUnit)) {
        //        recoilCooldownTimer = recoilDuration;
        //        remainingShots--;

        //        BulletProjectile bulletProjectile = Instantiate(
        //            bulletProjectilePrefab,
        //            shootPointTransform.position,
        //            Quaternion.identity
        //        );

        //        bulletProjectile.OnUnitHit += BulletProjectile_OnUnitHit;

        //        bulletProjectile.Initialize(
        //            shootPosition,
        //            baseDamage,
        //            unit.IsEnemy(),
        //            friendlyFire
        //        );
        //    } else {
        //        ChangeState(State.Reloading);
        //    }
        //}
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
                    shootPosition = targetShootPosition
                });

                break;
            case State.Shooting:
                remainingShots = shotAmount;

                OnShootingStarted?.Invoke(this, new OnShootingStartedEventArgs {
                    recoilDuration = gun.GetGunSO().shootConfigurationSO.fireRate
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

    public void SetGun(Gun gun) {
        this.gun = gun;

        maxShootDistance = gun.GetMaxRange() + SHOOT_DISTANCE_OFFSET_GUN_LENGTH;
    }

    public override void TakeAction(GridPosition gridPosition, Action onActionComplete) {
        state = State.None;
        targetUnit = GridManager.Instance.GetUnitAtGridPosition(gridPosition);

        Vector3 shootDirection =
            (targetUnit.GetWorldPosition() - unit.GetWorldPosition()).normalized;

        targetShootPosition = targetUnit.GetShotPositionTransform().position;
        targetRotation = Quaternion.LookRotation(shootDirection);

        UnitAimPointHandler.Instance.SetPosition(targetShootPosition);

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
            if (unit.IsEnemy() == targetUnit.IsEnemy() && !unit.IsFriendlyFire()) {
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

        int colliderCount = Physics.OverlapSphereNonAlloc(
            unitWorldPosition,
            maxShootDistance,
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
