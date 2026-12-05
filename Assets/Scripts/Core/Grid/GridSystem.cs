using UnityEngine;

public class GridSystem {
    private readonly int width;
    private readonly int height;
    private readonly float cellSize;
    private readonly GridObject[,] gridObjectArray;

    public GridSystem(int width, int height, float cellSize) {
        this.width = width;
        this.height = height;
        this.cellSize = cellSize;

        gridObjectArray = new GridObject[width, height];

        for (int x = 0; x < width; x++) {
            for (int z = 0; z < height; z++) {
                GridPosition gridPosition = new GridPosition(x, z);

                gridObjectArray[x, z] = new GridObject(this, gridPosition);
            }
        }
    }

    public Vector3 GetWorldPosition(GridPosition gridPosition) {
        return new Vector3(gridPosition.x, 0, gridPosition.z) * cellSize;
    }

    public GridPosition GetGridPosition(Vector3 worldPosition) {
        return new GridPosition(
            Mathf.RoundToInt(worldPosition.x / cellSize),
            Mathf.RoundToInt(worldPosition.z / cellSize)
        );
    }

    public GridObject GetGridObject(GridPosition gridPosition) {
        return gridObjectArray[gridPosition.x, gridPosition.z];
    }

    public void CreateDebugObjects(GridDebugObject gridDebugPrefab, Transform parent = null) {
        for (int x = 0; x < width; x++) {
            for (int z = 0; z < height; z++) {
                GridPosition gridPosition = new GridPosition(x, z);

                GridDebugObject gridDebugObject = GameObject.Instantiate(
                    gridDebugPrefab,
                    GetWorldPosition(gridPosition),
                    Quaternion.identity,
                    parent
                );
                gridDebugObject.name =
                    $"{nameof(GridDebugObject)}({gridPosition.x}:{gridPosition.z})(Clone)";

                gridDebugObject.SetGridObject(GetGridObject(gridPosition));
            }
        }
    }


}
