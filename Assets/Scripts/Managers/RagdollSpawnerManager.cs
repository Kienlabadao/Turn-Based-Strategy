using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class RagdollSpawnerManager : MonoBehaviour {
    public static RagdollSpawnerManager Instance { get; private set; }

    private void Awake() {
        if (Instance != null && Instance != this) {
            Debug.LogError($"There is more than one RagdollSpawnerManager instance! {transform} - {Instance}");
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void SpawnRagdoll(
        Ragdoll ragdollPrefab,
        Vector3 spawnPosition,
        Quaternion spawnRotation,
        Transform originalRootBone
    ) {
        Ragdoll ragdoll = Instantiate(ragdollPrefab, spawnPosition, spawnRotation);

        ragdoll.Initialize(originalRootBone);
    }

    public void SpawnRagdollWithForce(
        Ragdoll ragdollPrefab,
        Vector3 spawnPosition,
        Quaternion spawnRotation,
        Transform originalRootBone,
        Vector3 forcePosition,
        Vector3 forceDirection,
        float forceStrength = 20f
    ) {
        Ragdoll ragdoll = Instantiate(ragdollPrefab, spawnPosition, spawnRotation);

        ragdoll.InitializeWithForce(
            originalRootBone,
            forcePosition,
            forceDirection,
            forceStrength
        );
    }

    public void SpawnRagdollWithExplosionForce(
        Ragdoll ragdollPrefab,
        Vector3 spawnPosition,
        Quaternion spawnRotation,
        Transform originalRootBone,
        Vector3 forcePosition,
        float explosionStrength = 2000f,
        float explosionRadius = 10f
    ) {
        Ragdoll ragdoll = Instantiate(ragdollPrefab, spawnPosition, spawnRotation);

        ragdoll.InitializeWithExplosionForce(
            originalRootBone,
            forcePosition,
            explosionStrength,
            explosionRadius
        );
    }
}
