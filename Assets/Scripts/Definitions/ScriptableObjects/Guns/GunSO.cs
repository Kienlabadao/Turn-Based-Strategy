using UnityEngine;

[CreateAssetMenu(fileName = "GunSO", menuName = "Scriptable Objects/Guns/GunSO", order = 0)]
public class GunSO : ScriptableObject {
    public GunType gunType;
    public string gunName;
    public GunModel modelPrefab;

    public Vector3 spawnRotation = new(0f, 0f, 0f);
    public Vector3 modelPosition = new(0f, 0f, 0f);
    public Vector3 modelScale = new(0.8f, 0.8f, 0.8f);
    public Vector3 idlePositionOffset = new(0f, 0f, 0f);
    public Vector3 aimingPositionOffset = new(0f, 0f, 0f);

    public AmmoConfigSO ammoConfigSO;
    public DamageConfigSO damageConfigSO;
    public ShootConfigSO shootConfigSO;
    public TrailConfigSO trailConfigSO;
}
