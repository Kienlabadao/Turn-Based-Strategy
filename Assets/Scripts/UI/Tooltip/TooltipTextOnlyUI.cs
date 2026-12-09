using TMPro;
using UnityEngine;

public class TooltipTextOnlyUI : MonoBehaviour {
    [SerializeField] private TextMeshProUGUI tooltipText;

    public void Show(string text) {
        tooltipText.text = text;

        gameObject.SetActive(true);
    }

    public void Hide() {
        gameObject.SetActive(false);
    }
}
