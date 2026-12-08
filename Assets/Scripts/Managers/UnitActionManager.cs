using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class UnitActionManager : MonoBehaviour {
    public static UnitActionManager Instance { get; private set; }

    public event EventHandler<OnSelectedUnitChangedEventArgs> OnSelectedUnitChanged;
    public class OnSelectedUnitChangedEventArgs : EventArgs {
        public Unit selectedUnit;
    }

    [SerializeField] private Unit selectedUnit;

    private bool isBusy = false;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Debug.LogError($"There is more than one UnitActionManager instance! {transform} - {Instance}");
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Update() {
        if (isBusy) {
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame) {
            if (!TryHandleUnitSelection()) {
                if (selectedUnit != null &&
                    PointerHandler.Instance.TryGetPositionOnFloor(out Vector3 position)
                ) {
                    SetBusy();

                    GridPosition gridPosition = GridManager.Instance.GetGridPosition(position);

                    selectedUnit.TryMove(gridPosition, SetIdle);
                }
            }
        }

        if (Mouse.current.rightButton.wasPressedThisFrame) {
            if (selectedUnit) {
                SetBusy();

                selectedUnit.Spin(SetIdle);
            }
        }
    }

    private bool TryHandleUnitSelection() {
        if (PointerHandler.Instance.TryGetUnit(out Unit unit)) {
            SetSelectedUnit(unit);

            return true;
        } else {
            return false;
        }
    }

    private void SetSelectedUnit(Unit selectedUnit) {
        this.selectedUnit = selectedUnit;

        OnSelectedUnitChanged?.Invoke(this, new OnSelectedUnitChangedEventArgs {
            selectedUnit = selectedUnit
        });
    }

    private void SetBusy() {
        isBusy = true;
    }

    private void SetIdle() {
        isBusy = false;
    }

    public Unit GetSelectedUnit() {
        return selectedUnit;
    }
}
