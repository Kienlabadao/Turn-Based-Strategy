using UnityEngine;

public class GridSystem {
    private readonly int width;
    private readonly int height;
    private readonly int cellSize;
    private readonly bool centerAtOrigin;
    private readonly int xOffset;
    private readonly int zOffset;
    private readonly GridObject[,] gridObjectArray;

    public GridSystem(
        int width,
        int height,
        int cellSize,
        bool centerAtOrigin = false,
        Transform parent = null
    ) {
        this.width = width;
        this.height = height;
        this.cellSize = cellSize;
        this.centerAtOrigin = centerAtOrigin;

        xOffset = CalculateGridOffset(width);
        zOffset = CalculateGridOffset(height);
        gridObjectArray = new GridObject[width, height];

        int x;
        int z;
        for (int widthIndex = 0; widthIndex < width; widthIndex++) {
            x = widthIndex - xOffset;

            for (int heightIndex = 0; heightIndex < height; heightIndex++) {
                z = heightIndex - zOffset;

                GridPosition gridPosition = new GridPosition(x, z);

                gridObjectArray[widthIndex, heightIndex] =
                    GridObject.CreateGridObject(this, gridPosition, parent);
            }
        }
    }

    private int CalculateGridOffset(int size) {
        return centerAtOrigin ? Mathf.FloorToInt(size / 2f) : 0;
    }

    public Vector3 GetWorldPosition(GridPosition gridPosition) {
        return gridPosition.GetVector3() * cellSize;
    }

    public GridPosition GetGridPosition(Vector3 worldPosition) {
        return new GridPosition(
            Mathf.RoundToInt(worldPosition.x / cellSize),
            Mathf.RoundToInt(worldPosition.z / cellSize)
        );
    }

    public GridObject GetGridObject(GridPosition gridPosition) {
        return gridObjectArray[gridPosition.x + xOffset, gridPosition.z + zOffset];
    }

    public GridObject GetRandomGridObject() {
        return gridObjectArray[
            UnityEngine.Random.Range(0, width),
            UnityEngine.Random.Range(0, height)
        ];
    }

    public bool IsValidGridPosition(GridPosition gridPosition) {
        int x = gridPosition.x + xOffset;
        int z = gridPosition.z + zOffset;

        return x >= 0 && x < width &&
               z >= 0 && z < height;
    }

    public int GetCellSize() {
        return cellSize;
    }
}
