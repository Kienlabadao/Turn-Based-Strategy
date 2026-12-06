using TMPro;
using UnityEngine;

public class GridDebugObject : MonoBehaviour {
    [SerializeField] private TextMeshPro textMeshPro;

    private GridObject gridObject;

    private void OnDestroy() {
        if (gridObject != null) {
            gridObject.OnUnitListChanged -= GridObject_OnUnitListChanged;
        }
    }

    private void GridObject_OnUnitListChanged(object sender, GridObject.OnUnitListChangedEventArgs e) {
        UpdateVisual();
    }

    public void SetGridObject(GridObject gridObject) {
        if (this.gridObject != null) {
            this.gridObject.OnUnitListChanged -= GridObject_OnUnitListChanged;
        }

        this.gridObject = gridObject;
        this.gridObject.OnUnitListChanged += GridObject_OnUnitListChanged;

        GridPosition gridPosition = gridObject.GetGridPosition();

        textMeshPro.text = gridObject.ToString();
    }

    public void UpdateVisual() {
        textMeshPro.text = gridObject.ToString();
    }
}
