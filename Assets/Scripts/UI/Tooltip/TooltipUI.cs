using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[AutoStaticsCleanup]
[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(LayoutGroup))]
[RequireComponent(typeof(ContentSizeFitter))]
public partial class TooltipUI : MonoBehaviour {
    public static TooltipUI Instance { get; private set; }

    [SerializeField] private RectTransform canvasRectTransform;
    [SerializeField] private RectTransform backgroundRectTransform;
    [SerializeField] private TooltipTextOnlyUI tooltipTextOnlyUI;
    [SerializeField] private TooltipBuildingTypeSelectUI tooltipBuildingTypeSelectUI;
    [SerializeField] private TooltipResourceDetailUI tooltipResourceDetailUI;
    [SerializeField] private float tooltipTimerMax = 5f;
    [SerializeField] private float maxWidth = 500f;

    private RectTransform rectTransform;
    private LayoutGroup layoutGroup;
    private ContentSizeFitter contentSizeFitter;
    private float contentMaxWidth;
    private float tooltipTimer;
    private bool isTimerActive = false;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Debug.LogError("There is more than one TooltipUI instance!");
        }
        Instance = this;

        rectTransform = GetComponent<RectTransform>();
        layoutGroup = GetComponent<LayoutGroup>();
        contentSizeFitter = GetComponent<ContentSizeFitter>();

        contentMaxWidth = maxWidth - layoutGroup.padding.horizontal;
        contentSizeFitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
    }

    private void Start() {
        //GameManager.Instance.OnStateChanged += GameManager_OnStateChanged;

        Hide();
    }

    private void Update() {
        if (isTimerActive) {
            tooltipTimer -= Time.deltaTime;

            if (tooltipTimer <= 0f) {
                isTimerActive = false;

                Hide();
            }
        }
    }

    private void LateUpdate() {
        HandleFollowPointer();
    }

    //private void OnDestroy() {
    //    GameManager.Instance.OnStateChanged += GameManager_OnStateChanged;
    //}

    //private void GameManager_OnStateChanged(object sender, System.EventArgs e) {
    //    if (!GameManager.Instance.IsGamePlaying()) {
    //        Hide();
    //    }
    //}

    private void HandleFollowPointer() {
        Vector2 anchoredPosition = Pointer.current.position.ReadValue() / canvasRectTransform.localScale.x;

        if (anchoredPosition.x + backgroundRectTransform.rect.width > canvasRectTransform.rect.width) {
            anchoredPosition.x = canvasRectTransform.rect.width - backgroundRectTransform.rect.width;
        }
        if (anchoredPosition.y + backgroundRectTransform.rect.height > canvasRectTransform.rect.height) {
            anchoredPosition.y = canvasRectTransform.rect.height - backgroundRectTransform.rect.height;
        }

        rectTransform.anchoredPosition = anchoredPosition;
    }

    private void SetTooltipWidth() {
        LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);

        float preferredWidth = LayoutUtility.GetPreferredWidth(rectTransform);
        float width = Mathf.Min(preferredWidth, maxWidth);

        rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);

        LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
    }

    private void SetTooltipTimer(bool useTimer) {
        isTimerActive = useTimer;

        if (isTimerActive) {
            tooltipTimer = tooltipTimerMax;
        }
    }

    private void Show(bool useTimer) {
        gameObject.SetActive(true);

        SetTooltipWidth();

        SetTooltipTimer(useTimer);

        HandleFollowPointer();
    }

    public void ShowTextOnlyToolTip(string tooltipText, bool useTimer = false) {
        Hide();

        tooltipTextOnlyUI.Show(tooltipText);

        Show(useTimer);
    }

    //public void ShowBuildingTypeSelectToolTip(
    //    string buildingName,
    //    ResourceAmountData[] resourceCostDataArray,
    //    bool useTimer = false
    //) {
    //    Hide();

    //    tooltipBuildingTypeSelectUI.Show(buildingName, resourceCostDataArray, contentMaxWidth);

    //    Show(useTimer);
    //}

    //public void ShowResourceCostToolTip(
    //    string buildingName,
    //    ResourceAmountData[] resourceCostDataArray,
    //    bool useTimer = false
    //) {
    //    Hide();

    //    tooltipBuildingTypeSelectUI.Show(buildingName, resourceCostDataArray, contentMaxWidth);

    //    Show(useTimer);
    //}

    //public void ShowResourceDetailToolTip(
    //    ResourceSO resourceSO,
    //    bool useTimer = false
    //) {
    //    Hide();

    //    tooltipResourceDetailUI.Show(resourceSO);

    //    Show(useTimer);
    //}

    public void Hide() {
        isTimerActive = false;

        tooltipTextOnlyUI.Hide();
        tooltipBuildingTypeSelectUI.Hide();
        tooltipResourceDetailUI.Hide();

        gameObject.SetActive(false);
    }
}