using System;
using System.Collections;
using UnityEngine;

public class BulletProjectile : MonoBehaviour {
    private TrailRenderer trailRenderer;
    private GunSO gunSO;
    private Vector3 startPoint;
    private Vector3 endPoint;
    private RaycastHit hit;
    private bool isShooterEnemy;
    private bool friendlyFire;
    private Action onDespawnAction;
    private float bulletSpeed;
    private Vector3 bulletDirection;
    private float trailDuration;
    private float distance;
    private float remainingDistance;

    private void Awake() {
        trailRenderer = gameObject.AddComponent<TrailRenderer>();

        trailRenderer.emitting = false;
        trailRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    private IEnumerator HandleMovement() {
        transform.position = startPoint;

        yield return null;

        trailRenderer.emitting = true;

        distance = Vector3.Distance(startPoint, endPoint);
        remainingDistance = distance;

        while (remainingDistance > 0f) {
            transform.position = Vector3.Lerp(
                startPoint,
                endPoint,
                Mathf.Clamp01(1 - (remainingDistance / distance))
            );

            remainingDistance -= bulletSpeed * Time.deltaTime;

            yield return null;
        }

        transform.position = endPoint;

        if (hit.collider != null) {
            Debug.Log(hit);

            if (hit.collider.TryGetComponent(out IDamageable damageable)) {
                if (damageable is Unit unit) {
                    if (unit.IsEnemy() != isShooterEnemy || friendlyFire) {
                        Damage(unit);
                    }
                } else {
                    Damage(damageable);
                }
            }
        }

        yield return new WaitForSeconds(trailDuration);
        yield return null;

        trailRenderer.emitting = false;

        onDespawnAction?.Invoke();
    }

    private void Damage(IDamageable damageable) {
        damageable.Damage(
            gunSO.damageConfigSO.GetDamage(distance),
            hit.point,
            bulletDirection
        );
    }

    private void InitializeTrail(TrailConfigSO trailConfigSO) {
        trailRenderer.colorGradient = trailConfigSO.gradientColor;
        trailRenderer.material = trailConfigSO.material;
        trailRenderer.widthCurve = trailConfigSO.widthCurve;
        trailRenderer.time = trailConfigSO.duration;
        trailRenderer.minVertexDistance = trailConfigSO.minVertexDistance;
    }

    public void Initialize(
        GunSO gunSO,
        Vector3 startPoint,
        Vector3 endPoint,
        RaycastHit hit,
        bool isShooterEnemy,
        bool friendlyFire,
        Action onDespawnAction
    ) {
        ShootConfigSO shootConfigSO = gunSO.shootConfigSO;
        TrailConfigSO trailConfigSO = gunSO.trailConfigSO;

        this.gunSO = gunSO;
        this.startPoint = startPoint;
        this.endPoint = endPoint;
        this.hit = hit;
        this.isShooterEnemy = isShooterEnemy;
        this.friendlyFire = friendlyFire;
        this.onDespawnAction = onDespawnAction;

        bulletSpeed = shootConfigSO.bulletSpeed;
        trailDuration = trailConfigSO.duration;
        bulletDirection = (endPoint - startPoint).normalized;

        InitializeTrail(trailConfigSO);

        StartCoroutine(HandleMovement());
    }
}
