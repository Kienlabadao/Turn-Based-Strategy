using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class BulletSpawnManager : MonoBehaviour {
    public static BulletSpawnManager Instance { get; private set; }

    private const int BULLET_POOL_INITIAL_SIZE = 10;
    private const int BULLET_POOL_MAX_SIZE = 30;

    private PrefabPool<BulletProjectile> bulletPool;

    private void Awake() {
        if (Instance && Instance != this) {
            Debug.LogError($"There is more than one BulletSpawnManager instance! {transform} - {Instance}");
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start() {
        bulletPool = new PrefabPool<BulletProjectile>(
            createFunc: () => {
                GameObject bulletGameObject = new("Bullet");
                bulletGameObject.transform.SetParent(transform, false);

                return bulletGameObject.AddComponent<BulletProjectile>();
            },
            initialSize: BULLET_POOL_INITIAL_SIZE,
            maxSize: BULLET_POOL_MAX_SIZE,
            preWarm: false
        );
    }

    private void OnDestroy() {
        bulletPool?.Clear();
    }

    public BulletProjectile SpawnBullet(
        GunSO gunSO,
        Vector3 startPoint,
        Vector3 endPoint,
        RaycastHit hit,
        bool isShooterEnemy,
        bool friendlyFire
    ) {
        BulletProjectile bullet = bulletPool.Get();

        bullet.Initialize(
            gunSO,
            startPoint,
            endPoint,
            hit,
            isShooterEnemy,
            friendlyFire,
            () => {
                bulletPool.Release(bullet);
            });

        return bullet;
    }
}
