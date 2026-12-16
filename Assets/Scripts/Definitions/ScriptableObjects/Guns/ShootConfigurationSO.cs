using UnityEngine;

[CreateAssetMenu(fileName = "ShootConfigurationSO", menuName = "Scriptable Objects/Guns/ShootConfigurationSO", order = 1)]
public class ShootConfigurationSO : ScriptableObject {
    public LayerMask hitLayerMask;
    public float fireRate = .25f;
    public Vector3 spread = new(0f, 0f, 0f);
    public int maxRangeInGrid = 4;
    public float bulletSpeed = 200f;

    public float baseDamage = 60f;
}
