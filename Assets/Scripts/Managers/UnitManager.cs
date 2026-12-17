using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class UnitManager : MonoBehaviour {
    public static UnitManager Instance { get; private set; }

    private readonly List<Unit> unitList = new();
    private readonly List<Unit> friendlyUnitList = new();
    private readonly List<Unit> enemyUnitList = new();

    private void Awake() {
        if (Instance != null && Instance != this) {
            Debug.LogError($"There is more than one GameManager instance! {transform} - {Instance}");
            Destroy(gameObject);
            return;
        }
        Instance = this;

        Unit.OnAnyUnitSpawned += Unit_OnAnyUnitSpawned;
        Unit.OnAnyUnitDead += Unit_OnAnyUnitDead;
    }

    private void OnDestroy() {
        Unit.OnAnyUnitSpawned -= Unit_OnAnyUnitSpawned;
        Unit.OnAnyUnitDead -= Unit_OnAnyUnitDead;
    }

    private void Unit_OnAnyUnitDead(object sender, System.EventArgs e) {
        Unit unit = sender as Unit;

        if (unit.IsEnemy()) {
            enemyUnitList.Remove(unit);
        } else {
            friendlyUnitList.Remove(unit);
        }

        unitList.Remove(unit);
    }

    private void Unit_OnAnyUnitSpawned(object sender, System.EventArgs e) {
        Unit unit = sender as Unit;

        if (unit.IsEnemy()) {
            enemyUnitList.Add(unit);
        } else {
            friendlyUnitList.Add(unit);
        }

        unitList.Add(unit);
    }

    public List<Unit> GetUnitList() {
        return unitList;
    }

    public List<Unit> GetEnemyUnitList() {
        return enemyUnitList;
    }

    public List<Unit> GetFriendlyUnitList() {
        return friendlyUnitList;
    }
}
