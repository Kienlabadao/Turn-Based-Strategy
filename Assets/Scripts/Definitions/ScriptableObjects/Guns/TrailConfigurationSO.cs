using UnityEngine;

[CreateAssetMenu(fileName = "TrailConfigurationSO", menuName = "Scriptable Objects/Guns/TrailConfigurationSO", order = 2)]
public class TrailConfigurationSO : ScriptableObject {
    public Material material;
    public AnimationCurve widthCurve = AnimationCurve.EaseInOut(0f, .05f, 1f, 0f);
    public float duration = .5f;
    public float minVertexDistance = .1f;
    public Gradient gradientColor;
}
