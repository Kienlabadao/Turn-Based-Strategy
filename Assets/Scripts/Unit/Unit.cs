using System;
using UnityEngine;

public class Unit : MonoBehaviour {
    [SerializeField] private bool isEnemy = false;
    [SerializeField] private int actionPointsMax = 2;
    [SerializeField] private SortOrder actionSortOrder = SortOrder.Ascending;

    public static event EventHandler<OnAnyActionPointsChangedEventArgs> OnAnyActionPointsChanged;
    public class OnAnyActionPointsChangedEventArgs : EventArgs {
        public int actionPoints;
    }

    private GridPosition gridPosition;
    private BaseAction[] baseActionArray;
    private ActionSO[] actionSOArray;
    private int actionPoints;

    private void Awake() {
        baseActionArray = GetComponents<BaseAction>();

        actionSOArray = new ActionSO[baseActionArray.Length];
        actionPoints = actionPointsMax;

        for (int i = 0; i < baseActionArray.Length; i++) {
            BaseAction baseAction = baseActionArray[i];

            actionSOArray[i] = baseAction.GetActionSO();
        }

        Array.Sort(actionSOArray, (a, b) => actionSortOrder == SortOrder.Ascending
            ? a.sortOrder.CompareTo(b.sortOrder)
            : b.sortOrder.CompareTo(a.sortOrder)
        );

        // GridManager are set to executed first.
        // And since position are set at default, these codes should run on awake
        gridPosition = GridManager.Instance.GetGridPosition(transform.position);

        GridManager.Instance.SetUnitAtGridPosition(gridPosition, this);
        transform.position = GridManager.Instance.GetWorldPosition(gridPosition);
    }

    private void Start() {
        TurnManager.Instance.OnTurnEnded += TurnManager_OnTurnEnded;
    }

    private void OnDestroy() {
        TurnManager.Instance.OnTurnEnded -= TurnManager_OnTurnEnded;
    }

    private void TurnManager_OnTurnEnded(object sender, TurnManager.OnTurnEndedEventArgs e) {
        if ((IsEnemy() && !e.isPlayerTurn) ||
            (!IsEnemy() && e.isPlayerTurn)
        ) {
            actionPoints = actionPointsMax;

            OnAnyActionPointsChanged?.Invoke(this, new OnAnyActionPointsChangedEventArgs {
                actionPoints = actionPoints
            });
        }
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

    public bool IsValidActionGridPosition(ActionSO actionSO, GridPosition gridPosition) {
        return GetAction(actionSO).IsValidActionGridPosition(gridPosition);
    }

    public ActionSO[] GetActionSOArray() {
        return actionSOArray;
    }

    public GridPosition GetGridPosition() {
        return gridPosition;
    }

    public Vector3 GetWorldPosition() {
        return GridManager.Instance.GetWorldPosition(gridPosition);
    }

    public void SetGridPosition(GridPosition gridPosition) {
        this.gridPosition = gridPosition;
    }

    public int GetActionPoints() {
        return actionPoints;
    }

    public bool IsEnemy() {
        return isEnemy;
    }
}
