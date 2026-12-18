using System;
using UnityEngine;

public interface IDamageable {
    public event EventHandler<OnDamagedEventArgs> OnDamaged;
    public class OnDamagedEventArgs : EventArgs {
        public Vector3? hitPosition;
        public Vector3? hitDirection;
    }
    public event EventHandler<OnDeadEventArgs> OnDead;
    public class OnDeadEventArgs : EventArgs {
        public Vector3? hitPosition;
        public Vector3? hitDirection;
    }

    public void Damage(
        float damageAmount,
        Vector3? hitPosition = null,
        Vector3? hitDirection = null
    );
}
