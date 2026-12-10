using System;
using System.Collections.Generic;
using UnityEngine;

public class MoveAction : BaseAction {
    private const float STOPPING_DISTANCE = .1f;

    public event EventHandler OnStartedMoving;
    public event EventHandler OnStoppedMoving;

    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float rotateSpeed = 360f;
    [SerializeField] private int maxMoveDistance = 4;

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

    public override List<GridPosition> GetValidActionGridPositionList() {
        List<GridPosition> validActionGridPositionList = new List<GridPosition>();
        GridPosition unitGridPosition = unit.GetGridPosition();

        for (int x = -maxMoveDistance; x <= maxMoveDistance; x++) {
            for (int z = -maxMoveDistance; z <= maxMoveDistance; z++) {
                GridPosition offsetGridPosition = new GridPosition(x, z);

                GridPosition testGridPosition = unitGridPosition + offsetGridPosition;

                if (testGridPosition == unitGridPosition) {
                    continue;
                }

                if (!GridManager.Instance.IsValidGridPosition(testGridPosition)) {
                    continue;
                }

                if (GridManager.Instance.HasAnyUnitOnGridPosition(testGridPosition)) {
                    continue;
                }

                validActionGridPositionList.Add(testGridPosition);
            }
        }

        return validActionGridPositionList;
    }
}
