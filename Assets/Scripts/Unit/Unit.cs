using System;
using UnityEngine;

[RequireComponent(typeof(MoveAction))]
[RequireComponent(typeof(SpinAction))]
public class Unit : MonoBehaviour {
    private MoveAction moveAction;
    private SpinAction spinAction;

    private void Awake() {
        moveAction = GetComponent<MoveAction>();
        spinAction = GetComponent<SpinAction>();
    }

    public void Move(GridPosition gridPosition, Action onActionComplete) {
        moveAction.Move(gridPosition, onActionComplete);
    }

    public void Spin(Action onActionComplete) {
        spinAction.Spin(onActionComplete);
    }

    public bool IsWalking() {
        return moveAction.IsActive();
    }

    public bool IsValidActionGridPosition(GridPosition gridPosition) {
        return moveAction.IsValidActionGridPosition(gridPosition);
    }

    public bool TryMove(GridPosition gridPosition, Action onActionComplete) {
        if (IsValidActionGridPosition(gridPosition)) {
            Move(gridPosition, onActionComplete);

            return true;
        } else {
            return false;
        }
    }
}
