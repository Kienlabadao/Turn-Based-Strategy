using UnityEngine;

public struct TooltipTextWithImageData {
    public Sprite sprite;
    public string text;

    public TooltipTextWithImageData(Sprite sprite, string text) {
        this.sprite = sprite;
        this.text = text;
    }
}
