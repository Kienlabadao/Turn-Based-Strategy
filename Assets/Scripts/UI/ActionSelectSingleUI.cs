using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
[RequireComponent(typeof(MouseEnterExitEvents))]
public class ActionSelectSingleUI : MonoBehaviour {
    [SerializeField] private MouseEnterExitEvents mouseEnterExitEvents;
    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI actionNameText;
    [SerializeField] private Image actionImage;
    [SerializeField] private Image selectedImage;

    private ActionSO actionSO;

    private void Awake() {
        mouseEnterExitEvents.OnMouseEnter += MouseEnterExitEvents_OnMouseEnter;
        mouseEnterExitEvents.OnMouseExit += MouseEnterExitEvents_OnMouseExit;
    }

    private void OnDestroy() {
        mouseEnterExitEvents.OnMouseEnter -= MouseEnterExitEvents_OnMouseEnter;
        mouseEnterExitEvents.OnMouseExit -= MouseEnterExitEvents_OnMouseExit;
    }

    private void MouseEnterExitEvents_OnMouseExit(object sender, System.EventArgs e) {
        TooltipUI.Instance.Hide();
    }

    private void MouseEnterExitEvents_OnMouseEnter(object sender, System.EventArgs e) {
        TooltipUI.Instance.ShowTextOnlyToolTip(
            $"{actionSO.actionName} (Cost: {actionSO.baseActionPointsCost})"
        );
    }

    private void ShowSelectedVisual() {
        selectedImage.gameObject.SetActive(true);
    }

    private void HideSelectedVisual() {
        selectedImage.gameObject.SetActive(false);
    }

    public void SetActionSO(ActionSO actionSO) {
        this.actionSO = actionSO;

        if (actionSO.sprite != null) {
            actionImage.sprite = actionSO.sprite;

            actionImage.gameObject.SetActive(true);
            actionNameText.gameObject.SetActive(false);
        } else {
            actionNameText.text = actionSO.name.ToUpper();

            actionNameText.gameObject.SetActive(true);
            actionImage.gameObject.SetActive(false);
        }

        button.onClick.AddListener(() => {
            UnitActionManager.Instance.SetSelectedActionSO(actionSO);
        });
    }

    public void UpdateSelectedVisual(ActionSO actionSO) {
        if (this.actionSO == actionSO) {
            ShowSelectedVisual();
        } else {
            HideSelectedVisual();
        }
    }
}
