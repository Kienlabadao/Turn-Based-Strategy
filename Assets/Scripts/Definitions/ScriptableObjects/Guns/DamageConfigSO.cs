using UnityEngine;
using static UnityEngine.ParticleSystem;

[CreateAssetMenu(fileName = "DamageConfigSO", menuName = "Scriptable Objects/Guns/DamageConfigSO", order = 2)]
public class DamageConfigSO : ScriptableObject {
    public MinMaxCurve damageCurve;

    private void Reset() {
        damageCurve.mode = ParticleSystemCurveMode.Curve;
    }

    public float GetDamage(float distance = 0f) {
        return damageCurve.Evaluate(distance, Random.value);
    }
}
