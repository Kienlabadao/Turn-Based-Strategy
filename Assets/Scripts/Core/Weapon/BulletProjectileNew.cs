using System;
using System.Collections;
using UnityEngine;

public class BulletProjectileNew : MonoBehaviour {
    private TrailRenderer trailRenderer;
    private Vector3 startPoint;
    private Vector3 endPoint;
    private RaycastHit hit;
    private float baseDamage;
    private bool isShooterEnemy;
    private bool friendlyFire;
    private Action onDespawnAction;
    private float bulletSpeed;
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
        }

        yield return new WaitForSeconds(trailDuration);
        yield return null;

        trailRenderer.emitting = false;

        onDespawnAction?.Invoke();
    }

    private void InitializeTrail(TrailConfigurationSO trailConfigurationSO) {
        trailRenderer.colorGradient = trailConfigurationSO.gradientColor;
        trailRenderer.material = trailConfigurationSO.material;
        trailRenderer.widthCurve = trailConfigurationSO.widthCurve;
        trailRenderer.time = trailConfigurationSO.duration;
        trailRenderer.minVertexDistance = trailConfigurationSO.minVertexDistance;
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
        ShootConfigurationSO shootConfigurationSO = gunSO.shootConfigurationSO;
        TrailConfigurationSO trailConfigurationSO = gunSO.trailConfigurationSO;

        baseDamage = shootConfigurationSO.baseDamage;
        bulletSpeed = shootConfigurationSO.bulletSpeed;
        trailDuration = trailConfigurationSO.duration;
        //this.baseDamage = baseDamage;

        this.startPoint = startPoint;
        this.endPoint = endPoint;
        this.hit = hit;
        this.isShooterEnemy = isShooterEnemy;
        this.friendlyFire = friendlyFire;
        this.onDespawnAction = onDespawnAction;

        InitializeTrail(trailConfigurationSO);

        StartCoroutine(HandleMovement());
    }
}
