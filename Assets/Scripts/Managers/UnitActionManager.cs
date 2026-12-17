using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[AutoStaticsCleanup]
public partial class UnitActionManager : MonoBehaviour {
    public static UnitActionManager Instance { get; private set; }

    public event EventHandler<OnSelectedUnitChangedEventArgs> OnSelectedUnitChanged;
    public class OnSelectedUnitChangedEventArgs : EventArgs {
        public Unit selectedUnit;
        public ActionSO selectedActionSO;
    }
    public event EventHandler<OnSelectedActionChangedEventArgs> OnSelectedActionChanged;
    public class OnSelectedActionChangedEventArgs : EventArgs {
        public Unit selectedUnit;
        public ActionSO selectedActionSO;
    }
    public event EventHandler<OnBusyChangedEventArgs> OnBusyChanged;
    public class OnBusyChangedEventArgs : EventArgs {
        public bool isBusy;
    }

    [SerializeField] private ActionReferencesSO actionReferencesSO;
    [SerializeField] private Unit defaultSelectedUnit;

    private Unit selectedUnit;
    private ActionSO selectedActionSO;
    private bool isBusy = false;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Debug.LogError($"There is more than one UnitActionManager instance! {transform} - {Instance}");
            Destroy(gameObject);
            return;
        }
        Instance = this;

        BaseAction.OnAnyActionStarted += BaseAction_OnAnyActionStarted;

        selectedUnit = defaultSelectedUnit;
        selectedActionSO = selectedUnit != null ?
            selectedUnit.GetActionSOArray()[0] :
            null;
    }

    private void Start() {
        TurnManager.Instance.OnTurnEnded += TurnManager_OnTurnEnded;
    }

    private void Update() {
        if (isBusy) {
            return;
        }

        if (!TurnManager.Instance.IsPlayerTurn()) {
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame &&
            !EventSystem.current.IsPointerOverGameObject()
        ) {
            if (TryHandleUnitSelection()) {
                return;
            }

            if (TryHandleSelectedAction()) {
                return;
            }
        }
    }

    private void OnDestroy() {
        BaseAction.OnAnyActionStarted -= BaseAction_OnAnyActionStarted;
        TurnManager.Instance.OnTurnEnded -= TurnManager_OnTurnEnded;
    }

    private void BaseAction_OnAnyActionStarted(object sender, BaseAction.OnAnyActionStartedEventArgs e) {
        PathfindingManager.Instance.ClearAllCachedPathLists();
    }

    private void TurnManager_OnTurnEnded(object sender, TurnManager.OnTurnEndedEventArgs e) {
        SetSelectedUnit(null);
    }

    private bool TryHandleUnitSelection() {
        if (PointerHandler.Instance.TryGetUnit(out Unit unit) &&
            !unit.IsEnemy() &&
            unit != selectedUnit
        ) {
            SetSelectedUnit(unit);

            return true;
        } else {
            return false;
        }
    }

    private bool TryHandleSelectedAction() {
        if (selectedUnit != null &&
            PointerHandler.Instance.TryGetPositionOnFloor(out Vector3 position)
        ) {
            GridPosition gridPosition = GridManager.Instance.GetGridPosition(position);

            if (selectedUnit.IsValidActionGridPosition(selectedActionSO, gridPosition)) {
                if (selectedUnit.TrySpendActionPointsToTakeAction(
                    selectedActionSO,
                    gridPosition,
                    SetIdle
                )) {
                    SetBusy();

                    return true;
                }
            }

            return false;
        } else {
            return false;
        }
    }

    private void SetSelectedUnit(Unit selectedUnit) {
        this.selectedUnit = selectedUnit;

        PathfindingManager.Instance.ClearAllCachedPathLists();

        SetSelectedActionSO(
            selectedUnit != null ?
            selectedUnit.GetActionSOArray()[0] :
            null
        );

        OnSelectedUnitChanged?.Invoke(this, new OnSelectedUnitChangedEventArgs {
            selectedUnit = selectedUnit,
            selectedActionSO = selectedActionSO
        });
    }

    public void SetSelectedActionSO(ActionSO selectedActionSO) {
        this.selectedActionSO = selectedActionSO;

        OnSelectedActionChanged?.Invoke(this, new OnSelectedActionChangedEventArgs {
            selectedUnit = selectedUnit,
            selectedActionSO = selectedActionSO
        });
    }

    private void SetBusy() {
        isBusy = true;

        OnBusyChanged?.Invoke(this, new OnBusyChangedEventArgs {
            isBusy = isBusy
        });
    }

    private void SetIdle() {
        isBusy = false;

        OnBusyChanged?.Invoke(this, new OnBusyChangedEventArgs {
            isBusy = isBusy
        });
    }

    public Unit GetSelectedUnit() {
        return selectedUnit;
    }

    public ActionSO GetSelectedActionSO() {
        return selectedActionSO;
    }
}
