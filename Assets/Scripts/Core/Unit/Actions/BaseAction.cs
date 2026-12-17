using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
[RequireComponent(typeof(Unit))]
public abstract partial class BaseAction : MonoBehaviour {
    public static event EventHandler<OnAnyActionStartedEventArgs> OnAnyActionStarted;
    public class OnAnyActionStartedEventArgs : EventArgs {
        public Unit unit;
    }
    public static event EventHandler<OnAnyActionCompletedEventArgs> OnAnyActionCompleted;
    public class OnAnyActionCompletedEventArgs : EventArgs {
        public Unit unit;
    }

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

    public abstract List<GridPosition> GetInRangeGridPositionList();

    public abstract List<GridPosition> GetValidActionGridPositionList();

    public virtual bool IsValidActionGridPosition(GridPosition testGridPosition) {
        return GridManager.Instance.IsValidGridPosition(testGridPosition);
    }

    protected void SetActive(Action onActionComplete) {
        isActive = true;
        this.onActionComplete = onActionComplete;

        OnAnyActionStarted?.Invoke(this, new OnAnyActionStartedEventArgs {
            unit = unit
        });
    }

    protected void SetInactive() {
        isActive = false;
        onActionComplete?.Invoke();

        OnAnyActionCompleted?.Invoke(this, new OnAnyActionCompletedEventArgs {
            unit = unit
        });
    }

    public bool IsActive() {
        return isActive;
    }

    public ActionSO GetActionSO() {
        return actionSO != null ? actionSO : GetActionSORef();
    }
}
