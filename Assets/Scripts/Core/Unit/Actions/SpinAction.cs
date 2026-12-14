using System;
using System.Collections.Generic;
using UnityEngine;

public class SpinAction : BaseAction {
    private const float FULL_ROTATION_DEGREES = 360f;

    private float totalSpinAmount;

    private void Update() {
        if (!isActive) {
            return;
        }

        float spinAmount = FULL_ROTATION_DEGREES * Time.deltaTime;

        transform.eulerAngles += new Vector3(0f, spinAmount, 0f);
        totalSpinAmount += spinAmount;

        if (totalSpinAmount >= FULL_ROTATION_DEGREES) {
            SetInactive();
        }
    }

    protected override ActionSO GetActionSORef() {
        return GameReferences.GetGameReferencesSO().actionReferencesSO.spinActionSO;
    }

    public override void TakeAction(GridPosition _, Action onActionComplete) {
        totalSpinAmount = 0f;

        SetActive(onActionComplete);
    }

    public override bool IsValidActionGridPosition(GridPosition testGridPosition) {
        if (!base.IsValidActionGridPosition(testGridPosition)) {
            return false;
        }

        return unit.GetGridPosition() == testGridPosition;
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

    public override List<GridPosition> GetValidActionGridPositionList() {
        return GetValidActionGridPositionList(GetInRangeGridPositionList());
    }

    public override List<GridPosition> GetInRangeGridPositionList() {
        List<GridPosition> validActionGridPositionList = new() {
            unit.GetGridPosition()
        };

        return validActionGridPositionList;
    }
}
