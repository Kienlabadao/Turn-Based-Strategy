using UnityEngine;

public class GameManager : MonoBehaviour {
    [SerializeField] private GridDebugObject gridDebugObject;
    [SerializeField] private Transform gridContainer;

    private GridSystem gridSystem;

    private void Start() {
        gridSystem = new GridSystem(10, 10, 2f);
        gridSystem.CreateDebugObjects(gridDebugObject, gridContainer);
    }

    private void Update() {
        Debug.Log(gridSystem.GetGridPosition(PointerHandler.Instance.transform.position));
    }
}
