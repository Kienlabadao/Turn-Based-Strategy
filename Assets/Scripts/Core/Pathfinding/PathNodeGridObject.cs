using TMPro;
using UnityEngine;

public class PathNodeGridObject : GridObject<PathNode> {
    [SerializeField] protected TextMeshPro gCostText;
    [SerializeField] protected TextMeshPro hCostText;
    [SerializeField] protected TextMeshPro fCostText;
    [SerializeField] private MeshRenderer highlightMeshRenderer;
    [SerializeField] private Color walkableHighlighColor = Color.green;
    [SerializeField] private Color unwalkableHighlighColor = Color.red;
    [SerializeField] private bool showIsWalkableHighlight = true;

    private Material highlightMeshRendererMaterial;
    private bool previousShowIsWalkableHighlight;

    private void OnValidate() {
        if (previousShowIsWalkableHighlight != showIsWalkableHighlight) {
            previousShowIsWalkableHighlight = showIsWalkableHighlight;

            UpdateHighlightVisual(gridCell.IsWalkable());
        }
    }

    protected override void GridCell_OnDataChanged(object sender, GridCell.OnDataChangedEventArgs e) {
        base.GridCell_OnDataChanged(sender, e);

        if (e is PathNode.OnDataChangedEventArgs pathNodeEventArgs) {
            UpdateHighlightVisual(pathNodeEventArgs.isWalkable);
        }
    }

    protected override void UpdateTexts() {
        base.UpdateTexts();

        int gCost = gridCell.GetGCost();
        int hCost = gridCell.GetHCost();
        int fCost = gridCell.GetFCost();

        gCostText.text = $"G:{(gCost == int.MaxValue ? "MAX" : gCost)}";
        hCostText.text = $"H:{(hCost == int.MaxValue ? "MAX" : hCost)}";
        fCostText.text = $"F:{(fCost == int.MaxValue ? "MAX" : fCost)}";

        highlightMeshRendererMaterial = highlightMeshRenderer.material;
    }

    private void UpdateHighlightVisual(bool isWalkable) {
        if (showIsWalkableHighlight) {
            ShowHighlightVisual(isWalkable);
        } else {
            HideHighlightVisual();
        }
    }

    private void ShowHighlightVisual(bool isWalkable) {
        highlightMeshRenderer.gameObject.SetActive(true);

        highlightMeshRendererMaterial.color = isWalkable ?
            walkableHighlighColor : unwalkableHighlighColor;
    }

    private void HideHighlightVisual() {
        highlightMeshRenderer.gameObject.SetActive(false);
    }

    public override void Initialize(PathNode pathNode) {
        base.Initialize(pathNode);

        int cellSize = gridCell.GetCellSize();
        float textTransformSize = GetOffsetTextRectTransformSize(cellSize);

        gCostText.rectTransform.sizeDelta = new Vector2(textTransformSize, textTransformSize);
        hCostText.rectTransform.sizeDelta = new Vector2(textTransformSize, textTransformSize);
        fCostText.rectTransform.sizeDelta = new Vector2(textTransformSize, textTransformSize);
    }
}
