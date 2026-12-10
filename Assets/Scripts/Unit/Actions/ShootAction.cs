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

    public event EventHandler OnShootingStarted;
    public event EventHandler OnReloadingStarted;

    [SerializeField] private int maxShootDistance = 4;
    [SerializeField] private float rotateSpeed = 540f;
    [SerializeField] private TargetDetectionMethod targetDetectionMethod = TargetDetectionMethod.Chebyshev;
    [SerializeField] private LayerMask unitLayerMask;
    [SerializeField] private float aimingStateTime = 1f;
    [SerializeField] private float shootingStateTime = .1f;
    [SerializeField] private float reloadingStateTime = .5f;

    private State state = State.None;
    private float stateTimer;
    private Unit targetUnit;
    private Quaternion targetRotation;
    private bool isRotatedToTarget = false;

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
                    }
                } else {
                    stateTimer -= Time.deltaTime;
                }

                break;
            case State.Shooting:
                stateTimer -= Time.deltaTime;

                Shoot();

                break;
            case State.Reloading:
                stateTimer -= Time.deltaTime;

                break;
            default:
                throw new NotImplementedException($"State {state} not implemented!");
        }

        if (stateTimer <= 0f) {
            AdvanceToNextState();
        }
    }

    private void Shoot() {

    }

    private void AdvanceToNextState() {
        switch (state) {
            case State.None:
                state = State.Aiming;

                stateTimer = aimingStateTime;

                break;
            case State.Aiming:
                state = State.Shooting;

                stateTimer = shootingStateTime;

                OnShootingStarted?.Invoke(this, EventArgs.Empty);

                break;
            case State.Shooting:
                state = State.Reloading;

                stateTimer = reloadingStateTime;

                OnReloadingStarted?.Invoke(this, EventArgs.Empty);

                break;
            case State.Reloading:
                state = State.None;

                SetInactive();

                break;
            default:
                throw new NotImplementedException($"State {state} not implemented!");
        }
    }

    private List<GridPosition> GetValidActionGridPositionList(
        List<GridPosition> candidateGridPositionList
    ) {
        List<GridPosition> validActionGridPositionList = new List<GridPosition>();

        foreach (GridPosition testGridPosition in candidateGridPositionList) {
            if (!GridManager.Instance.IsValidGridPosition(testGridPosition)) {
                continue;
            }

            if (GridManager.Instance.TryGetUnitAtGridPosition(
                testGridPosition,
                out Unit targetUnit
            )) {
                if (unit.IsEnemy() != targetUnit.IsEnemy()) {
                    validActionGridPositionList.Add(testGridPosition);
                } else {
                    continue;
                }
            }
        }

        return validActionGridPositionList;
    }

    private List<GridPosition> GetValidActionGridPositionListByPhysicsOverlap() {
        List<GridPosition> validActionGridPositionList = new List<GridPosition>();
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

        isRotatedToTarget = false;

        SetActive(onActionComplete);
        AdvanceToNextState();
    }

    public override List<GridPosition> GetValidActionGridPositionList() {
        List<GridPosition> candidateGridPositionList = new List<GridPosition>();
        GridPosition unitGridPosition = unit.GetGridPosition();

        return targetDetectionMethod switch {
            TargetDetectionMethod.Manhattan => GetValidActionGridPositionList(
                GridPosition.GetGridPositionsInManhattanDistance(
                    unitGridPosition,
                    maxShootDistance
            )),
            TargetDetectionMethod.Chebyshev => GetValidActionGridPositionList(
                GridPosition.GetGridPositionsInChebyshevDistance(
                    unitGridPosition,
                    maxShootDistance
            )),
            TargetDetectionMethod.PhysicsOverlap => GetValidActionGridPositionListByPhysicsOverlap(),
            _ => throw new NotImplementedException(
                $"TargetDetectionMethod {targetDetectionMethod} not implemented!"
            ),
        };
    }
}
