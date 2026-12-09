using TMPro;
using UnityEngine;

public class GridObjectVisual : MonoBehaviour {
    [SerializeField] private GridObject gridObject;
    [SerializeField] private TextMeshPro textMeshPro;
    [SerializeField] private Transform highlightTransform;

    private void Awake() {
        gridObject.OnUnitListChanged += GridObject_OnUnitListChanged;
    }

    private void Start() {
        UnitActionManager.Instance.OnSelectedUnitChanged += UnitActionManager_OnSelectedUnitChanged;
        UnitActionManager.Instance.OnSelectedActionChanged += UnitActionManager_OnSelectedActionChanged;
        UnitActionManager.Instance.OnBusyChanged += UnitActionManager_OnBusyChanged;

        int cellSize = gridObject.GetCellSize();
        float textTransformSize = cellSize - ((cellSize / 10f) * 2f);

        textMeshPro.rectTransform.sizeDelta = new Vector2(textTransformSize, textTransformSize);
        highlightTransform.localScale = new Vector3(cellSize, cellSize, cellSize);

        UpdateText();
        UpdateHighlightVisual(
            UnitActionManager.Instance.GetSelectedUnit(),
            UnitActionManager.Instance.GetSelectedActionSO()
        );
    }

    private void OnDestroy() {
        gridObject.OnUnitListChanged -= GridObject_OnUnitListChanged;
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

    private void GridObject_OnUnitListChanged(object sender, GridObject.OnUnitListChangedEventArgs e) {
        UpdateText();
    }

    private void UpdateText() {
        textMeshPro.text = gridObject.ToString();
    }

    private void UpdateHighlightVisual(Unit selectedUnit, ActionSO selectedActionSO) {
        if (selectedUnit != null && selectedUnit.IsValidActionGridPosition(
            selectedActionSO, gridObject.GetGridPosition()
        )) {
            ShowHighlightVisual();
        } else {
            HideHighlightVisual();
        }
    }

    private void ShowHighlightVisual() {
        highlightTransform.gameObject.SetActive(true);
    }

    private void HideHighlightVisual() {
        highlightTransform.gameObject.SetActive(false);
    }
}
