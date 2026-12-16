using UnityEngine;

public class Gun : MonoBehaviour {
    private GunSO gunSO;
    private GunModel gunModel;
    private float maxRange;
    private bool isShooterEnemy;
    private bool friendlyFire;
    private float recoilCooldownTimer = 0f;

    private void Update() {
        if (recoilCooldownTimer > 0f) {
            recoilCooldownTimer -= Time.deltaTime;
        }
    }

    public bool TryShoot(Vector3 targetPosition) {
        if (recoilCooldownTimer <= 0f) {
            recoilCooldownTimer = gunSO.shootConfigurationSO.fireRate;

            Vector3 shootPosition = gunModel.GetShootPositionTransform().position;
            Vector3 shootDirection = (targetPosition - shootPosition).normalized;

            if (Physics.Raycast(
                shootPosition,
                shootDirection,
                out RaycastHit hit,
                maxRange,
                gunSO.shootConfigurationSO.hitLayerMask
            )) {
                BulletSpawnManager.Instance.SpawnBullet(
                    gunSO,
                    shootPosition,
                    hit.point,
                    hit,
                    isShooterEnemy,
                    friendlyFire
                );
            } else {
                BulletSpawnManager.Instance.SpawnBullet(
                    gunSO,
                    shootPosition,
                    shootPosition + (maxRange * shootDirection),
                    new RaycastHit(),
                    isShooterEnemy,
                    friendlyFire
                );
            }

            return true;
        } else {
            return false;
        }
    }

    public GunSO GetGunSO() {
        return gunSO;
    }

    public GunModel GetGunModel() {
        return gunModel;
    }

    public float GetMaxRange() {
        return maxRange;
    }

    public static Gun Spawn(
        GunSO gunSO,
        Transform parent,
        int cellSize,
        bool isShooterEnemy,
        bool friendlyFire
    ) {
        GameObject gameObject = new(gunSO.gunName);
        gameObject.transform.SetParent(parent, false);
        gameObject.transform.localPosition = gunSO.modelPosition;

        Gun gun = gameObject.AddComponent<Gun>();

        gun.gunModel = Instantiate(
            gunSO.modelPrefab,
            gun.transform
        );
        gun.gunModel.transform.localScale = gunSO.modelScale;

        gun.gunSO = gunSO;
        gun.maxRange = gunSO.shootConfigurationSO.maxRangeInGrid * (float)cellSize;
        gun.isShooterEnemy = isShooterEnemy;
        gun.friendlyFire = friendlyFire;

        return gun;
    }
}
