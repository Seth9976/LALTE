using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x0200011A RID: 282
[RequireComponent(typeof(PuzzleView))]
public class CPanelNineLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000D54 RID: 3412 RVA: 0x00060AB3 File Offset: 0x0005ECB3
	protected override bool WantsControllerAudio()
	{
		return false;
	}

	// Token: 0x06000D55 RID: 3413 RVA: 0x00060AB8 File Offset: 0x0005ECB8
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hLevelReactHandler = SGFW.GameLogic.LevelLogic.GetReactHandler();
		hSelectableObjects = new List<SelectableObject>();
		for (int i = 0; i < this.panelButtons.Length; i++)
		{
			CPanelNineLogic.PanelButton panelButton = new CPanelNineLogic.PanelButton();
			panelButton.hGameObject = this.panelButtons[i];
			if (panelButton.hGameObject != null)
			{
				panelButton.hSelectableObject = panelButton.hGameObject.AddComponent<SelectableObject>();
				panelButton.hTransform = this.panelButtons[i].transform;
				panelButton.hInitialTransform.CopyFromTransform(panelButton.hTransform);
			}
			hSelectableObjects.Add(panelButton.hSelectableObject);
			CPanelNineLogic.ButtonInRoom buttonInRoom = new CPanelNineLogic.ButtonInRoom();
			if (this.panelButtonsInRoom[i] != null)
			{
				buttonInRoom.hGameObject = this.panelButtonsInRoom[i];
				buttonInRoom.hTransform = buttonInRoom.hGameObject.transform;
				buttonInRoom.hInitialTransform.CopyFromTransform(buttonInRoom.hTransform);
			}
			this.m_hPanelButtons.Add(panelButton);
			this.m_hPanelButtonsInRoom.Add(buttonInRoom);
		}
	}

	// Token: 0x06000D56 RID: 3414 RVA: 0x00060BDA File Offset: 0x0005EDDA
	public override void GetNonBatchableObjects(List<GameObject> hNonBatchableObjects)
	{
		hNonBatchableObjects.AddRange(this.panelButtonsInRoom);
	}

	// Token: 0x06000D57 RID: 3415 RVA: 0x00060BE8 File Offset: 0x0005EDE8
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_bConfirmIsPushed = false;
		for (int i = 0; i < this.m_hPanelButtons.Count; i++)
		{
			CPanelNineLogic.PanelButton panelButton = this.m_hPanelButtons[i];
			if (!bLoadState)
			{
				panelButton.bIsPushed = false;
			}
			panelButton.hInitialTransform.CopyToTransform(panelButton.hTransform);
			CPanelNineLogic.ButtonInRoom buttonInRoom = this.m_hPanelButtonsInRoom[i];
			if (buttonInRoom.hGameObject != null)
			{
				this.m_hLevelReactHandler.ClearEvents(buttonInRoom.hGameObject);
				buttonInRoom.hInitialTransform.CopyToTransform(buttonInRoom.hTransform);
				if (panelButton.bIsPushed && this.pushDownPreset != null)
				{
					this.m_hLevelReactHandler.RequestEvents(buttonInRoom.hGameObject, this.pushDownPreset, this.pushDownPreset.GetTotalDuration(), false, false, true, false);
				}
			}
		}
	}

	// Token: 0x06000D58 RID: 3416 RVA: 0x00060CC0 File Offset: 0x0005EEC0
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			CPanelNineLogic.CPANELNINESTATE cpanelninestate = (CPanelNineLogic.CPANELNINESTATE)objectstate;
			for (int i = 0; i < this.m_hPanelButtons.Count; i++)
			{
				this.m_hPanelButtons[i].bIsPushed = cpanelninestate.hButtonIsPushed[i];
			}
			this.OnPuzzleViewReset(true);
		}
	}

	// Token: 0x06000D59 RID: 3417 RVA: 0x00060D20 File Offset: 0x0005EF20
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
		CPanelNineLogic.CPANELNINESTATE cpanelninestate = new CPanelNineLogic.CPANELNINESTATE();
		for (int i = 0; i < this.m_hPanelButtons.Count; i++)
		{
			cpanelninestate.hButtonIsPushed.Add(this.m_hPanelButtons[i].bIsPushed);
		}
		hSaveData.hObjectStates.Add(this, cpanelninestate);
	}

	// Token: 0x06000D5A RID: 3418 RVA: 0x00060D74 File Offset: 0x0005EF74
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_bConfirmIsPushed = false;
		for (int i = 0; i < this.m_hPanelButtons.Count; i++)
		{
			CPanelNineLogic.PanelButton panelButton = this.m_hPanelButtons[i];
			if (panelButton.bIsPushed)
			{
				this.m_hPuzzleView.RequestSelection(panelButton.hSelectableObject, true, true);
				if (this.pushDownPreset != null)
				{
					this.m_hReactHandler.RequestEvents(panelButton.hGameObject, this.pushDownPreset, this.pushDownPreset.GetTotalDuration(), false, false, true, false);
				}
			}
		}
	}

	// Token: 0x06000D5B RID: 3419 RVA: 0x00060E00 File Offset: 0x0005F000
	public void OnPuzzleViewDeactivate()
	{
		for (int i = 0; i < this.m_hPanelButtons.Count; i++)
		{
			CPanelNineLogic.PanelButton panelButton = this.m_hPanelButtons[i];
			CPanelNineLogic.ButtonInRoom buttonInRoom = this.m_hPanelButtonsInRoom[i];
			if (buttonInRoom.hGameObject != null)
			{
				this.m_hLevelReactHandler.ClearEvents(buttonInRoom.hGameObject);
				buttonInRoom.hInitialTransform.CopyToTransform(buttonInRoom.hTransform);
				if (panelButton.bIsPushed && this.pushDownPreset != null)
				{
					this.m_hLevelReactHandler.RequestEvents(buttonInRoom.hGameObject, this.pushDownPreset, this.pushDownPreset.GetTotalDuration(), false, false, true, false);
				}
			}
		}
		base.SharedPuzzleViewDeactivate();
	}

	// Token: 0x06000D5C RID: 3420 RVA: 0x00060EB8 File Offset: 0x0005F0B8
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || this.m_bConfirmIsPushed)
		{
			return false;
		}
		if (this.m_hReactHandler.GetTimeSinceReactsFinished() > 0f)
		{
			for (int i = 0; i < this.m_hPanelButtons.Count; i++)
			{
				CPanelNineLogic.PanelButton panelButton = this.m_hPanelButtons[i];
				if (!(panelButton.hSelectableObject == hSelection) && panelButton.bIsPushed)
				{
					panelButton.bIsPushed = false;
					if (this.pushRestorePreset != null)
					{
						this.m_hReactHandler.RequestEvents(panelButton.hGameObject, this.pushRestorePreset, 0f, false, false, false, false);
					}
				}
			}
			for (int j = 0; j < this.m_hPanelButtons.Count; j++)
			{
				CPanelNineLogic.PanelButton panelButton2 = this.m_hPanelButtons[j];
				if (!(panelButton2.hSelectableObject != hSelection))
				{
					if (!panelButton2.bIsPushed)
					{
						panelButton2.bIsPushed = true;
						if (this.pushDownPreset != null)
						{
							this.m_hReactHandler.RequestEvents(panelButton2.hGameObject, this.pushDownPreset, 0f, false, false, false, false);
						}
						this.m_bConfirmIsPushed = true;
						this.m_hPuzzleView.RequestSelection(null, false, false);
						return true;
					}
					if (this.noPushPreset != null)
					{
						this.m_hReactHandler.RequestEvents(panelButton2.hGameObject, this.noPushPreset, 0f, false, false, false, false);
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000D5D RID: 3421 RVA: 0x00061020 File Offset: 0x0005F220
	private int GetSelectedButtonIndex(GameObject hSelectedObject)
	{
		for (int i = 0; i < this.panelButtons.Length; i++)
		{
			if (this.panelButtons[i] != null && this.panelButtons[i] == hSelectedObject)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000D5E RID: 3422 RVA: 0x00061064 File Offset: 0x0005F264
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_bConfirmIsPushed)
		{
			return;
		}
		if (!(hSelection != null))
		{
			this.m_hPuzzleView.RequestSelection(this.m_hPanelButtons[0].hSelectableObject, false, false);
			return;
		}
		int selectedButtonIndex = this.GetSelectedButtonIndex(hSelection.gameObject);
		int num = selectedButtonIndex;
		if (num != -1)
		{
			int num2 = num / 3;
			int num3 = num % 3;
			switch (nInput)
			{
			case SGMenuNavigator.INPUTDIR.UP:
				if (num2 > 0)
				{
					num -= 3;
				}
				break;
			case SGMenuNavigator.INPUTDIR.RIGHT:
				if (num3 < 2)
				{
					num++;
				}
				break;
			case SGMenuNavigator.INPUTDIR.DOWN:
				if (num2 < 2)
				{
					num += 3;
				}
				break;
			case SGMenuNavigator.INPUTDIR.LEFT:
				if (num3 > 0)
				{
					num--;
				}
				break;
			}
		}
		if (num != selectedButtonIndex)
		{
			this.m_hPuzzleView.RequestSelection(this.m_hPanelButtons[num].hSelectableObject, false, false);
			return;
		}
		interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
	}

	// Token: 0x06000D5F RID: 3423 RVA: 0x00061168 File Offset: 0x0005F368
	public bool CheckSolution()
	{
		for (int i = 0; i < this.m_hPanelButtons.Count; i++)
		{
			if (this.m_hPanelButtons[i].bIsPushed && CatacombMazeLogic.IsInitiated)
			{
				return CatacombMazeLogic.Instance.ResolveMazeTileIndex(this.mazeTile) == i;
			}
		}
		return false;
	}

	// Token: 0x06000D60 RID: 3424 RVA: 0x000611BC File Offset: 0x0005F3BC
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime) && ((!this.m_bSolved && !this.m_bFailed && this.m_bConfirmIsPushed) || SGFW.IsDebugSolveRequested()))
		{
			this.m_bSolved = this.CheckSolution();
			if (SGFW.IsDebugSolveRequested())
			{
				this.m_bSolved = true;
			}
			else if (this.m_bSolved)
			{
				for (int i = 0; i < this.solvedDependencies.Count; i++)
				{
					CPanelNineLogic cpanelNineLogic = this.solvedDependencies[i];
					if (cpanelNineLogic != null && !cpanelNineLogic.CheckSolution())
					{
						this.m_bSolved = false;
					}
				}
			}
			this.m_bFailed = !this.m_bSolved;
			base.OnSolutionAttempt();
		}
	}

	// Token: 0x04000EA2 RID: 3746
	[HideInInspector]
	public int mazeTile;

	// Token: 0x04000EA3 RID: 3747
	[HideInInspector]
	public GameObject[] panelButtons = new GameObject[9];

	// Token: 0x04000EA4 RID: 3748
	[HideInInspector]
	public ReactPreset pushDownPreset;

	// Token: 0x04000EA5 RID: 3749
	[HideInInspector]
	public ReactPreset noPushPreset;

	// Token: 0x04000EA6 RID: 3750
	[HideInInspector]
	public ReactPreset pushRestorePreset;

	// Token: 0x04000EA7 RID: 3751
	[HideInInspector]
	public GameObject[] panelButtonsInRoom = new GameObject[9];

	// Token: 0x04000EA8 RID: 3752
	[HideInInspector]
	public List<CPanelNineLogic> solvedDependencies = new List<CPanelNineLogic>();

	// Token: 0x04000EA9 RID: 3753
	private List<CPanelNineLogic.PanelButton> m_hPanelButtons = new List<CPanelNineLogic.PanelButton>();

	// Token: 0x04000EAA RID: 3754
	private List<CPanelNineLogic.ButtonInRoom> m_hPanelButtonsInRoom = new List<CPanelNineLogic.ButtonInRoom>();

	// Token: 0x04000EAB RID: 3755
	private bool m_bConfirmIsPushed;

	// Token: 0x04000EAC RID: 3756
	private ReactHandler m_hLevelReactHandler;

	// Token: 0x02000363 RID: 867
	protected class PanelButton
	{
		// Token: 0x040026D1 RID: 9937
		public bool bIsPushed;

		// Token: 0x040026D2 RID: 9938
		public GameObject hGameObject;

		// Token: 0x040026D3 RID: 9939
		public SelectableObject hSelectableObject;

		// Token: 0x040026D4 RID: 9940
		public Transform hTransform;

		// Token: 0x040026D5 RID: 9941
		public SGTransitionData hInitialTransform = new SGTransitionData();
	}

	// Token: 0x02000364 RID: 868
	protected class ButtonInRoom
	{
		// Token: 0x040026D6 RID: 9942
		public GameObject hGameObject;

		// Token: 0x040026D7 RID: 9943
		public Transform hTransform;

		// Token: 0x040026D8 RID: 9944
		public SGTransitionData hInitialTransform = new SGTransitionData();
	}

	// Token: 0x02000365 RID: 869
	public class CPANELNINESTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001E07 RID: 7687 RVA: 0x000EE260 File Offset: 0x000EC460
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.hButtonIsPushed.Clear();
			for (int i = 0; i < 9; i++)
			{
				bool flag = hBinaryReader.ReadBoolean();
				this.hButtonIsPushed.Add(flag);
			}
		}

		// Token: 0x06001E08 RID: 7688 RVA: 0x000EE298 File Offset: 0x000EC498
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			for (int i = 0; i < 9; i++)
			{
				hBinaryWriter.Write(this.hButtonIsPushed[i]);
			}
		}

		// Token: 0x040026D9 RID: 9945
		public List<bool> hButtonIsPushed = new List<bool>();
	}
}
