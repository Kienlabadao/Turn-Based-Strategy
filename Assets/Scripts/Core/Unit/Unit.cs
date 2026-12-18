using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
[RequireComponent(typeof(HealthSystem))]
public partial class Unit : MonoBehaviour, IHasHealth, IDamageable, IHealable {
    [SerializeField] private GunSO gunSO;
    [SerializeField] private Transform weaponHolderTransform;
    [SerializeField] private Transform shotPositionTransform;
    [SerializeField] private Transform headshotPositionTransform;
    [SerializeField] private Transform firstPersonShootingCameraViewPositionTransform;
    [SerializeField] private Transform thirdPersonShootingCameraViewPositionTransform;
    [SerializeField] private int healthMax = 100;
    [SerializeField] private int actionPointsMax = 2;
    [SerializeField] private SortOrder actionSortOrder = SortOrder.Ascending;
    [SerializeField] private bool isEnemy = false;
    [SerializeField] private bool friendlyFire = false;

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
    public event EventHandler<IDamageable.OnDamagedEventArgs> OnDamaged;
    public event EventHandler<IDamageable.OnDeadEventArgs> OnDead;
    public event EventHandler OnHealed;
    public event EventHandler<OnGunChangedEventArgs> OnGunChanged;
    public class OnGunChangedEventArgs : EventArgs {
        public GunSO gunSO;
    }

    private HealthSystem healthSystem;
    private GridPosition gridPosition;
    private BaseAction[] baseActionArray;
    private ActionSO[] actionSOArray;
    private int actionPoints;
    private Gun gun;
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

        // GridManager are set to run first in script execution order
        gun = Gun.Spawn(
            gunSO,
            weaponHolderTransform,
            GridManager.Instance.GetCellSize(),
            isEnemy,
            friendlyFire,
            200
        );

        weaponHolderTransform.localRotation = Quaternion.Euler(gunSO.spawnRotation);

        //foreach (BaseAction baseAction in baseActionArray) {
        //    if (baseAction is ShootAction shootAction) {
        //        shootAction.SetGun(gun);

        //        break;
        //    }

        //    if (baseAction is ReloadAction reloadAction) {
        //        reloadAction.SetGun(gun);

        //        break;
        //    }
        //}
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
        OnDead?.Invoke(this, new IDamageable.OnDeadEventArgs {
            hitPosition = hitPosition,
            hitDirection = hitDirection
        });

        Destroy(gameObject);
    }

    private void HealthSystem_OnDamaged(object sender, EventArgs e) {
        OnDamaged?.Invoke(this, new IDamageable.OnDamagedEventArgs { });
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

    public void Damage(float damageAmount, Vector3? hitPosition, Vector3? hitDirection) {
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

    public bool IsFriendlyFire() {
        return friendlyFire;
    }

    public Gun GetCurrentGun() {
        return gun;
    }

    public GunSO GetCurrentGunSO() {
        return gunSO;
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
