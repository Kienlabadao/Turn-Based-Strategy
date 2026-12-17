using System;
using System.Collections.Generic;
using UnityEngine;

public class MoveAction : BaseAction {
    private const float STOPPING_DISTANCE = .1f;

    private enum MoveMethod {
        Chebyshev,
        Manhattan
    }

    public event EventHandler OnStartedMoving;
    public event EventHandler OnStoppedMoving;

    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float rotateSpeed = 360f;
    [SerializeField] private int maxMoveDistance = 6;
    [SerializeField] private DistanceMetric distanceMetric = DistanceMetric.Chebyshev;

    private List<Vector3> pathfindingNodeList;
    private int currentPositionIndex;

    private void Update() {
        HandleMovement();
    }

    private void HandleMovement() {
        if (!isActive) {
            return;
        }

        GridPosition unitGridPosition = unit.GetGridPosition();
        Vector3 targetPosition = pathfindingNodeList[currentPositionIndex];
        Vector3 moveDirection = (targetPosition - transform.position).normalized;

        // Handle movement
        transform.position += moveSpeed * Time.deltaTime * moveDirection;

        GridPosition newGridPosition = GridManager.Instance.GetGridPosition(transform.position);
        if (newGridPosition != unitGridPosition) {
            unit.SetGridPosition(newGridPosition);
        }

        // Handle rotation
        if (moveDirection != Vector3.zero) {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotateSpeed * Time.deltaTime
            );
        }

        // Checking if movement finished
        if (Vector3.Distance(targetPosition, transform.position) <= STOPPING_DISTANCE) {
            currentPositionIndex++;

            if (currentPositionIndex >= pathfindingNodeList.Count) {
                transform.position = targetPosition;

                GridManager.Instance.SetUnitAtGridPosition(newGridPosition, unit);

                SetInactive();

                OnStoppedMoving?.Invoke(this, EventArgs.Empty);
            }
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
        return GameReferences.GetGameReferencesSO().actionReferencesSO.moveActionSO;
    }

    public override void TakeAction(GridPosition gridPosition, Action onActionComplete) {
        if (!PathfindingManager.Instance.TryGetCachedPathData(
            gridPosition,
            out List<GridPosition> pathGridPositionList,
            out int _
        )) {
            pathGridPositionList = PathfindingManager.Instance.FindPath(
                unit.GetGridPosition(),
                gridPosition,
                distanceMetric,
                out int _
            );
        }

        currentPositionIndex = 0;
        pathfindingNodeList = new();

        foreach (GridPosition pathGridPosition in pathGridPositionList) {
            pathfindingNodeList.Add(GridManager.Instance.GetWorldPosition(pathGridPosition));
        }

        GridManager.Instance.ClearUnitAtGridPosition(unit.GetGridPosition());

        SetActive(onActionComplete);

        OnStartedMoving?.Invoke(this, EventArgs.Empty);
    }

    public override bool IsValidActionGridPosition(GridPosition testGridPosition) {
        if (!base.IsValidActionGridPosition(testGridPosition)) {
            return false;
        }

        if (!PathfindingManager.Instance.IsGridPositionWalkable(testGridPosition)) {
            return false;
        }

        if (GridManager.Instance.HasAnyUnitOnGridPosition(testGridPosition)) {
            return false;
        }

        GridPosition unitGridPosition = unit.GetGridPosition();

        if (!PathfindingManager.Instance.TryGetCachedPathData(
            testGridPosition,
            out List<GridPosition> _,
            out int pathLength
        )) {
            if (!PathfindingManager.Instance.HasPath(
                unitGridPosition,
                testGridPosition,
                distanceMetric,
                out pathLength
            )) {
                return false;
            }
        }

        int maxMoveCost = distanceMetric switch {
            DistanceMetric.Manhattan => maxMoveDistance * PathfindingManager.MOVE_STRAIGHT_COST,
            DistanceMetric.Chebyshev => PathfindingManager.Instance.CalculateDistance(
                unitGridPosition,
                testGridPosition,
                distanceMetric
            ),
            _ => throw new NotImplementedException(
                $"DistanceMetric {distanceMetric} not implemented!"
            ),
        };

        if (pathLength > maxMoveCost) {
            return false;
        }

        return true;
    }

    public override List<GridPosition> GetInRangeGridPositionList() {
        GridPosition unitGridPosition = unit.GetGridPosition();

        List<GridPosition> candidateGridPositionList = distanceMetric switch {
            DistanceMetric.Manhattan => GridPosition.GetGridPositionsInManhattanDistance(
                unitGridPosition,
                maxMoveDistance
            ),
            DistanceMetric.Chebyshev => GridPosition.GetGridPositionsInChebyshevDistance(
                unitGridPosition,
                maxMoveDistance
            ),
            _ => throw new NotImplementedException(
                $"TargetDetectionMethod {distanceMetric} not implemented!"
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
