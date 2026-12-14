using TMPro;
using UnityEngine;

public class GridObject<TGridCell> : MonoBehaviour where TGridCell : GridCell {
    [SerializeField] protected TextMeshPro mainText;

    protected TGridCell gridCell;

    protected virtual void OnDestroy() {
        if (gridCell != null) {
            gridCell.OnDataChanged -= GridCell_OnDataChanged;
        }
    }

    protected virtual void GridCell_OnDataChanged(object sender, GridCell.OnDataChangedEventArgs e) {
        UpdateTexts();
    }

    protected virtual void UpdateTexts() {
        mainText.text = gridCell.ToString();
    }

    public virtual void Initialize(TGridCell gridCell) {
        this.gridCell = gridCell;

        gridCell.OnDataChanged += GridCell_OnDataChanged;

        int cellSize = gridCell.GetCellSize();
        float textTransformSize = GetOffsetTextRectTransformSize(cellSize);

        mainText.rectTransform.sizeDelta = new Vector2(textTransformSize, textTransformSize);

        UpdateTexts();
    }

    public float GetOffsetTextRectTransformSize(int cellSize) {
        return cellSize - ((cellSize / 10f) * 2f);
    }
}
