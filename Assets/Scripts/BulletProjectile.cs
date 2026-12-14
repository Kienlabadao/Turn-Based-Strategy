using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BulletProjectile : MonoBehaviour {
    public event EventHandler<OnUnitHitEventArgs> OnUnitHit;
    public class OnUnitHitEventArgs : EventArgs {
        public Unit hitUnit;
    }

    [SerializeField] private ParticleSystem bulletHitVfxPrefab;
    [SerializeField] private LayerMask hitLayerMask;
    [SerializeField] private float bulletRadius = .01f;
    [SerializeField] private float moveSpeed = 200f;
    [SerializeField] private float hitPositionOffsetDistance = .5f;
    [SerializeField] private float despawnTimerMax = 2f;
    [SerializeField] private float hitDespawnTimerMax = .2f;

    private Rigidbody rigidbody;
    private Vector3 moveDirection;
    private float despawnTimer;
    private float baseDamage;
    private bool isInitialized;
    private bool isShooterUnitEnemy;
    private bool isDespawning = false;
    private bool friendlyFire;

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
        bool isHit = false;

        if (Physics.SphereCast(
            transform.position,
            bulletRadius,
            moveDirection,
            out RaycastHit hit,
            distance,
            hitLayerMask
        )) {
            if (hit.collider.TryGetComponent(out IDamageable damageable)) {
                if (damageable is Unit unit) {
                    if (unit.IsEnemy() != isShooterUnitEnemy || friendlyFire) {
                        isHit = true;

                        OnUnitHit?.Invoke(this, new OnUnitHitEventArgs {
                            hitUnit = unit
                        });

                        unit.ReceiveHit(GetDamage(), hit.point, moveDirection);
                    }
                } else {
                    isHit = true;

                    damageable.Damage(GetDamage());
                }
            } else {
                isHit = true;
            }
        }

        if (isHit) {
            isDespawning = true;
            despawnTimer = hitDespawnTimerMax;

            Vector3 hitPosition = hit.point + moveDirection * hitPositionOffsetDistance;
            rigidbody.MovePosition(hitPosition);

            Instantiate(bulletHitVfxPrefab, hitPosition, Quaternion.identity);
        } else {
            rigidbody.MovePosition(rigidbody.position + moveDirection * distance);
        }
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

    public void Initialize(
        Vector3 shootPosition,
        float baseDamage,
        bool isShooterUnitEnemy,
        bool friendlyFire = false
    ) {
        this.baseDamage = baseDamage;
        this.isShooterUnitEnemy = isShooterUnitEnemy;
        this.friendlyFire = friendlyFire;
        moveDirection = (shootPosition - transform.position).normalized;

        isInitialized = true;
    }
}
