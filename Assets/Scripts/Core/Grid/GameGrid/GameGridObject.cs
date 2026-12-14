using System.Collections.Generic;
using UnityEngine;

public class GameGridObject : GridObject<GameGridCell> {
    [SerializeField] private MeshRenderer highlightMeshRenderer;

    private Material highlightMeshRendererMaterial;

    private void Awake() {
        highlightMeshRendererMaterial = highlightMeshRenderer.material;
    }

    private void Start() {
        UnitActionManager.Instance.OnSelectedUnitChanged += UnitActionManager_OnSelectedUnitChanged;
        UnitActionManager.Instance.OnSelectedActionChanged += UnitActionManager_OnSelectedActionChanged;
        UnitActionManager.Instance.OnBusyChanged += UnitActionManager_OnBusyChanged;

        UpdateHighlightVisual(
            UnitActionManager.Instance.GetSelectedUnit(),
            UnitActionManager.Instance.GetSelectedActionSO()
        );

        mainText.gameObject.SetActive(false);
    }

    protected override void OnDestroy() {
        base.OnDestroy();

        UnitActionManager.Instance.OnSelectedUnitChanged -= UnitActionManager_OnSelectedUnitChanged;
        UnitActionManager.Instance.OnSelectedActionChanged -= UnitActionManager_OnSelectedActionChanged;
        UnitActionManager.Instance.OnBusyChanged -= UnitActionManager_OnBusyChanged;
    }

    private void UnitActionManager_OnSelectedUnitChanged(
        object sender,
        UnitActionManager.OnSelectedUnitChangedEventArgs e
    ) {
        UpdateHighlightVisual(e.selectedUnit, e.selectedActionSO);
    }

    private void UnitActionManager_OnSelectedActionChanged(
        object sender,
        UnitActionManager.OnSelectedActionChangedEventArgs e
    ) {
        UpdateHighlightVisual(e.selectedUnit, e.selectedActionSO);
    }

    private void UnitActionManager_OnBusyChanged(
        object sender,
        UnitActionManager.OnBusyChangedEventArgs e
    ) {
        if (e.isBusy) {
            HideHighlightVisual();
        } else {
            UpdateHighlightVisual(
                UnitActionManager.Instance.GetSelectedUnit(),
                UnitActionManager.Instance.GetSelectedActionSO()
            );
        }
    }

    private void UpdateHighlightVisual(
        Unit selectedUnit,
        ActionSO selectedActionSO
    ) {
        if (selectedUnit != null) {
            GridPosition gridPosition = gridCell.GetGridPosition();
            List<GridPosition> inRangeGridPositionList = selectedUnit.GetInRangeGridPositionList(selectedActionSO);
            List<GridPosition> validGridPositionList = selectedUnit.GetValidActionGridPositionList(selectedActionSO);

            if (inRangeGridPositionList.Contains(gridPosition)) {
                if (validGridPositionList.Contains(gridPosition)) {
                    ShowHighlightVisual(selectedActionSO.gridColor);
                } else if (selectedActionSO.highlightInvalidInRangeGrid) {
                    ShowHighlightVisual(selectedActionSO.invalidInRangeGridColor);
                } else {
                    HideHighlightVisual();
                }
            } else {
                HideHighlightVisual();
            }
        } else {
            HideHighlightVisual();
        }
    }

    private void ShowHighlightVisual(Color gridColor) {
        highlightMeshRenderer.gameObject.SetActive(true);

        highlightMeshRendererMaterial.color = gridColor;
    }

    private void HideHighlightVisual() {
        highlightMeshRenderer.gameObject.SetActive(false);
    }

    public override void Initialize(GameGridCell gameGridCell) {
        base.Initialize(gameGridCell);

        int cellSize = gameGridCell.GetCellSize();
        highlightMeshRenderer.transform.localScale = new Vector3(cellSize, cellSize, cellSize);
    }
}
