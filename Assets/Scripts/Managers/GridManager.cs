using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class GridManager : MonoBehaviour {
    public static GridManager Instance { get; private set; }

    [SerializeField] private GameGridObject gameGridObjectPrefab;
    [SerializeField] private int width = 10;
    [SerializeField] private int height = 10;
    [SerializeField] private int cellSize = 2;
    [SerializeField] private bool centerAtOrigin = false;

    private GridSystem<GameGridCell> gameGridSystem;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Debug.LogError($"There is more than one GridManager instance! {transform} - {Instance}");
            Destroy(gameObject);
            return;
        }
        Instance = this;

        gameGridSystem = new GridSystem<GameGridCell>(
            width,
            height,
            cellSize,
            (gridPosition, cellSize)
            => new GameGridCell(gridPosition, cellSize),
            centerAtOrigin
        );

        gameGridSystem.CreateGridObjects(gameGridObjectPrefab, transform);
    }

    private void Start() {
        PathfindingManager.Instance.Initialize(width, height, cellSize, centerAtOrigin);
    }

    public GridPosition GetGridPosition(Vector3 worldPosition) {
        return gameGridSystem.GetGridPosition(worldPosition);
    }

    public void SetUnitAtGridPosition(GridPosition gridPosition, Unit unit) {
        gameGridSystem.GetGridCell(gridPosition).SetUnit(unit);
    }

    public Unit GetUnitAtGridPosition(GridPosition gridPosition) {
        return gameGridSystem.GetGridCell(gridPosition).GetUnit();
    }

    public bool TryGetUnitAtGridPosition(GridPosition gridPosition, out Unit unit) {
        unit = GetUnitAtGridPosition(gridPosition);

        return unit != null;
    }

    public void ClearUnitAtGridPosition(GridPosition gridPosition) {
        gameGridSystem.GetGridCell(gridPosition).ClearUnit();
    }

    public Vector3 GetWorldPosition(GridPosition gridPosition) {
        return gameGridSystem.GetWorldPosition(gridPosition);
    }

    public bool IsValidGridPosition(GridPosition gridPosition) {
        return gameGridSystem.IsValidGridPosition(gridPosition);
    }

    public bool HasAnyUnitOnGridPosition(GridPosition gridPosition) {
        return gameGridSystem.GetGridCell(gridPosition).HasUnit();
    }

    public void MoveUnitGridPosition(
        Unit unit,
        GridPosition fromGridPosition,
        GridPosition toGridPosition
    ) {
        ClearUnitAtGridPosition(fromGridPosition);
        SetUnitAtGridPosition(toGridPosition, unit);
    }

    public int GetCellSize() {
        return cellSize;
    }
}
