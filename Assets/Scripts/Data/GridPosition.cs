using System;
using System.Collections.Generic;
using UnityEngine;

public struct GridPosition : IEquatable<GridPosition> {
    public int x;
    public int z;

    public GridPosition(int x, int z) {
        this.x = x;
        this.z = z;
    }

    public readonly Vector3 GetVector3() {
        return new Vector3(x, 0f, z);
    }

    public override readonly string ToString() {
        return $"x: {x}; z: {z}";
    }

    public static bool operator ==(GridPosition a, GridPosition b) {
        return a.x == b.x && a.z == b.z;
    }

    public static bool operator !=(GridPosition a, GridPosition b) {
        return !(a == b);
    }

    public static GridPosition operator +(GridPosition a, GridPosition b) {
        return new GridPosition(a.x + b.x, a.z + b.z);
    }

    public static GridPosition operator -(GridPosition a, GridPosition b) {
        return new GridPosition(a.x - b.x, a.z - b.z);
    }

    public static GridPosition operator *(GridPosition a, GridPosition b) {
        return new GridPosition(a.x * b.x, a.z * b.z);
    }

    public override readonly bool Equals(object obj) {
        return obj is GridPosition gridPosition &&
            x == gridPosition.x &&
            z == gridPosition.z;
    }

    public override readonly int GetHashCode() {
        return HashCode.Combine(x, z);
    }

    public readonly bool Equals(GridPosition other) {
        return this == other;
    }

    public static List<GridPosition> GetGridPositionsInChebyshevDistance(
        GridPosition centerGridPosition,
        int maxDistance
    ) {
        List<GridPosition> gridPositionList = new List<GridPosition>();

        for (int x = -maxDistance; x <= maxDistance; x++) {
            for (int z = -maxDistance; z <= maxDistance; z++) {
                GridPosition offsetGridPosition = new GridPosition(x, z);
                GridPosition gridPosition = centerGridPosition + offsetGridPosition;

                gridPositionList.Add(gridPosition);
            }
        }

        return gridPositionList;
    }

    public static List<GridPosition> GetGridPositionsInManhattanDistance(
        GridPosition centerGridPosition,
        int maxDistance
    ) {
        List<GridPosition> gridPositionList = new List<GridPosition>();

        for (int x = -maxDistance; x <= maxDistance; x++) {
            for (int z = -maxDistance; z <= maxDistance; z++) {
                GridPosition offsetGridPosition = new GridPosition(x, z);
                GridPosition gridPosition = centerGridPosition + offsetGridPosition;

                int manhattanDistance = Mathf.Abs(x) + Mathf.Abs(z);
                if (manhattanDistance <= maxDistance) {
                    gridPositionList.Add(gridPosition);
                }
            }
        }

        return gridPositionList;
    }
}
