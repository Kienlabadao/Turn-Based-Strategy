using System;
using System.Collections.Generic;
using UnityEngine;

public class MoveAction : BaseAction {
    private const float STOPPING_DISTANCE = .1f;

    private enum TargetDetectionMethod {
        Chebyshev,
        Manhattan
    }

    public event EventHandler OnStartedMoving;
    public event EventHandler OnStoppedMoving;

    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float rotateSpeed = 360f;
    [SerializeField] private int maxMoveDistance = 6;
    [SerializeField] private TargetDetectionMethod targetDetectionMethod = TargetDetectionMethod.Chebyshev;

    private Vector3 targetPosition;

    private void Update() {
        HandleMovement();
    }

    private void HandleMovement() {
        if (!isActive) {
            return;
        }

        GridPosition unitGridPosition = unit.GetGridPosition();
        Vector3 moveDirection = (targetPosition - transform.position).normalized;

        // Handle movement
        transform.position += moveSpeed * Time.deltaTime * moveDirection;

        GridPosition newGridPosition = GridManager.Instance.GetGridPosition(transform.position);
        if (newGridPosition != unitGridPosition) {
            unit.SetGridPosition(newGridPosition);
        }

        // Handle rotation
        Quaternion targetRotation = Quaternion.LookRotation(moveDirection);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotateSpeed * Time.deltaTime
        );

        // Checking if movement finished
        if (Vector3.Distance(targetPosition, transform.position) <= STOPPING_DISTANCE) {
            transform.position = targetPosition;

            GridManager.Instance.SetUnitAtGridPosition(newGridPosition, unit);

            SetInactive();

            OnStoppedMoving?.Invoke(this, EventArgs.Empty);
        }
    }

    private List<GridPosition> GetValidActionGridPositionList(
        List<GridPosition> candidateGridPositionList
    ) {
        List<GridPosition> validActionGridPositionList = new();

        foreach (GridPosition testGridPosition in candidateGridPositionList) {
            if (GridManager.Instance.HasAnyUnitOnGridPosition(testGridPosition)) {
                continue;
            }

            validActionGridPositionList.Add(testGridPosition);
        }

        return validActionGridPositionList;
    }

    protected override ActionSO GetActionSORef() {
        return GameReferences.GetGameReferencesSO().actionReferencesSO.moveActionSO;
    }

    public override void TakeAction(GridPosition gridPosition, Action onActionComplete) {
        targetPosition = GridManager.Instance.GetWorldPosition(gridPosition);

        GridManager.Instance.ClearUnitAtGridPosition(unit.GetGridPosition());

        SetActive(onActionComplete);

        OnStartedMoving?.Invoke(this, EventArgs.Empty);
    }

    public override bool IsValidActionGridPosition(GridPosition gridPosition) {
        return GetValidActionGridPositionList().Contains(gridPosition);
    }

    public override List<GridPosition> GetInRangeGridPositionList() {
        GridPosition unitGridPosition = unit.GetGridPosition();

        List<GridPosition> candidateGridPositionList = targetDetectionMethod switch {
            TargetDetectionMethod.Manhattan => GridPosition.GetGridPositionsInManhattanDistance(
                unitGridPosition,
                maxMoveDistance
            ),
            TargetDetectionMethod.Chebyshev => GridPosition.GetGridPositionsInChebyshevDistance(
                unitGridPosition,
                maxMoveDistance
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
