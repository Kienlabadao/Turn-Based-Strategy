using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Unit))]
public class MoveAction : BaseAction {
    private const float STOPPING_DISTANCE = .1f;

    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float rotateSpeed = 360f;
    [SerializeField] private int maxMoveDistance = 4;

    private Vector3 targetPosition;
    private GridPosition gridPosition;

    protected override void Awake() {
        base.Awake();

        // GridManager are set to executed first.
        // And since position are set at default, these codes should run on awake
        gridPosition = GridManager.Instance.GetGridPosition(transform.position);

        GridManager.Instance.SetUnitAtGridPosition(gridPosition, unit);
        transform.position = GridManager.Instance.GetWorldPosition(gridPosition);
    }

    private void Update() {
        HandleMovement();
    }

    private void HandleMovement() {
        if (!isActive) {
            return;
        }

        Vector3 moveDirection = (targetPosition - transform.position).normalized;

        transform.position += moveSpeed * Time.deltaTime * moveDirection;

        Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotateSpeed * Time.deltaTime
        );

        GridPosition newGridPosition = GridManager.Instance.GetGridPosition(transform.position);
        if (newGridPosition != gridPosition) {
            GridManager.Instance.MoveUnitGridPosition(unit, gridPosition, newGridPosition);

            gridPosition = newGridPosition;
        }

        if (Vector3.Distance(targetPosition, transform.position) <= STOPPING_DISTANCE) {
            transform.position = targetPosition;

            SetInactive();
        }
    }

    protected override ActionSO GetActionSORef() {
        return GameReferences.GetGameReferencesSO().actionReferencesSO.moveActionSO;
    }

    public override void TakeAction(GridPosition gridPosition, Action onActionComplete) {
        this.targetPosition = GridManager.Instance.GetWorldPosition(gridPosition);

        SetActive(onActionComplete);
    }

    public override bool IsValidActionGridPosition(GridPosition gridPosition) {
        return GetValidActionGridPositionList().Contains(gridPosition);
    }

    public override List<GridPosition> GetValidActionGridPositionList() {
        List<GridPosition> validActionGridPositionList = new List<GridPosition>();

        for (int x = -maxMoveDistance; x <= maxMoveDistance; x++) {
            for (int z = -maxMoveDistance; z <= maxMoveDistance; z++) {
                GridPosition offsetGridPosition = new GridPosition(x, z);

                GridPosition testGridPosition = gridPosition + offsetGridPosition;

                if (testGridPosition == gridPosition) {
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

    public GridPosition GetGridPosition() {
        return gridPosition;
    }
}
