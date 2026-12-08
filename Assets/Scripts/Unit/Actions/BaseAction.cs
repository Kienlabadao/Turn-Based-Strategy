using System;
using UnityEngine;

[RequireComponent(typeof(Unit))]
public abstract class BaseAction : MonoBehaviour {
    protected Unit unit;
    protected bool isActive = false;
    protected Action onActionComplete;

    protected virtual void Awake() {
        unit = GetComponent<Unit>();
    }

    protected void SetActive(Action onActionComplete) {
        isActive = true;
        this.onActionComplete = onActionComplete;
    }

    protected void SetInactive() {
        isActive = false;
        onActionComplete?.Invoke();
    }

    public bool IsActive() {
        return isActive;
    }
}
