using System;
using System.Collections.Generic;

public class GridObject {
    public event EventHandler<OnUnitListChangedEventArgs> OnUnitListChanged;
    public class OnUnitListChangedEventArgs : EventArgs {
        public List<Unit> unitList;
    }

    private readonly GridSystem gridSystem;
    private readonly GridPosition gridPosition;
    private List<Unit> unitList;

    public GridObject(GridSystem gridSystem, GridPosition gridPosition) {
        this.gridSystem = gridSystem;
        this.gridPosition = gridPosition;

        unitList = new List<Unit>();
    }

    public GridPosition GetGridPosition() {
        return gridPosition;
    }

    public void AddUnit(Unit unit) {
        unitList.Add(unit);

        OnUnitListChanged?.Invoke(this, new OnUnitListChangedEventArgs {
            unitList = GetUnitList()
        });
    }

    public void RemoveUnit(Unit unit) {
        unitList.Remove(unit);

        OnUnitListChanged?.Invoke(this, new OnUnitListChangedEventArgs {
            unitList = GetUnitList()
        });
    }

    public List<Unit> GetUnitList() {
        return new List<Unit>(unitList);
    }

    public bool HasUnit() {
        return unitList.Count > 0;
    }

    public override string ToString() {
        string unitString = null;
        foreach (Unit unit in unitList) {
            unitString += $"\n{unit}";
        }

        return $"{gridPosition}{unitString}";
    }
}
