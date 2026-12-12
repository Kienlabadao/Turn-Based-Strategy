using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GridObjectVisual : MonoBehaviour {
    [SerializeField] private GridObject gridObject;
    [SerializeField] private TextMeshPro textMeshPro;
    [SerializeField] private MeshRenderer highlightMeshRenderer;

    private Material highlightMeshRendererMaterial;

    private void Awake() {
        gridObject.OnUnitChanged += GridObject_OnUnitChanged;

        highlightMeshRendererMaterial = highlightMeshRenderer.material;
    }

    private void Start() {
        UnitActionManager.Instance.OnSelectedUnitChanged += UnitActionManager_OnSelectedUnitChanged;
        UnitActionManager.Instance.OnSelectedActionChanged += UnitActionManager_OnSelectedActionChanged;
        UnitActionManager.Instance.OnBusyChanged += UnitActionManager_OnBusyChanged;

        int cellSize = gridObject.GetCellSize();
        float textTransformSize = cellSize - ((cellSize / 10f) * 2f);

        textMeshPro.rectTransform.sizeDelta = new Vector2(textTransformSize, textTransformSize);
        highlightMeshRenderer.transform.localScale = new Vector3(cellSize, cellSize, cellSize);

        UpdateText();
        UpdateHighlightVisual(
            UnitActionManager.Instance.GetSelectedUnit(),
            UnitActionManager.Instance.GetSelectedActionSO()
        );
    }

    private void OnDestroy() {
        gridObject.OnUnitChanged -= GridObject_OnUnitChanged;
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

    private void GridObject_OnUnitChanged(object sender, GridObject.OnUnitChangedEventArgs e) {
        UpdateText();
    }

    private void UpdateText() {
        textMeshPro.text = gridObject.ToString();
    }

    private void UpdateHighlightVisual(
        Unit selectedUnit,
        ActionSO selectedActionSO
    ) {
        if (selectedUnit != null) {
            GridPosition gridPosition = gridObject.GetGridPosition();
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
}
