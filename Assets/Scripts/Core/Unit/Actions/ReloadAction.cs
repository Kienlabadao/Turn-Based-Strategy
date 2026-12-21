using System;
using System.Collections.Generic;

public class ReloadAction : BaseAction {
    private const float AIM_POSITION_FORWARD_OFFSET = 2f;

    public event EventHandler<OnReloadingStartedEventArgs> OnReloadingStarted;
    public class OnReloadingStartedEventArgs : EventArgs {
        public float reloadingDuration;
        public Action onSlidePulledAction;
        public Action onReloadingAnimationCompletedAction;
    }
    public event EventHandler OnReloadingEnded;

    private Gun gun;
    private bool isReloaded = false;

    private void Start() {
        SetGun(unit.GetCurrentGun());
    }

    private void OnReloadingAnimationCompleted() {
        if (!isReloaded) {
            Reload();
        }

        SetInactive();

        OnReloadingEnded?.Invoke(this, EventArgs.Empty);
    }

    private void OnSlidePulled() {
        Reload();
    }

    private void Reload() {
        gun.TryReload(out int _);

        isReloaded = true;
    }

    private List<GridPosition> GetValidActionGridPositionList(
        List<GridPosition> candidateGridPositionList
    ) {
        List<GridPosition> validActionGridPositionList = new();

        foreach (GridPosition testGridPosition in candidateGridPositionList) {
            if (IsValidActionGridPosition(testGridPosition)) {
                validActionGridPositionList.Add(testGridPosition);
            }
        }

        return validActionGridPositionList;
    }

    protected override ActionSO GetActionSORef() {
        return GameReferences.GetGameReferencesSO().actionReferencesSO.reloadActionSO;
    }

    public override void TakeAction(GridPosition _, Action onActionComplete) {
        isReloaded = false;

        UnitAimPointHandler.Instance.SetPosition(
            unit.GetShotPositionTransform().position +
            transform.forward * AIM_POSITION_FORWARD_OFFSET
        );

        OnReloadingStarted?.Invoke(this, new OnReloadingStartedEventArgs {
            reloadingDuration = gun.GetGunSO().ammoConfigSO.reloadDuration,
            onSlidePulledAction = OnSlidePulled,
            onReloadingAnimationCompletedAction = OnReloadingAnimationCompleted,
        });

        SetActive(onActionComplete);
    }

    public override bool IsValidActionGridPosition(GridPosition testGridPosition) {
        if (!base.IsValidActionGridPosition(testGridPosition)) {
            return false;
        }

        return unit.GetGridPosition() == testGridPosition;
    }

    public override List<GridPosition> GetValidActionGridPositionList() {
        return GetValidActionGridPositionList(GetInRangeGridPositionList());
    }

    public override List<GridPosition> GetInRangeGridPositionList() {
        List<GridPosition> validActionGridPositionList = new() {
            unit.GetGridPosition()
        };

        return validActionGridPositionList;
    }

    public void SetGun(Gun gun) {
        this.gun = gun;
    }
}
