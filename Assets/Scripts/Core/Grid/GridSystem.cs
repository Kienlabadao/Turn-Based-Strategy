using System;
using System.Collections.Generic;
using UnityEngine;

public class GridSystem<TGridCell> where TGridCell : GridCell {
    private readonly int width;
    private readonly int height;
    private readonly int cellSize;
    private readonly bool centerAtOrigin;
    private readonly int xOffset;
    private readonly int zOffset;
    private readonly TGridCell[,] gridCellArray;

    public GridSystem(
        int width,
        int height,
        int cellSize,
        Func<GridPosition, int, TGridCell> createGridCell,
        bool centerAtOrigin = false
    ) {
        this.width = width;
        this.height = height;
        this.cellSize = cellSize;
        this.centerAtOrigin = centerAtOrigin;

        xOffset = GetGridOffset(width);
        zOffset = GetGridOffset(height);
        gridCellArray = new TGridCell[width, height];

        int x;
        int z;
        for (int widthIndex = 0; widthIndex < width; widthIndex++) {
            x = widthIndex - xOffset;

            for (int heightIndex = 0; heightIndex < height; heightIndex++) {
                z = heightIndex - zOffset;

                GridPosition gridPosition = new(x, z);

                gridCellArray[widthIndex, heightIndex] = createGridCell(gridPosition, cellSize);
            }
        }
    }

    private int GetGridOffset(int size) {
        return centerAtOrigin ? Mathf.FloorToInt(size / 2f) : 0;
    }

    public void CreateGridObjects(
        GridObject<TGridCell> gridObjectPrefab,
        Transform parent = null
    ) {
        foreach (TGridCell gridCell in gridCellArray) {
            GridPosition gridPosition = gridCell.GetGridPosition();

            GridObject<TGridCell> gridObject = GameObject.Instantiate(
                gridObjectPrefab,
                GetWorldPosition(gridPosition),
                Quaternion.identity,
                parent
            );

            gridObject.name =
                    $"{gridObject.GetType().Name}({gridPosition.x}:{gridPosition.z})(Clone)";

            gridObject.Initialize(GetGridCell(gridPosition));
        }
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

    public TGridCell GetGridCell(GridPosition gridPosition) {
        return gridCellArray[gridPosition.x + xOffset, gridPosition.z + zOffset];
    }

    public TGridCell GetRandomGridCell() {
        return gridCellArray[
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

    public IEnumerable<GridPosition> GetAllGridPositions() {
        for (int x = 0; x < width; x++) {
            for (int z = 0; z < height; z++) {
                yield return new GridPosition(x - xOffset, z - zOffset);
            }
        }
    }

    public int GetCellSize() {
        return cellSize;
    }
}
