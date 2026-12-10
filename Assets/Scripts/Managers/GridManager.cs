using UnityEngine;

public class GridManager : MonoBehaviour {
    public static GridManager Instance { get; private set; }

    [SerializeField] private int width = 10;
    [SerializeField] private int height = 10;
    [SerializeField] private int cellSize = 2;
    [SerializeField] private bool centerAtOrigin = false;
    [SerializeField] private GridObjectVisual gridDebugObject;

    private GridSystem gridSystem;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Debug.LogError($"There is more than one GridManager instance! {transform} - {Instance}");
            Destroy(gameObject);
            return;
        }
        Instance = this;

        gridSystem = new GridSystem(width, height, cellSize, centerAtOrigin, transform);
    }

    public GridPosition GetGridPosition(Vector3 worldPosition) {
        return gridSystem.GetGridPosition(worldPosition);
    }

    public void SetUnitAtGridPosition(GridPosition gridPosition, Unit unit) {
        gridSystem.GetGridObject(gridPosition).SetUnit(unit);
    }

    public Unit GetUnitAtGridPosition(GridPosition gridPosition) {
        return gridSystem.GetGridObject(gridPosition).GetUnit();
    }

    public bool TryGetUnitAtGridPosition(GridPosition gridPosition, out Unit unit) {
        unit = GetUnitAtGridPosition(gridPosition);

        return unit != null;
    }

    public void ClearUnitAtGridPosition(GridPosition gridPosition) {
        gridSystem.GetGridObject(gridPosition).ClearUnit();
    }

    public Vector3 GetWorldPosition(GridPosition gridPosition) {
        return gridSystem.GetWorldPosition(gridPosition);
    }

    public bool IsValidGridPosition(GridPosition gridPosition) {
        return gridSystem.IsValidGridPosition(gridPosition);
    }

    public bool HasAnyUnitOnGridPosition(GridPosition gridPosition) {
        return gridSystem.GetGridObject(gridPosition).HasUnit();
    }

    public void MoveUnitGridPosition(
        Unit unit,
        GridPosition fromGridPosition,
        GridPosition toGridPosition
    ) {
        ClearUnitAtGridPosition(fromGridPosition);
        SetUnitAtGridPosition(toGridPosition, unit);
    }
}
