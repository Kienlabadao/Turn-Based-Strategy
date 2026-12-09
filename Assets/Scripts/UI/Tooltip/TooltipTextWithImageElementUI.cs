using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TooltipTextWithImageElementUI : MonoBehaviour {
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private Image image;

    public void SetText(string text) {
        this.text.text = text;
    }

    public void SetImage(Sprite sprite) {
        image.sprite = sprite;
    }
}
