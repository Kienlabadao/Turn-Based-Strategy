using TMPro;
using UnityEngine;

public class TooltipBuildingTypeSelectUI : MonoBehaviour {
    [SerializeField] private TextMeshProUGUI buildingNameText;
    [SerializeField] private TooltipTextWithImageListElementUI tooltipResourceListElementUI;

    //public void Show(string buildingName, ResourceAmountData[] resourceCostDataArray, float maxWidth) {
    //    buildingNameText.text = buildingName;

    //    tooltipResourceListElementUI.Show(resourceCostDataArray, maxWidth);

    //    gameObject.SetActive(true);
    //}

    public void Hide() {
        gameObject.SetActive(false);
    }
}
