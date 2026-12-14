using System;
using System.Collections.Generic;
using UnityEngine;

public class ShootAction : BaseAction {
    private const float ROTATION_TOLERANCE = 0.01f;

    private enum TargetDetectionMethod {
        Chebyshev,
        Manhattan,
        PhysicsOverlap
    }
    public enum State {
        None,
        Aiming,
        Shooting,
        Reloading
    }

    public event EventHandler<OnShootingStartedEventArgs> OnShootingStarted;
    public class OnShootingStartedEventArgs : EventArgs {
        public float recoilDuration;
    }
    public event EventHandler<OnReloadingStartedEventArgs> OnReloadingStarted;
    public class OnReloadingStartedEventArgs : EventArgs {
        public float reloadingDuration;
    }

    [SerializeField] private BulletProjectile bulletProjectilePrefab;
    [SerializeField] private Transform shootPointTransform;
    [SerializeField] private LayerMask unitLayerMask;
    [SerializeField] private LayerMask obstaclesLayerMask;
    [SerializeField] private int baseDamage = 40;
    [SerializeField] private int maxShootDistance = 4;
    [SerializeField] private float rotateSpeed = 540f;
    [SerializeField] private int shotAmount = 1;
    [SerializeField] private float aimingTransitionStateTime = .5f;
    [SerializeField] private float reloadingStateTime = 3f;
    [SerializeField] private float recoilDuration = .3f;
    [SerializeField] private TargetDetectionMethod targetDetectionMethod = TargetDetectionMethod.Chebyshev;

    [SerializeField] private bool stopOnAnyUnitDead = false;
    private State state = State.None;
    private float stateTimer;
    private float recoilCooldownTimer;
    private Unit targetUnit;
    private Vector3 shootPosition;
    private Quaternion targetRotation;
    private bool isRotatedToTarget = false;
    private bool isKilledAnyUnit = false;
    private int remainingShots = 0;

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
                    unit.IsEnemy()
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
        this.state = state;

        switch (state) {
            case State.None:
                SetInactive();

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

    private List<GridPosition> GetValidActionGridPositionListByPhysicsOverlap() {
        List<GridPosition> validActionGridPositionList = new();
        GridPosition unitGridPosition = unit.GetGridPosition();
        Vector3 position = GridManager.Instance.GetWorldPosition(unitGridPosition);

        Collider2D[] collider2DArray = Physics2D.OverlapCircleAll(
            position,
            maxShootDistance,
            unitLayerMask
        );

        foreach (Collider2D collider2D in collider2DArray) {
            Unit targetUnit = collider2D.GetComponent<Unit>();

            if (unit.IsEnemy() == targetUnit.IsEnemy()) {
                continue;
            }

            //if (Physics.Raycast()) {
            //    validActionGridPositionList.Add(testGridPosition);
            //}
        }

        return validActionGridPositionList;
    }

    protected override ActionSO GetActionSORef() {
        return GameReferences.GetGameReferencesSO().actionReferencesSO.shootActionSO;
    }

    public override void TakeAction(GridPosition gridPosition, Action onActionComplete) {
        state = State.None;
        targetUnit = GridManager.Instance.GetUnitAtGridPosition(gridPosition);

        Vector3 targetUnitDirection = targetUnit.GetWorldPosition() - unit.GetWorldPosition();
        targetRotation = Quaternion.LookRotation(targetUnitDirection);
        shootPosition = targetUnit.GetShotPositionTransform().position;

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
            if (unit.IsEnemy() == targetUnit.IsEnemy()) {
                return false;
            }
        } else {
            return false;
        }

        Vector3 shootPosition = shootPointTransform.position;
        Vector3 targetPosition = targetUnit.GetShotPositionTransform().position;
        Vector3 shootDirection = (targetPosition - shootPosition).normalized;

        return !Physics.Raycast(
            shootPosition,
            shootDirection,
            Vector3.Distance(shootPosition, targetPosition),
            obstaclesLayerMask
        );
    }

    public override List<GridPosition> GetInRangeGridPositionList() {
        GridPosition unitGridPosition = unit.GetGridPosition();

        List<GridPosition> candidateGridPositionList = targetDetectionMethod switch {
            TargetDetectionMethod.Manhattan => GridPosition.GetGridPositionsInManhattanDistance(
                unitGridPosition,
                maxShootDistance
            ),
            TargetDetectionMethod.Chebyshev => GridPosition.GetGridPositionsInChebyshevDistance(
                unitGridPosition,
                maxShootDistance
            ),
            TargetDetectionMethod.PhysicsOverlap => throw new NotImplementedException(
                $"TargetDetectionMethod {targetDetectionMethod} not implemented!"
            ),
            _ => throw new NotImplementedException(
                $"TargetDetectionMethod {targetDetectionMethod} not implemented!"
            ),
        };

        candidateGridPositionList.RemoveAll(
            gridPosition => !GridManager.Instance.IsValidGridPosition(gridPosition)
        );

        return candidateGridPositionList;
    }

    public override List<GridPosition> GetValidActionGridPositionList() {
        return GetValidActionGridPositionList(GetInRangeGridPositionList());
    }
}
