using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BulletProjectile : MonoBehaviour {
    [SerializeField] private ParticleSystem bulletHitVfxPrefab;
    [SerializeField] private LayerMask hitLayerMask;
    [SerializeField] private float bulletRadius = .01f;
    [SerializeField] private float moveSpeed = 200f;
    [SerializeField] private float hitPositionOffsetDistance = .5f;
    [SerializeField] private float despawnTimerMax = 2f;
    [SerializeField] private float hitDespawnTimerMax = .2f;
    [SerializeField] private bool friendlyFire = false;

    private Rigidbody rigidbody;
    private Unit targetUnit = null;
    private Vector3 moveDirection;
    private float despawnTimer;
    private float baseDamage;
    private bool isInitialized;
    private bool isShooterUnitEnemy;
    private bool isDespawning = false;

    private void Awake() {
        rigidbody = GetComponent<Rigidbody>();

        despawnTimer = despawnTimerMax;
    }

    private void Update() {
        if (isInitialized) {
            HandleDespawn();
        }
    }

    private void FixedUpdate() {
        if (isInitialized && !isDespawning) {
            HandleMovement();
        }
    }

    private void HandleMovement() {
        float distance = moveSpeed * Time.fixedDeltaTime;

        if (Physics.SphereCast(
            transform.position,
            bulletRadius,
            moveDirection,
            out RaycastHit hit,
            distance,
            hitLayerMask
        )) {
            Debug.Log($"SphereCast hit: {hit.collider.name}");
            Debug.Log($"Hit point: {hit.point}");
            if (hit.collider.TryGetComponent(out IDamageable damageable)) {
                Debug.Log($"damageable");
                if (damageable is Unit unit) {
                    Debug.Log(unit.IsEnemy());
                    Debug.Log(isShooterUnitEnemy);
                    if (unit.IsEnemy() != isShooterUnitEnemy || friendlyFire) {
                        isDespawning = true;
                        despawnTimer = hitDespawnTimerMax;

                        unit.Damage(GetDamage());

                        Vector3 hitPosition = hit.point + moveDirection * hitPositionOffsetDistance;
                        rigidbody.MovePosition(hitPosition);

                        Instantiate(bulletHitVfxPrefab, hitPosition, Quaternion.identity);

                        return;
                    }
                } else {
                    damageable.Damage(GetDamage());
                }
            }
        }

        rigidbody.MovePosition(rigidbody.position + moveDirection * distance);
    }

    private void HandleDespawn() {
        despawnTimer -= Time.deltaTime;

        if (despawnTimer <= 0f) {
            Despawn();
        }
    }

    private float GetDamage() {
        return baseDamage;
    }

    private void Despawn() {
        Destroy(gameObject);
    }

    private void SetTarget(Unit targetUnit) {
        this.targetUnit = targetUnit;
        Debug.Log($"Target is null: {targetUnit == null}");
        Debug.Log($"Target reference: {targetUnit}");
        Debug.Log($"{targetUnit.GetHealthAmount()}");
        Debug.Log($"C# null: {ReferenceEquals(targetUnit, null)}");
        Vector3 targetShootPosition = targetUnit.GetWorldPosition();
        targetShootPosition.y = transform.position.y;

        moveDirection = (targetShootPosition - transform.position).normalized;
    }

    public void Initialize(
        Unit targetUnit,
        float baseDamage,
        bool isShooterUnitEnemy
    ) {
        this.baseDamage = baseDamage;
        this.isShooterUnitEnemy = isShooterUnitEnemy;

        SetTarget(targetUnit);

        isInitialized = true;
    }
}
