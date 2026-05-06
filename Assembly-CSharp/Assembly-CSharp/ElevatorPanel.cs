using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000FA RID: 250
[RequireComponent(typeof(PuzzleView))]
public class ElevatorPanel : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000C19 RID: 3097 RVA: 0x00057A98 File Offset: 0x00055C98
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(0, 1);
		hSelectableObjects = new List<SelectableObject>();
		this.m_hElevatorButtons = new List<ElevatorPanel.ElevatorButton>();
		hSelectableObjects = new List<SelectableObject>();
		List<GameObject> list = new List<GameObject>();
		list.Add(this.elevatorAlarm);
		list.AddRange(this.elevatorButtons);
		for (int i = 0; i < list.Count; i++)
		{
			ElevatorPanel.ElevatorButton elevatorButton = new ElevatorPanel.ElevatorButton();
			elevatorButton.hGameObject = list[i];
			if (elevatorButton.hGameObject != null)
			{
				elevatorButton.hSelectableObject = elevatorButton.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hElevatorButtons.Add(elevatorButton);
			hSelectableObjects.Add(elevatorButton.hSelectableObject);
		}
	}

	// Token: 0x06000C1A RID: 3098 RVA: 0x00057B56 File Offset: 0x00055D56
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
	}

	// Token: 0x06000C1B RID: 3099 RVA: 0x00057B5E File Offset: 0x00055D5E
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
	}

	// Token: 0x06000C1C RID: 3100 RVA: 0x00057B60 File Offset: 0x00055D60
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
	}

	// Token: 0x06000C1D RID: 3101 RVA: 0x00057B64 File Offset: 0x00055D64
	public void OnPuzzleViewActivate()
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		base.SharedPuzzleViewActivate();
		this.m_nCurrentFloorIndex = -1;
		this.m_nRequestedFloorIndex = -1;
		this.m_nSecretDoorAlarmPresses = 0;
		Elevator elevatorInRoom = levelLogic.GetElevatorInRoom(levelLogic.GetLorelei().GetCurrentRoom());
		if (elevatorInRoom != null)
		{
			this.m_nCurrentFloorIndex = elevatorInRoom.GetFloorIndex();
			int num = this.m_nCurrentFloorIndex + 1;
			if (num > 0 && num < this.m_hElevatorButtons.Count)
			{
				this.m_hPuzzleView.RequestSelection(this.m_hElevatorButtons[num].hSelectableObject, true, true);
			}
		}
	}

	// Token: 0x06000C1E RID: 3102 RVA: 0x00057BF5 File Offset: 0x00055DF5
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
	}

	// Token: 0x06000C1F RID: 3103 RVA: 0x00057C00 File Offset: 0x00055E00
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || hSelection == null || this.m_nRequestedFloorIndex != -1 || this.m_nSecretDoorAlarmPresses == 3)
		{
			return false;
		}
		int selectedButtonIndex = this.GetSelectedButtonIndex(hSelection);
		if (selectedButtonIndex != -1)
		{
			ElevatorPanel.ElevatorButton elevatorButton = this.m_hElevatorButtons[selectedButtonIndex];
			if (this.m_hReactHandler.IsEventsFinished(elevatorButton.hGameObject))
			{
				if (selectedButtonIndex > 0)
				{
					this.m_nRequestedFloorIndex = selectedButtonIndex - 1;
					if (this.pushPreset != null)
					{
						this.m_hReactHandler.RequestEvents(elevatorButton.hGameObject, this.pushPreset, 0f, false, false, false, false);
					}
				}
				else if (this.pushAlarmPreset != null)
				{
					this.m_hReactHandler.RequestEvents(elevatorButton.hGameObject, this.pushAlarmPreset, 0f, false, false, false, false);
					if (this.secretDoorInteract != null && !this.secretDoorInteract.HasBeenShown() && this.m_nCurrentFloorIndex == 3)
					{
						this.m_nSecretDoorAlarmPresses++;
					}
				}
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000C20 RID: 3104 RVA: 0x00057D10 File Offset: 0x00055F10
	public override bool IsPuzzleViewFinished(out Interact hInteract)
	{
		hInteract = null;
		if (this.m_nSecretDoorAlarmPresses == 3 && this.m_hReactHandler.IsEventsFinished(this.m_hElevatorButtons[0].hGameObject) && this.m_hReactHandler.GetTimeSinceReactsFinished() > this.secretDoorInteractDelay)
		{
			this.m_nSecretDoorAlarmPresses = 0;
			hInteract = this.secretDoorInteract;
			this.m_hPuzzleView.RequestSelection(null, false, false);
			return hInteract != null;
		}
		return base.IsPuzzleViewFinished(out hInteract);
	}

	// Token: 0x06000C21 RID: 3105 RVA: 0x00057D88 File Offset: 0x00055F88
	private int GetSelectedButtonIndex(SelectableObject hSelection)
	{
		for (int i = 0; i < this.m_hElevatorButtons.Count; i++)
		{
			if (this.m_hElevatorButtons[i].hSelectableObject != null && this.m_hElevatorButtons[i].hSelectableObject == hSelection)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000C22 RID: 3106 RVA: 0x00057DE0 File Offset: 0x00055FE0
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_nRequestedFloorIndex != -1 || this.m_nSecretDoorAlarmPresses == 3)
		{
			return;
		}
		if (!(hSelection != null))
		{
			this.m_hPuzzleView.RequestSelection(this.m_hElevatorButtons[0].hSelectableObject, false, false);
			return;
		}
		int selectedButtonIndex = this.GetSelectedButtonIndex(hSelection);
		int num = selectedButtonIndex;
		if (nInput != SGMenuNavigator.INPUTDIR.UP)
		{
			if (nInput == SGMenuNavigator.INPUTDIR.DOWN)
			{
				if (selectedButtonIndex > 0)
				{
					num = selectedButtonIndex - 1;
				}
			}
		}
		else if (selectedButtonIndex + 1 < this.m_hElevatorButtons.Count)
		{
			num = selectedButtonIndex + 1;
		}
		if (num != selectedButtonIndex)
		{
			this.m_hPuzzleView.RequestSelection(this.m_hElevatorButtons[num].hSelectableObject, false, false);
			return;
		}
		interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
	}

	// Token: 0x06000C23 RID: 3107 RVA: 0x00057EC0 File Offset: 0x000560C0
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime) && !this.m_bSolved && this.m_nRequestedFloorIndex != -1)
		{
			this.m_bSolved = true;
			this.m_fTimeSinceSolutionAttempt = 0f;
			this.m_hPuzzleView.RequestSelection(null, false, false);
			SGFW.GameLogic.LevelLogic.CallElevator(this.m_nRequestedFloorIndex, true);
		}
	}

	// Token: 0x04000D37 RID: 3383
	[HideInInspector]
	public ReactPreset pushPreset;

	// Token: 0x04000D38 RID: 3384
	[HideInInspector]
	public GameObject[] elevatorButtons = new GameObject[4];

	// Token: 0x04000D39 RID: 3385
	[HideInInspector]
	public GameObject elevatorAlarm;

	// Token: 0x04000D3A RID: 3386
	[HideInInspector]
	public ReactPreset pushAlarmPreset;

	// Token: 0x04000D3B RID: 3387
	[HideInInspector]
	public Interact secretDoorInteract;

	// Token: 0x04000D3C RID: 3388
	[HideInInspector]
	public float secretDoorInteractDelay = 1f;

	// Token: 0x04000D3D RID: 3389
	private int m_nCurrentFloorIndex = -1;

	// Token: 0x04000D3E RID: 3390
	private int m_nRequestedFloorIndex = -1;

	// Token: 0x04000D3F RID: 3391
	private List<ElevatorPanel.ElevatorButton> m_hElevatorButtons;

	// Token: 0x04000D40 RID: 3392
	private int m_nSecretDoorAlarmPresses;

	// Token: 0x02000322 RID: 802
	protected class ElevatorButton
	{
		// Token: 0x0400259C RID: 9628
		public GameObject hGameObject;

		// Token: 0x0400259D RID: 9629
		public SelectableObject hSelectableObject;
	}
}
