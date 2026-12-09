using System;
using UnityEngine;

[RequireComponent(typeof(MoveAction))]
public class Unit : MonoBehaviour {
    [SerializeField] private int actionPointsMax = 2;

    public static event EventHandler<OnAnyActionPointsChangedEventArgs> OnAnyActionPointsChanged;
    public class OnAnyActionPointsChangedEventArgs : EventArgs {
        public int actionPoints;
    }

    private MoveAction moveAction;
    private BaseAction[] baseActionArray;
    private ActionSO[] actionSOArray;
    private int actionPoints;

    private void Awake() {
        moveAction = GetComponent<MoveAction>();
        baseActionArray = GetComponents<BaseAction>();

        actionSOArray = new ActionSO[baseActionArray.Length];
        actionPoints = actionPointsMax;

        for (int i = 0; i < baseActionArray.Length; i++) {
            actionSOArray[i] = baseActionArray[i].GetActionSO();
        }
    }

    private void Start() {
        TurnManager.Instance.OnNewTurn += TurnManager_OnNewTurn;
    }

    private void OnDestroy() {
        TurnManager.Instance.OnNewTurn -= TurnManager_OnNewTurn;
    }

    private void TurnManager_OnNewTurn(object sender, TurnManager.OnNewTurnEventArgs e) {
        actionPoints = actionPointsMax;

        OnAnyActionPointsChanged?.Invoke(this, new OnAnyActionPointsChangedEventArgs {
            actionPoints = actionPoints
        });
    }

    private BaseAction GetAction(ActionSO actionSO) {
        foreach (BaseAction baseAction in baseActionArray) {
            if (baseAction.GetActionSO() == actionSO) {
                return baseAction;
            }
        }

        Debug.LogError($"Unit does not have an action associated with {actionSO.name}.");

        return null;
    }

    private void SpendActionPoints(int amount) {
        actionPoints -= amount;

        OnAnyActionPointsChanged?.Invoke(this, new OnAnyActionPointsChangedEventArgs {
            actionPoints = actionPoints
        });
    }

    public bool HasEnoughActionPoints(ActionSO actionSO) {
        return actionPoints >= actionSO.baseActionPointsCost;
    }

    public void TakeAction(ActionSO actionSO, GridPosition gridPosition, Action onActionComplete) {
        GetAction(actionSO).TakeAction(gridPosition, onActionComplete);
    }

    public bool TrySpendActionPointsToTakeAction(
        ActionSO actionSO,
        GridPosition gridPosition,
        Action onActionComplete
    ) {
        if (HasEnoughActionPoints(actionSO)) {
            SpendActionPoints(actionSO.baseActionPointsCost);

            TakeAction(actionSO, gridPosition, onActionComplete);

            return true;
        } else {
            return false;
        }
    }

    public bool IsWalking() {
        return moveAction.IsActive();
    }

    public bool IsValidActionGridPosition(ActionSO actionSO, GridPosition gridPosition) {
        return GetAction(actionSO).IsValidActionGridPosition(gridPosition);
    }

    public ActionSO[] GetActionSOArray() {
        return actionSOArray;
    }

    public GridPosition GetGridPosition() {
        return moveAction.GetGridPosition();
    }

    public int GetActionPoints() {
        return actionPoints;
    }
}
