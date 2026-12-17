using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class UnitAimPointHandler : MonoBehaviour {
    public static UnitAimPointHandler Instance { get; private set; }

    private void Awake() {
        if (Instance != null && Instance != this) {
            Debug.LogError($"There is more than one UnitAimPointHandler instance! {transform} - {Instance}");
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void SetPosition(Vector3 position) {
        transform.position = position;
    }
}
