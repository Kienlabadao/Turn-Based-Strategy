using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(HealthSystem))]
public class Unit : MonoBehaviour, IHasHealth, IDamageable, IHealable {
    [SerializeField] private Transform shotPositionTransform;
    [SerializeField] private Transform headshotPositionTransform;
    [SerializeField] private Transform firstPersonShootingCameraViewPositionTransform;
    [SerializeField] private Transform thirdPersonShootingCameraViewPositionTransform;
    [SerializeField] private int healthMax = 100;
    [SerializeField] private int actionPointsMax = 2;
    [SerializeField] private SortOrder actionSortOrder = SortOrder.Ascending;
    [SerializeField] private bool isEnemy = false;

    public static event EventHandler<OnAnyActionPointsChangedEventArgs> OnAnyActionPointsChanged;
    public class OnAnyActionPointsChangedEventArgs : EventArgs {
        public int actionPoints;
    }
    public static event EventHandler OnAnyUnitSpawned;
    public static event EventHandler OnAnyUnitDead;
    public event EventHandler<OnActionPointsChangedEventArgs> OnActionPointsChanged;
    public class OnActionPointsChangedEventArgs : EventArgs {
        public int actionPoints;
    }
    public event EventHandler OnDamaged;
    public event EventHandler OnHealed;
    public event EventHandler<OnDeadEventArgs> OnDead;
    public class OnDeadEventArgs : EventArgs {
        public Vector3? hitPosition;
        public Vector3? hitDirection;
    }

    private HealthSystem healthSystem;
    private GridPosition gridPosition;
    private BaseAction[] baseActionArray;
    private ActionSO[] actionSOArray;
    private int actionPoints;
    private Vector3? hitPosition;
    private Vector3? hitDirection;
    private readonly Dictionary<ActionSO, List<GridPosition>> inRangeGridPositionListDictionary = new();
    private readonly Dictionary<ActionSO, List<GridPosition>> validGridPositionListDictionary = new();

    private void Awake() {
        healthSystem = GetComponent<HealthSystem>();
        baseActionArray = GetComponents<BaseAction>();

        BaseAction.OnAnyActionStarted += BaseAction_OnAnyActionStarted;
        healthSystem.OnDied += HealthSystem_OnDied;
        healthSystem.OnHealed += HealthSystem_OnHealed;
        healthSystem.OnDamaged += HealthSystem_OnDamaged;

        InitializeActionSOArray();
        InitializeGridPosition();
    }

    private void Start() {
        TurnManager.Instance.OnTurnEnded += TurnManager_OnTurnEnded;

        OnAnyUnitSpawned?.Invoke(this, EventArgs.Empty);
    }

    private void OnDestroy() {
        TurnManager.Instance.OnTurnEnded -= TurnManager_OnTurnEnded;
        BaseAction.OnAnyActionStarted -= BaseAction_OnAnyActionStarted;
        healthSystem.OnDied -= HealthSystem_OnDied;
        healthSystem.OnHealed -= HealthSystem_OnHealed;
        healthSystem.OnDamaged -= HealthSystem_OnDamaged;
    }

    private void BaseAction_OnAnyActionStarted(object sender, BaseAction.OnAnyActionStartedEventArgs e) {
        ResetGridPositionDictionaries();
    }

    protected virtual void HealthSystem_OnDied(object sender, EventArgs e) {
        GridManager.Instance.ClearUnitAtGridPosition(gridPosition);

        OnAnyUnitDead?.Invoke(this, EventArgs.Empty);
        OnDead?.Invoke(this, new OnDeadEventArgs {
            hitPosition = hitPosition,
            hitDirection = hitDirection
        });

        Destroy(gameObject);
    }

    private void HealthSystem_OnDamaged(object sender, EventArgs e) {
        OnDamaged?.Invoke(this, EventArgs.Empty);
    }

    private void HealthSystem_OnHealed(object sender, EventArgs e) {
        OnHealed?.Invoke(this, EventArgs.Empty);
    }

    private void TurnManager_OnTurnEnded(object sender, TurnManager.OnTurnEndedEventArgs e) {
        if ((IsEnemy() && !e.isPlayerTurn) ||
            (!IsEnemy() && e.isPlayerTurn)
        ) {
            actionPoints = actionPointsMax;

            OnAnyActionPointsChanged?.Invoke(this, new OnAnyActionPointsChangedEventArgs {
                actionPoints = actionPoints
            });
            OnActionPointsChanged?.Invoke(this, new OnActionPointsChangedEventArgs {
                actionPoints = actionPoints
            });
        }
    }

    private void InitializeGridPosition() {
        // GridManager are set to executed first.
        // And since position are set at default, these codes should run on awake
        gridPosition = GridManager.Instance.GetGridPosition(transform.position);

        GridManager.Instance.SetUnitAtGridPosition(gridPosition, this);
        transform.position = GridManager.Instance.GetWorldPosition(gridPosition);
    }

    private void InitializeActionSOArray() {
        actionSOArray = new ActionSO[baseActionArray.Length];
        actionPoints = actionPointsMax;

        for (int i = 0; i < baseActionArray.Length; i++) {
            BaseAction baseAction = baseActionArray[i];

            actionSOArray[i] = baseAction.GetActionSO();
        }

        Array.Sort(actionSOArray, (a, b) => actionSortOrder == SortOrder.Ascending
            ? a.sortOrder.CompareTo(b.sortOrder)
            : b.sortOrder.CompareTo(a.sortOrder)
        );
    }

    private void ResetGridPositionDictionaries() {
        inRangeGridPositionListDictionary.Clear();
        validGridPositionListDictionary.Clear();
    }

    private BaseAction GetAction(ActionSO actionSO) {
        foreach (BaseAction baseAction in baseActionArray) {
            if (baseAction.GetActionSO() == actionSO) {
                return baseAction;
            }
        }

        Debug.LogError($"Unit does not have an action associated with {actionSO.name}.");

        return null;
    }

    private void SpendActionPoints(int amount) {
        actionPoints -= amount;

        OnAnyActionPointsChanged?.Invoke(this, new OnAnyActionPointsChangedEventArgs {
            actionPoints = actionPoints
        });
        OnActionPointsChanged?.Invoke(this, new OnActionPointsChangedEventArgs {
            actionPoints = actionPoints
        });
    }

    public bool HasEnoughActionPoints(ActionSO actionSO) {
        return actionPoints >= actionSO.baseActionPointsCost;
    }

    public void TakeAction(ActionSO actionSO, GridPosition gridPosition, Action onActionComplete) {
        GetAction(actionSO).TakeAction(gridPosition, onActionComplete);
    }

    public bool TrySpendActionPointsToTakeAction(
        ActionSO actionSO,
        GridPosition gridPosition,
        Action onActionComplete
    ) {
        if (HasEnoughActionPoints(actionSO)) {
            SpendActionPoints(actionSO.baseActionPointsCost);

            TakeAction(actionSO, gridPosition, onActionComplete);

            return true;
        } else {
            return false;
        }
    }

    public bool IsValidActionGridPosition(ActionSO actionSO, GridPosition gridPosition) {
        return GetAction(actionSO).IsValidActionGridPosition(gridPosition);
    }

    public List<GridPosition> GetValidActionGridPositionList(ActionSO actionSO) {
        if (!validGridPositionListDictionary.TryGetValue(
            actionSO,
            out List<GridPosition> validGridPositionList
        )) {
            validGridPositionList = GetAction(actionSO).GetValidActionGridPositionList();

            validGridPositionListDictionary[actionSO] = validGridPositionList;
        }

        return validGridPositionList;
    }

    public List<GridPosition> GetInRangeGridPositionList(ActionSO actionSO) {
        if (!inRangeGridPositionListDictionary.TryGetValue(
            actionSO,
            out List<GridPosition> inRangeGridPositionList
        )) {
            inRangeGridPositionList = GetAction(actionSO).GetInRangeGridPositionList();

            inRangeGridPositionListDictionary[actionSO] = inRangeGridPositionList;
        }

        return inRangeGridPositionList;
    }

    public ActionSO[] GetActionSOArray() {
        return actionSOArray;
    }

    public GridPosition GetGridPosition() {
        return gridPosition;
    }

    public Vector3 GetWorldPosition() {
        return GridManager.Instance.GetWorldPosition(gridPosition);
    }

    public void SetGridPosition(GridPosition gridPosition) {
        this.gridPosition = gridPosition;
    }

    public int GetActionPoints() {
        return actionPoints;
    }

    public bool IsEnemy() {
        return isEnemy;
    }

    public float GetHealthAmountMax() {
        return healthMax;
    }

    public float GetHealthAmount() {
        return healthSystem.GetHealthAmount();
    }

    public float GetMissingHealthAmount() {
        return GetHealthAmountMax() - GetHealthAmount();
    }

    public bool IsFullHealth() {
        return healthSystem.IsFullHealth();
    }

    public void Damage(float damageAmount) {
        healthSystem.Damage(damageAmount);
    }

    public void ReceiveHit(float damageAmount, Vector3 hitPosition, Vector3 hitDirection) {
        this.hitPosition = hitPosition;
        this.hitDirection = hitDirection;

        healthSystem.Damage(damageAmount);
    }

    public void Heal(float healAmount) {
        healthSystem.Heal(healAmount);
    }

    public void HealFull() {
        healthSystem.HealFull();
    }

    public Transform GetShotPositionTransform() {
        return shotPositionTransform;
    }

    public Transform GetHeadshotPositionTransform() {
        return headshotPositionTransform;
    }

    public Transform GetFirstPersonShootingCameraViewPositionTransform() {
        return firstPersonShootingCameraViewPositionTransform;
    }

    public Transform GetThirdPersonShootingCameraViewPositionTransform() {
        return thirdPersonShootingCameraViewPositionTransform;
    }
}
