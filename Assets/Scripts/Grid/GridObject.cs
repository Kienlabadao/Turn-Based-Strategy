using System;
using UnityEngine;

public class GridObject : MonoBehaviour {
    public event EventHandler<OnUnitChangedEventArgs> OnUnitChanged;
    public class OnUnitChangedEventArgs : EventArgs {
        public Unit unit;
    }

    private GridSystem gridSystem;
    private GridPosition gridPosition;
    private Unit unit;

    public GridPosition GetGridPosition() {
        return gridPosition;
    }

    public int GetCellSize() {
        return gridSystem.GetCellSize();
    }

    public void SetUnit(Unit unit) {
        if (this.unit != null) {
            throw new InvalidOperationException(
                $"Cannot set unit at grid object {this} because a unit is already assigned."
            );
        }

        this.unit = unit;

        OnUnitChanged?.Invoke(this, new OnUnitChangedEventArgs {
            unit = unit
        });
    }

    public void ClearUnit() {
        unit = null;

        OnUnitChanged?.Invoke(this, new OnUnitChangedEventArgs {
            unit = unit
        });
    }

    public Unit GetUnit() {
        return unit;
    }

    public bool HasUnit() {
        return unit != null;
    }

    public override string ToString() {
        return $"{gridPosition}{(unit != null ? $"\n{unit}" : null)}";
    }

    public static GridObject CreateGridObject(
        GridSystem gridSystem,
        GridPosition gridPosition,
        Transform parent = null
    ) {
        GridObject gridObject = Instantiate(
            GameReferences.GetGameReferencesSO().gridObjectPrefab,
            gridSystem.GetWorldPosition(gridPosition),
            Quaternion.identity,
            parent
        );

        gridObject.name = $"{nameof(GridObject)}(x:{gridPosition.x}-z:{gridPosition.z})";
        gridObject.gridSystem = gridSystem;
        gridObject.gridPosition = gridPosition;

        return gridObject;
    }
}
