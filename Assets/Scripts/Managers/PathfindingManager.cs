using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class PathfindingManager : MonoBehaviour {
    public static PathfindingManager Instance { get; private set; }

    private const float RAYCAST_OFFSET_DISTANCE = .5f;
    public const int NO_PATH_LENGTH = int.MaxValue;
    public const int MOVE_STRAIGHT_COST = 10;
    public const int MOVE_DIAGONAL_COST = 14;

    [SerializeField] private PathNodeGridObject pathNodeGridObjectPrefab;
    [SerializeField] private LayerMask obstaclesLayerMask;
    [SerializeField] private bool displayDebug = false;
    [SerializeField] private bool canUnitBlockMovement = true;

    private GridSystem<PathNode> pathNodeGridSystem;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Debug.LogError($"There is more than one GridManager instance! {transform} - {Instance}");
            Destroy(gameObject);
            return;
        }
        Instance = this;

        Unit.OnAnyUnitDead += Unit_OnAnyUnitDead;
    }

    private void OnDestroy() {
        Unit.OnAnyUnitDead -= Unit_OnAnyUnitDead;
    }

    private void Unit_OnAnyUnitDead(object sender, EventArgs e) {
        GetUnitPathNode(sender as Unit).SetIsWalkable(true);
    }

    private List<PathNode> GetNeighbourPathNodeList(PathNode currentNode) {
        List<PathNode> neighbourPathNodeList = new();

        GridPosition gridPosition = currentNode.GetGridPosition();
        int gridPositionX = gridPosition.x;
        int gridPositionZ = gridPosition.z;

        for (int x = gridPositionX - 1; x <= gridPositionX + 1; x++) {
            for (int z = gridPositionZ - 1; z <= gridPositionZ + 1; z++) {
                if (x == gridPositionX && z == gridPositionZ) {
                    continue;
                }

                if (!pathNodeGridSystem.IsValidGridPosition(new(x, z))) {
                    continue;
                }

                neighbourPathNodeList.Add(GetPathNode(x, z));
            }
        }

        return neighbourPathNodeList;
    }

    private PathNode GetPathNode(int x, int z) {
        return pathNodeGridSystem.GetGridCell(new GridPosition(x, z));
    }

    private PathNode GetUnitPathNode(Unit unit) {
        GridPosition unitGridPosition = unit.GetGridPosition();

        return pathNodeGridSystem.GetGridCell(unitGridPosition);
    }

    private List<GridPosition> CalculatePath(PathNode endNode, int pathLength) {
        List<GridPosition> pathNodeList = new();
        PathNode currentPathNode = endNode;

        while (currentPathNode != null) {
            pathNodeList.Add(currentPathNode.GetGridPosition());

            currentPathNode = currentPathNode.GetCameFromPathNode();
        }

        pathNodeList.Reverse();

        endNode.SetCachedPathData(new PathNode.CachedPathData(pathNodeList, pathLength));

        return pathNodeList;
    }

    private PathNode GetLowestCostPathNode(List<PathNode> pathNodeList) {
        PathNode lowestCostPathNode = pathNodeList[0];

        foreach (PathNode pathNode in pathNodeList) {
            if (pathNode.GetFCost() < lowestCostPathNode.GetFCost()) {
                lowestCostPathNode = pathNode;
            }
        }

        return lowestCostPathNode;
    }

    public List<GridPosition> FindPath(
        GridPosition startGridPosition,
        GridPosition endGridPosition,
        DistanceMetric distanceMetric,
        out int pathLength
    ) {
        List<PathNode> openList = new();
        List<PathNode> closedList = new();
        pathLength = NO_PATH_LENGTH;

        if (canUnitBlockMovement) {
            foreach (Unit unit in UnitManager.Instance.GetUnitList()) {
                PathNode unitPathNode = GetUnitPathNode(unit);

                if (unit.GetGridPosition() != startGridPosition) {
                    unitPathNode.SetIsWalkable(false);
                    closedList.Add(unitPathNode);
                } else {
                    unitPathNode.SetIsWalkable(true);
                }
            }
        }

        PathNode startNode = pathNodeGridSystem.GetGridCell(startGridPosition);
        if (!startNode.IsWalkable()) {
            return null;
        }

        PathNode endNode = pathNodeGridSystem.GetGridCell(endGridPosition);
        if (!endNode.IsWalkable()) {
            return null;
        }

        openList.Add(startNode);

        foreach (GridPosition gridPosition in pathNodeGridSystem.GetAllGridPositions()) {
            PathNode pathNode = pathNodeGridSystem.GetGridCell(gridPosition);

            pathNode.ResetPathNode();
        }

        startNode.SetGCost(0);
        startNode.SetHCost(CalculateDistance(startGridPosition, endGridPosition, distanceMetric));
        startNode.CalculateFCost();

        while (openList.Count > 0) {
            PathNode currentNode = GetLowestCostPathNode(openList);

            if (currentNode == endNode) {
                pathLength = endNode.GetFCost();

                return CalculatePath(endNode, pathLength);
            }

            openList.Remove(currentNode);
            closedList.Add(currentNode);

            foreach (PathNode neighbourPathNode in GetNeighbourPathNodeList(currentNode)) {
                if (closedList.Contains(neighbourPathNode)) {
                    continue;
                }

                if (!neighbourPathNode.IsWalkable()) {
                    closedList.Add(currentNode);
                    continue;
                }

                int tentativeGCost = currentNode.GetGCost() + CalculateDistance(
                    currentNode.GetGridPosition(),
                    neighbourPathNode.GetGridPosition(),
                    distanceMetric
                );

                if (tentativeGCost < neighbourPathNode.GetGCost()) {
                    neighbourPathNode.SetCameFromPathNode(currentNode);
                    neighbourPathNode.SetGCost(tentativeGCost);
                    neighbourPathNode.SetHCost(CalculateDistance(
                        neighbourPathNode.GetGridPosition(),
                        endGridPosition,
                        distanceMetric
                    ));
                    neighbourPathNode.CalculateFCost();

                    if (!openList.Contains(neighbourPathNode)) {
                        openList.Add(neighbourPathNode);
                    }
                }
            }
        }

        // No path found
        return null;
    }

    public bool HasPath(
        GridPosition startGridPosition,
        GridPosition endGridPosition,
        DistanceMetric distanceMetric,
        out int pathLength
    ) {
        return FindPath(startGridPosition, endGridPosition, distanceMetric, out pathLength) != null;
    }

    public bool IsGridPositionWalkable(GridPosition gridPosition) {
        return GetPathNode(gridPosition.x, gridPosition.z).IsWalkable();
    }

    public void SetPathNodeIsWalkable(GridPosition gridPosition, bool isWalkable) {
        GetPathNode(gridPosition.x, gridPosition.z).SetIsWalkable(isWalkable);
    }

    public int CalculateDistance(
        GridPosition gridPositionA,
        GridPosition gridPositionB,
        DistanceMetric distanceMetric
    ) {
        GridPosition gridPositionDistance = gridPositionA - gridPositionB;

        int xDistance = Mathf.Abs(gridPositionDistance.x);
        int zDistance = Mathf.Abs(gridPositionDistance.z);
        int diagonalMoveCount = Mathf.Min(xDistance, zDistance);
        int cardinalMoveCount = Mathf.Abs(xDistance - zDistance);

        return distanceMetric switch {
            DistanceMetric.Manhattan => (diagonalMoveCount + cardinalMoveCount) * MOVE_STRAIGHT_COST,
            DistanceMetric.Chebyshev => MOVE_DIAGONAL_COST * diagonalMoveCount +
                MOVE_STRAIGHT_COST * cardinalMoveCount,
            _ => throw new NotImplementedException(
                $"DistanceMetric {distanceMetric} not implemented!"
            ),
        };
    }

    public void ClearAllCachedPathLists() {
        if (pathNodeGridObjectPrefab == null) {
            return; //prevents race conditions
        }

        foreach (GridPosition gridPosition in pathNodeGridSystem.GetAllGridPositions()) {
            pathNodeGridSystem.GetGridCell(gridPosition).ResetCachedPathData();
        }
    }

    public bool TryGetCachedPathData(
        GridPosition gridPosition,
        out List<GridPosition> cachedPathList,
        out int pathLength
    ) {
        PathNode.CachedPathData cachedPathData =
            pathNodeGridSystem.GetGridCell(gridPosition).GetCachedPathData();

        if (cachedPathData != null) {
            cachedPathList = cachedPathData.pathList;
            pathLength = cachedPathData.pathLength;

            return cachedPathList != null && cachedPathList.Count > 0;
        } else {
            cachedPathList = null;
            pathLength = NO_PATH_LENGTH;

            return false;
        }
    }

    public void Initialize(int width, int height, int cellSize, bool centerAtOrigin) {
        pathNodeGridSystem = new GridSystem<PathNode>(
            width,
            height,
            cellSize,
            (gridPosition, cellSize)
            => new PathNode(gridPosition, cellSize),
            centerAtOrigin
        );

        if (displayDebug) {
            pathNodeGridSystem.CreateGridObjects(pathNodeGridObjectPrefab, transform);
        }

        foreach (GridPosition gridPosition in pathNodeGridSystem.GetAllGridPositions()) {
            Vector3 worldPosition = pathNodeGridSystem.GetWorldPosition(gridPosition);
            Vector3 originPosition = worldPosition + Vector3.down * RAYCAST_OFFSET_DISTANCE;

            SetPathNodeIsWalkable(gridPosition, !Physics.Raycast(
                originPosition,
                Vector3.up,
                RAYCAST_OFFSET_DISTANCE * 2,
                obstaclesLayerMask
            ));
        }
    }
}
