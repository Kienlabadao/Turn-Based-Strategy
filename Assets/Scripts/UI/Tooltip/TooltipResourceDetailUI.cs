using UnityEngine;

public class TooltipResourceDetailUI : MonoBehaviour {
    //[SerializeField] private TextMeshProUGUI resourceNameTitle;
    //[SerializeField] private TooltipTextWithImageElementUI resourceAmountElementUI;
    //[SerializeField] private TooltipTextWithImageElementUI activeHarvesterElementUI;
    //[SerializeField] private TooltipTextWithImageElementUI generationSpeedElementUI;

    //private ResourceSO resourceSO;
    //private List<ResourceGenerator> currentResourceGeneratorList;
    //private int resourceAmount;
    //private int activeHarvester;
    //private float generatorSpeed;
    //private bool isEnabled = false;

    //private void Start() {
    //    BuildingManager.Instance.OnResourceGeneratorAdded += BuildingManager_OnResourceGeneratorAdded;
    //    BuildingManager.Instance.OnResourceGeneratorRemoved += BuildingManager_OnResourceGeneratorRemoved;
    //    ResourceManager.Instance.OnResourceAmountChanged += ResourceManager_OnResourceAmountChanged;
    //}

    //private void OnDestroy() {
    //    BuildingManager.Instance.OnResourceGeneratorAdded -= BuildingManager_OnResourceGeneratorAdded;
    //    BuildingManager.Instance.OnResourceGeneratorRemoved -= BuildingManager_OnResourceGeneratorRemoved;
    //    ResourceManager.Instance.OnResourceAmountChanged -= ResourceManager_OnResourceAmountChanged;
    //}

    //private void BuildingManager_OnResourceGeneratorRemoved(object sender, BuildingManager.OnResourceGeneratorRemovedEventArgs e) {
    //    if (isEnabled) {
    //        if (
    //            e.resourceGenerator.GetResourceGeneratorData().resourceSO == resourceSO &&
    //            e.resourceGenerator.IsEnabled()
    //        ) {
    //            activeHarvester--;
    //            generatorSpeed -= e.resourceGenerator.GetAmountGeneratedPerSecond();

    //            SetActiveHarvesterElementUI();
    //            SetGenerationSpeedElementUI();
    //        }
    //    }
    //}

    //private void ResourceManager_OnResourceAmountChanged(object sender, System.EventArgs e) {
    //    if (isEnabled) {
    //        resourceAmount = ResourceManager.Instance.GetResourceAmount(resourceSO);

    //        SetResourceAmountElementUI();
    //    }
    //}

    //private void BuildingManager_OnResourceGeneratorAdded(object sender, BuildingManager.OnResourceGeneratorAddedEventArgs e) {
    //    if (isEnabled) {
    //        if (
    //            e.resourceGenerator.GetResourceGeneratorData().resourceSO == resourceSO &&
    //            e.resourceGenerator.IsEnabled()
    //        ) {
    //            activeHarvester++;
    //            generatorSpeed += e.resourceGenerator.GetAmountGeneratedPerSecond();

    //            SetActiveHarvesterElementUI();
    //            SetGenerationSpeedElementUI();
    //        }
    //    }
    //}

    //private void InitializeResourceAmountElementUI() {
    //    resourceAmountElementUI.SetImage(resourceSO.sprite);

    //    resourceAmount = ResourceManager.Instance.GetResourceAmount(resourceSO);

    //    SetResourceAmountElementUI();
    //}

    //private void SetResourceAmountElementUI() {
    //    resourceAmountElementUI.SetText($"{resourceAmount}");
    //}

    //private void InitializeActiveHarvesterElementUI() {
    //    activeHarvesterElementUI.SetImage(resourceSO.harvestorSprite);

    //    activeHarvester = ResourceGenerator.GetActiveHarvesterInList(
    //        currentResourceGeneratorList,
    //        resourceSO
    //    );

    //    SetActiveHarvesterElementUI();
    //}

    //private void SetActiveHarvesterElementUI() {
    //    activeHarvesterElementUI.SetText($"{activeHarvester}");
    //}

    //private void InitializeGenerationSpeedElementUI() {
    //    generationSpeedElementUI.SetImage(resourceSO.sprite);

    //    generatorSpeed = ResourceGenerator.GetGenerationSpeedInList(
    //        currentResourceGeneratorList,
    //        resourceSO
    //    );

    //    SetGenerationSpeedElementUI();
    //}

    //private void SetGenerationSpeedElementUI() {
    //    generationSpeedElementUI.SetText($"{generatorSpeed.ToString("0.#")}/s");
    //}

    //public void Show(ResourceSO resourceSO) {
    //    this.resourceSO = resourceSO;
    //    isEnabled = true;

    //    currentResourceGeneratorList = BuildingManager.Instance.GetCurrentResourceGeneratorList();

    //    resourceNameTitle.text = resourceSO.name;

    //    InitializeResourceAmountElementUI();
    //    InitializeActiveHarvesterElementUI();
    //    InitializeGenerationSpeedElementUI();

    //    gameObject.SetActive(true);
    //}

    public void Hide() {
        //isEnabled = false;

        gameObject.SetActive(false);
    }
}
