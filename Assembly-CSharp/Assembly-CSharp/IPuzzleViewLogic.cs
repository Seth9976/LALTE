using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000124 RID: 292
public interface IPuzzleViewLogic
{
	// Token: 0x06000DEC RID: 3564
	void Init(out List<SelectableObject> hSelectableObjects);

	// Token: 0x06000DED RID: 3565
	void GetNonBatchableObjects(List<GameObject> hNonBatchableObjects);

	// Token: 0x06000DEE RID: 3566
	void RandomizeSolution();

	// Token: 0x06000DEF RID: 3567
	void ApplyCustomSolution(string sCode);

	// Token: 0x06000DF0 RID: 3568
	bool UseCustomLookAtSelection();

	// Token: 0x06000DF1 RID: 3569
	SelectableObject GetLookAtSelection();

	// Token: 0x06000DF2 RID: 3570
	void ApplyCustomLookAtSelection(PuzzleView.PuzzleViewCamera hPuzzleCamera, out Vector3 vCameraPosition, out Quaternion qCameraRotation);

	// Token: 0x06000DF3 RID: 3571
	bool IsPuzzleViewSolved(out float fTimeSinceSolved);

	// Token: 0x06000DF4 RID: 3572
	bool IsPuzzleViewFinished(out Interact hInteract);

	// Token: 0x06000DF5 RID: 3573
	void OnPuzzleViewReset(bool bLoadState = false);

	// Token: 0x06000DF6 RID: 3574
	void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData);

	// Token: 0x06000DF7 RID: 3575
	void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData);

	// Token: 0x06000DF8 RID: 3576
	void OnPuzzleViewActivate();

	// Token: 0x06000DF9 RID: 3577
	void OnPuzzleViewDeactivate();

	// Token: 0x06000DFA RID: 3578
	bool OnPuzzleViewConfirm(SelectableObject hSelection);

	// Token: 0x06000DFB RID: 3579
	bool OnPuzzleViewConfirmRelease(SelectableObject hSelection);

	// Token: 0x06000DFC RID: 3580
	void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null);

	// Token: 0x06000DFD RID: 3581
	void OnPuzzleViewUpdate(float fDeltaTime);
}
