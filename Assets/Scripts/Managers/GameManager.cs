using UnityEngine;

public class GameManager : MonoBehaviour {
    public static GameManager Instance { get; private set; }

    [SerializeField] private GameReferencesSO gameReferencesSO;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Debug.LogError($"There is more than one GameManager instance! {transform} - {Instance}");
            Destroy(gameObject);
            return;
        }
        Instance = this;

        GameReferences.Initialize(gameReferencesSO);
    }
}
