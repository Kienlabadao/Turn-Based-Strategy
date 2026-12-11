using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Unit))]
public abstract class BaseAction : MonoBehaviour {
    protected Unit unit;
    protected bool isActive = false;
    protected Action onActionComplete;
    protected ActionSO actionSO;

    protected virtual void Awake() {
        unit = GetComponent<Unit>();
        actionSO = GetActionSORef();
    }

    protected abstract ActionSO GetActionSORef();

    public abstract void TakeAction(GridPosition gridPosition, Action onActionComplete);

    public abstract List<GridPosition> GetValidActionGridPositionList();

    public virtual bool IsValidActionGridPosition(GridPosition gridPosition) {
        return GetValidActionGridPositionList().Contains(gridPosition);
    }

    protected void SetActive(Action onActionComplete) {
        isActive = true;
        this.onActionComplete = onActionComplete;
    }

    protected void SetInactive() {
        isActive = false;
        onActionComplete?.Invoke();
    }

    public bool IsActive() {
        return isActive;
    }

    public ActionSO GetActionSO() {
        return actionSO != null ? actionSO : GetActionSORef();
    }
}
