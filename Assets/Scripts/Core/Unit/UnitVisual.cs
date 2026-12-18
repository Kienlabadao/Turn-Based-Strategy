using UnityEngine;

public class UnitVisual : MonoBehaviour {
    [SerializeField] private Unit unit;
    [SerializeField] private Ragdoll unitRagdollPrefab;
    [SerializeField] private Transform rootBone;

    private void Awake() {
        unit.OnDead += Unit_OnDead;
    }

    private void Unit_OnDead(object sender, IDamageable.OnDeadEventArgs e) {
        if (e.hitPosition.HasValue && e.hitDirection.HasValue) {
            RagdollSpawnerManager.Instance.SpawnRagdollWithForce(
                unitRagdollPrefab,
                unit.transform.position,
                unit.transform.rotation,
                rootBone,
                e.hitPosition.Value,
                e.hitDirection.Value
            );
            //RagdollSpawnerManager.Instance.SpawnRagdollWithExplosionForce(
            //    unitRagdollPrefab,
            //    unit.transform.position,
            //    unit.transform.rotation,
            //    rootBone,
            //    e.hitPosition.Value
            //);
        } else {
            RagdollSpawnerManager.Instance.SpawnRagdoll(
                unitRagdollPrefab,
                unit.transform.position,
                unit.transform.rotation,
                rootBone
            );
        }
    }
}
