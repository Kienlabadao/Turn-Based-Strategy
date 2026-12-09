using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(GridLayoutGroup))]
[RequireComponent(typeof(LayoutElement))]
public class TooltipTextWithImageListElementUI : MonoBehaviour {
    [SerializeField] private TooltipTextWithImageElementUI elementTemplate;

    private GridLayoutGroup gridLayoutGroup;
    private LayoutElement layoutElement;

    private void Awake() {
        gridLayoutGroup = GetComponent<GridLayoutGroup>();
        layoutElement = GetComponent<LayoutElement>();
    }

    private void Start() {
        elementTemplate.gameObject.SetActive(false);
    }

    private void SetResourceList(
        TooltipTextWithImageData[] tooltipTextWithImageDataArray,
        float maxWidth
    ) {
        ClearAllChilds();

        foreach (TooltipTextWithImageData tooltipTextWithImageData in tooltipTextWithImageDataArray) {
            TooltipTextWithImageElementUI tooltipTextWithImageElementUI =
                Instantiate(elementTemplate, transform);

            tooltipTextWithImageElementUI.gameObject.SetActive(true);
            tooltipTextWithImageElementUI.SetImage(tooltipTextWithImageData.sprite);
            tooltipTextWithImageElementUI.SetText(tooltipTextWithImageData.text);
        }

        SetPreferredWidth(maxWidth);
    }

    private void SetPreferredWidth(float maxWidth) {
        float preferredWidth = LayoutGroupUtils.GetGridLayoutGroupPreferredAxisLength(
            LayoutGroupUtils.GetGridLayoutGroupActiveChildCount(gridLayoutGroup),
            maxWidth,
            gridLayoutGroup.cellSize.x,
            gridLayoutGroup.spacing.x,
            gridLayoutGroup.padding.horizontal
        );

        layoutElement.preferredWidth = preferredWidth;
    }

    private void ClearAllChilds() {
        foreach (Transform child in transform) {
            if (child != elementTemplate.transform) {
                child.gameObject.SetActive(false);

                Destroy(child.gameObject);
            }
        }
    }

    public void Show(TooltipTextWithImageData[] tooltipTextWithImageDataArray, float maxWidth) {
        SetResourceList(tooltipTextWithImageDataArray, maxWidth);

        gameObject.SetActive(true);
    }

    public void Hide() {
        ClearAllChilds();

        gameObject.SetActive(false);
    }

    public void SetGridLayoutGroupOneRowConstraint() {
        gridLayoutGroup.constraint = GridLayoutGroup.Constraint.FixedRowCount;
        gridLayoutGroup.constraintCount = 1;
    }

    public void SetGridLayoutGroupFlexibleConstraint() {
        gridLayoutGroup.constraint = GridLayoutGroup.Constraint.Flexible;
    }
}
