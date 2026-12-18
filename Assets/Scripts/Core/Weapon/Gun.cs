using UnityEngine;

public class Gun : MonoBehaviour {
    private GunSO gunSO;
    private GunModel gunModel;
    private float maxRange;
    private bool isShooterEnemy;
    private bool friendlyFire;
    private int clipSize;
    private float recoilCooldownTimer = 0f;
    private int currentAmmo;
    private int currentClipAmmo;

    private void Update() {
        if (recoilCooldownTimer > 0f) {
            recoilCooldownTimer -= Time.deltaTime;
        }
    }

    public bool TryShoot(Vector3 targetPosition) {
        if (currentClipAmmo > 0 && recoilCooldownTimer <= 0f) {
            recoilCooldownTimer = gunSO.shootConfigSO.fireRate;
            currentClipAmmo--;

            Vector3 shootPosition = gunModel.GetShootPositionTransform().position;
            Vector3 shootDirection = (targetPosition - shootPosition).normalized;

            if (Physics.Raycast(
                shootPosition,
                shootDirection,
                out RaycastHit hit,
                maxRange,
                gunSO.shootConfigSO.hitLayerMask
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

    public bool TryReload(out int reloadAmount) {
        reloadAmount = 0;

        if (CanReload()) {
            int maxReloadAmount = Mathf.Min(clipSize, currentAmmo);
            int remainingClipCapacity = clipSize - currentClipAmmo;
            reloadAmount = Mathf.Min(remainingClipCapacity, maxReloadAmount);

            currentClipAmmo += reloadAmount;
            currentAmmo -= reloadAmount;
            Debug.Log("Reload! CurrentAmmo: " + currentAmmo);
            return true;
        } else {
            return false;
        }
    }

    public bool CanReload() {
        return currentClipAmmo < clipSize && currentAmmo > 0;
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

    public void SetCurrentAmmo(int currentAmmo) {
        this.currentAmmo = currentAmmo;
    }

    public int GetCurrentAmmo() {
        return currentAmmo;
    }

    public static Gun Spawn(
        GunSO gunSO,
        Transform parent,
        int cellSize,
        bool isShooterEnemy,
        bool friendlyFire,
        int currentAmmo,
        int? currentClipAmmo = null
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
        gun.maxRange = gunSO.shootConfigSO.maxRangeInGrid * (float)cellSize;
        gun.isShooterEnemy = isShooterEnemy;
        gun.friendlyFire = friendlyFire;

        gun.clipSize = gunSO.ammoConfigSO.clipSize;
        gun.currentAmmo = currentAmmo;
        currentClipAmmo ??= gun.clipSize;
        gun.currentClipAmmo = Mathf.Clamp(currentClipAmmo.Value, 0, gun.clipSize);

        return gun;
    }
}
