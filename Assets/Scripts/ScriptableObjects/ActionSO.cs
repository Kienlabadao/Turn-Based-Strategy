using UnityEngine;

[CreateAssetMenu(fileName = "ActionSO", menuName = "Scriptable Objects/ActionSO")]
public class ActionSO : ScriptableObject {
    public string actionName = "Action";
    public Sprite sprite;
    public int baseActionPointsCost = 1;
    public int sortOrder = 1;
}
