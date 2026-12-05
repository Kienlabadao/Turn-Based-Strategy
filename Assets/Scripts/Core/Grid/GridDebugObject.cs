using TMPro;
using UnityEngine;

public class GridDebugObject : MonoBehaviour {
    [SerializeField] private TextMeshPro textMeshPro;

    private GridObject gridObject;

    public void SetGridObject(GridObject gridObject) {
        this.gridObject = gridObject;

        GridPosition gridPosition = gridObject.GetGridPosition();

        textMeshPro.text = gridObject.ToString();
    }
}
