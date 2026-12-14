using System;

[Serializable]
public class GameGridCell : GridCell {
    public new class OnDataChangedEventArgs : GridCell.OnDataChangedEventArgs {
        public Unit unit;
    }

    private Unit unit;

    public GameGridCell(GridPosition gridPosition, int cellSize) :
        base(gridPosition, cellSize) {
    }

    public void SetUnit(Unit unit) {
        if (this.unit != null) {
            throw new InvalidOperationException(
                $"Cannot set unit at grid object {this} because a unit is already assigned."
            );
        }

        this.unit = unit;

        OnDataChangedInvoke(new OnDataChangedEventArgs {
            unit = unit
        });
    }

    public void ClearUnit() {
        unit = null;

        OnDataChangedInvoke(new OnDataChangedEventArgs {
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
        return $"{base.ToString()}{(unit != null ? $"\n{unit}" : null)}";
    }
}
