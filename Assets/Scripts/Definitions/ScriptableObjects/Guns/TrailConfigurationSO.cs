using UnityEngine;

[CreateAssetMenu(fileName = "TrailConfigurationSO", menuName = "Scriptable Objects/Guns/TrailConfigurationSO", order = 2)]
public class TrailConfigurationSO : ScriptableObject {
    public Material material;
    public AnimationCurve widthCurve;
    public float duration = .5f;
    public float minVertexDistance = .1f;
    public Gradient gradientColor;
}
