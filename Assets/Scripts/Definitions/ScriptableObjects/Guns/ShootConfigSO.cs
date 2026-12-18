using UnityEngine;

[CreateAssetMenu(fileName = "ShootConfigSO", menuName = "Scriptable Objects/Guns/ShootConfigSO", order = 3)]
public class ShootConfigSO : ScriptableObject {
    public LayerMask hitLayerMask;
    public float fireRate = .25f;
    public Vector3 spread = new(0f, 0f, 0f);
    public int maxRangeInGrid = 4;
    public float bulletSpeed = 200f;
}
