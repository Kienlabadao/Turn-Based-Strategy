using System;
using System.Collections.Generic;
using UnityEngine;

public class GridObject : MonoBehaviour {
    public event EventHandler<OnUnitListChangedEventArgs> OnUnitListChanged;
    public class OnUnitListChangedEventArgs : EventArgs {
        public List<Unit> unitList;
    }

    private GridSystem gridSystem;
    private GridPosition gridPosition;
    private List<Unit> unitList;

    private void Awake() {
        unitList = new List<Unit>();
    }

    public GridPosition GetGridPosition() {
        return gridPosition;
    }

    public int GetCellSize() {
        return gridSystem.GetCellSize();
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

    public static GridObject CreateGridObject(
        GridSystem gridSystem,
        GridPosition gridPosition,
        Transform parent = null
    ) {
        GridObject gridObject = Instantiate(
            SpawnDatabase.GetSpawnDatabaseSO().gridObjectPrefab,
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
