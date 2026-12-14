using System;
using System.Collections.Generic;

[Serializable]
public class PathNode : GridCell {
    [Serializable]
    public class CachedPathData {
        public List<GridPosition> pathList;
        public int pathLength;

        public CachedPathData(List<GridPosition> pathList, int pathLength) {
            this.pathList = pathList;
            this.pathLength = pathLength;
        }
    }

    public new class OnDataChangedEventArgs : GridCell.OnDataChangedEventArgs {
        public int gCost;
        public int hCost;
        public int fCost;
        public PathNode cameFromPathNode;
        public bool isWalkable;
    }

    private int gCost;
    private int hCost;
    private int fCost;
    private PathNode cameFromPathNode;
    private bool isWalkable = true;
    private CachedPathData cachedPathData;

    public PathNode(GridPosition gridPosition, int cellSize) : base(gridPosition, cellSize) {
    }

    public int GetGCost() {
        return gCost;
    }

    public void SetGCost(int gCost) {
        this.gCost = gCost;

        OnDataChangedInvoke(new OnDataChangedEventArgs {
            gCost = gCost,
            hCost = hCost,
            fCost = fCost,
            cameFromPathNode = cameFromPathNode
        });
    }

    public int GetHCost() {
        return hCost;
    }

    public void SetHCost(int hCost) {
        this.hCost = hCost;

        OnDataChangedInvoke(new OnDataChangedEventArgs {
            gCost = gCost,
            hCost = hCost,
            fCost = fCost,
            cameFromPathNode = cameFromPathNode,
            isWalkable = isWalkable
        });
    }

    public int GetFCost() {
        return fCost;
    }

    public void CalculateFCost() {
        fCost = hCost + gCost;

        OnDataChangedInvoke(new OnDataChangedEventArgs {
            gCost = gCost,
            hCost = hCost,
            fCost = fCost,
            cameFromPathNode = cameFromPathNode,
            isWalkable = isWalkable
        });
    }

    public PathNode GetCameFromPathNode() {
        return cameFromPathNode;
    }

    public void SetCameFromPathNode(PathNode cameFromPathNode) {
        this.cameFromPathNode = cameFromPathNode;

        OnDataChangedInvoke(new OnDataChangedEventArgs {
            gCost = gCost,
            hCost = hCost,
            fCost = fCost,
            cameFromPathNode = cameFromPathNode,
            isWalkable = isWalkable
        });
    }

    public void ResetPathNode() {
        gCost = int.MaxValue;
        hCost = 0;
        fCost = hCost + gCost;
        cameFromPathNode = null;

        OnDataChangedInvoke(new OnDataChangedEventArgs {
            gCost = gCost,
            hCost = hCost,
            fCost = fCost,
            cameFromPathNode = cameFromPathNode,
            isWalkable = isWalkable
        });
    }

    public bool IsWalkable() {
        return isWalkable;
    }

    public void SetIsWalkable(bool isWalkable) {
        this.isWalkable = isWalkable;

        OnDataChangedInvoke(new OnDataChangedEventArgs {
            gCost = gCost,
            hCost = hCost,
            fCost = fCost,
            cameFromPathNode = cameFromPathNode,
            isWalkable = isWalkable
        });
    }

    public void SetCachedPathData(CachedPathData cachedPathData) {
        this.cachedPathData = cachedPathData;
    }

    public void ResetCachedPathData() {
        cachedPathData = null;
    }

    public CachedPathData GetCachedPathData() {
        return cachedPathData;
    }
}
