using System;

[Serializable]
public class GridCell {
    public event EventHandler<OnDataChangedEventArgs> OnDataChanged;
    public class OnDataChangedEventArgs : EventArgs {
    }

    protected GridPosition gridPosition;
    protected int cellSize;

    public GridCell(GridPosition gridPosition, int cellSize) {
        this.gridPosition = gridPosition;
        this.cellSize = cellSize;
    }

    protected void OnDataChangedInvoke(OnDataChangedEventArgs eventArgs) {
        OnDataChanged?.Invoke(this, eventArgs);
    }

    public GridPosition GetGridPosition() {
        return gridPosition;
    }

    public int GetCellSize() {
        return cellSize;
    }

    public override string ToString() {
        return $"{gridPosition}";
    }
}
