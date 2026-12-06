using UnityEngine;

public class GridSystem {
    private readonly int width;
    private readonly int height;
    private readonly float cellSize;
    private readonly bool centerAtOrigin;
    private readonly int xOffset;
    private readonly int zOffset;
    private readonly GridObject[,] gridObjectArray;

    public GridSystem(int width, int height, float cellSize, bool centerAtOrigin = false) {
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

                gridObjectArray[widthIndex, heightIndex] = new GridObject(this, gridPosition);
            }
        }
    }

    private int CalculateGridOffset(int size) {
        return centerAtOrigin ? Mathf.FloorToInt(size / 2f) : 0;
    }

    public Vector3 GetWorldPosition(GridPosition gridPosition) {
        return gridPosition.GetVector3() * cellSize;
    }

    public Vector3 GetWorldPosition(GridObject gridObject) {
        return GetWorldPosition(gridObject.GetGridPosition());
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
        return gridObjectArray[Random.Range(0, width), Random.Range(0, height)];
    }

    public void CreateDebugObjects(GridDebugObject gridDebugPrefab, Transform parent = null) {
        foreach (GridObject gridObject in gridObjectArray) {
            GridPosition gridPosition = gridObject.GetGridPosition();

            GridDebugObject gridDebugObject = Object.Instantiate(
                    gridDebugPrefab,
                    GetWorldPosition(gridPosition),
                    Quaternion.identity,
                    parent
                );
            gridDebugObject.name =
                $"{nameof(GridDebugObject)}({gridPosition.x}:{gridPosition.z})(Clone)";

            gridDebugObject.SetGridObject(gridObject);
        }
    }
}
