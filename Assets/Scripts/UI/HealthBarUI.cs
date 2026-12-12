using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour {
    [SerializeField] private HealthSystem healthSystem;
    [SerializeField] private Image fillImage;
    [SerializeField] private Transform separatorContainer;
    [SerializeField] private Transform separatorTemplate;
    [SerializeField] private Transform spacerTemplate;
    [SerializeField] private float healthAmountPerSeparator = 10f;
    [SerializeField] private bool useHealthBarSeparator = true;
    [SerializeField] private bool hideOnFullHealth = false;

    private void Start() {
        separatorTemplate.gameObject.SetActive(false);
        spacerTemplate.gameObject.SetActive(false);
    }

    public void ConstructBarSeparator() {
        float healthAmountMax = healthSystem.GetHealthAmountMax();
        int healthBarSeparatorCount = Mathf.FloorToInt(healthAmountMax / healthAmountPerSeparator) - 1;

        foreach (Transform child in separatorContainer) {
            if (child != spacerTemplate && child != separatorTemplate) {
                Destroy(child.gameObject);
            }
        }

        for (int i = 0; i < healthBarSeparatorCount; i++) {
            Transform spacerTransform = Instantiate(spacerTemplate, separatorContainer);
            Transform separatorTransform = Instantiate(separatorTemplate, separatorContainer);

            spacerTransform.gameObject.SetActive(true);
            separatorTransform.gameObject.SetActive(true);
        }

        if (healthBarSeparatorCount > 0) {
            Transform spacerTransform = Instantiate(spacerTemplate, separatorContainer);

            spacerTransform.gameObject.SetActive(true);
        }
    }

    public void ResetBar() {
        UpdateBar();

        if (useHealthBarSeparator) {
            ConstructBarSeparator();
        }
    }

    public void UpdateBar() {
        fillImage.fillAmount = healthSystem.GetHealthAmountNormalized();

        UpdateBarVisibility();
    }

    public void UpdateBarVisibility() {
        if ((hideOnFullHealth && healthSystem.IsFullHealth()) ||
            healthSystem.IsDead()
        ) {
            Hide();
        } else {
            Show();
        }
    }

    public void Show() {
        gameObject.SetActive(true);
    }

    public void Hide() {
        gameObject.SetActive(false);
    }
}
