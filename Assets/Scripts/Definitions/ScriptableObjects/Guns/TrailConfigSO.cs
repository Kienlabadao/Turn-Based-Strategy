using UnityEngine;

[CreateAssetMenu(fileName = "TrailConfigSO", menuName = "Scriptable Objects/Guns/TrailConfigSO", order = 4)]
public class TrailConfigSO : ScriptableObject {
    public Material material;
    public AnimationCurve widthCurve = AnimationCurve.EaseInOut(0f, .05f, 1f, 0f);
    public float duration = .5f;
    public float minVertexDistance = .1f;
    public Gradient gradientColor;
}
