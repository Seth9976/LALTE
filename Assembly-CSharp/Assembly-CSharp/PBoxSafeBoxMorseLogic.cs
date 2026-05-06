using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000138 RID: 312
[RequireComponent(typeof(PuzzleView))]
public class PBoxSafeBoxMorseLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000F0C RID: 3852 RVA: 0x00077204 File Offset: 0x00075404
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPushButtons = new List<PBoxSafeBoxMorseLogic.PushButton>();
		hSelectableObjects = new List<SelectableObject>();
		for (int i = 0; i < this.pushButtons.Length; i++)
		{
			PBoxSafeBoxMorseLogic.PushButton pushButton = new PBoxSafeBoxMorseLogic.PushButton();
			pushButton.hGameObject = this.pushButtons[i];
			if (pushButton.hGameObject != null)
			{
				pushButton.hSelectableObject = pushButton.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hPushButtons.Add(pushButton);
			hSelectableObjects.Add(pushButton.hSelectableObject);
		}
		this.m_hHandleButton = new PBoxSafeBoxMorseLogic.SafeBoxButton();
		this.m_hHandleButton.hGameObject = this.confirmButton;
		if (this.m_hHandleButton.hGameObject != null)
		{
			this.m_hHandleButton.hSelectableObject = this.m_hHandleButton.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hHandleButton.hSelectableObject);
		this.ApplyCustomSolution(this.correctCode);
	}

	// Token: 0x06000F0D RID: 3853 RVA: 0x00077308 File Offset: 0x00075508
	public override void ApplyCustomSolution(string sCode)
	{
		this.correctCode = sCode;
		this.m_hCorrectCode.Clear();
		for (int i = 0; i < this.correctCode.Length; i++)
		{
			this.m_hCorrectCode.Add((int)(this.correctCode[i] - '0'));
		}
	}

	// Token: 0x06000F0E RID: 3854 RVA: 0x00077358 File Offset: 0x00075558
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_bConfirmed = false;
		for (int i = 0; i < this.m_hPushButtons.Count; i++)
		{
			this.m_hPushButtons[i].nPushCount = 0;
			this.m_hPushButtons[i].fTimeSincePush = 0f;
		}
		for (int j = 0; j < this.codeIndication.Length; j++)
		{
			if (this.codeIndication[j] != null)
			{
				this.codeIndication[j].SetActive(false);
			}
		}
	}

	// Token: 0x06000F0F RID: 3855 RVA: 0x000773E1 File Offset: 0x000755E1
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
	}

	// Token: 0x06000F10 RID: 3856 RVA: 0x000773E3 File Offset: 0x000755E3
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
	}

	// Token: 0x06000F11 RID: 3857 RVA: 0x000773E8 File Offset: 0x000755E8
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_bConfirmed = false;
		for (int i = 0; i < this.m_hPushButtons.Count; i++)
		{
			this.m_hPushButtons[i].nPushCount = 0;
			this.m_hPushButtons[i].fTimeSincePush = 0f;
		}
		for (int j = 0; j < this.codeIndication.Length; j++)
		{
			if (this.codeIndication[j] != null)
			{
				this.codeIndication[j].SetActive(false);
			}
		}
		this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[0].hSelectableObject, true, true);
	}

	// Token: 0x06000F12 RID: 3858 RVA: 0x0007748F File Offset: 0x0007568F
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
	}

	// Token: 0x06000F13 RID: 3859 RVA: 0x00077498 File Offset: 0x00075698
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || hSelection == null || this.m_bConfirmed)
		{
			return false;
		}
		if (hSelection == this.m_hHandleButton.hSelectableObject)
		{
			this.m_bConfirmed = true;
			if (this.IsCorrectCode())
			{
				if (this.confirmOpenPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hHandleButton.hGameObject, this.confirmOpenPreset, 0f, false, false, false, false);
				}
			}
			else if (this.confirmLockedPreset != null)
			{
				this.m_hReactHandler.RequestEvents(this.m_hHandleButton.hGameObject, this.confirmLockedPreset, 0f, false, false, false, false);
			}
			this.m_hPuzzleView.RequestSelection(null, false, false);
			return true;
		}
		int i = 0;
		while (i < this.m_hPushButtons.Count)
		{
			PBoxSafeBoxMorseLogic.PushButton pushButton = this.m_hPushButtons[i];
			if (!(pushButton.hSelectableObject != hSelection))
			{
				if (this.m_hReactHandler.IsEventsFinished(pushButton.hGameObject))
				{
					if (this.pushDownPreset != null)
					{
						this.m_hReactHandler.RequestEvents(pushButton.hGameObject, this.pushDownPreset, 0f, false, false, false, false);
					}
					if (i < this.codeIndication.Length && this.codeIndication[i].activeSelf)
					{
						pushButton.nPushCount = 0;
						this.codeIndication[i].SetActive(false);
					}
					pushButton.nPushCount++;
					pushButton.fTimeSincePush = 0f;
					return true;
				}
				break;
			}
			else
			{
				i++;
			}
		}
		return false;
	}

	// Token: 0x06000F14 RID: 3860 RVA: 0x00077630 File Offset: 0x00075830
	private int GetSelectedButtonIndex(GameObject hSelectedObject)
	{
		for (int i = 0; i < this.pushButtons.Length; i++)
		{
			if (this.pushButtons[i] != null && this.pushButtons[i] == hSelectedObject)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000F15 RID: 3861 RVA: 0x00077674 File Offset: 0x00075874
	private bool IsCorrectCode()
	{
		bool flag = this.m_hPushButtons.Count == this.m_hCorrectCode.Count;
		if (flag)
		{
			for (int i = 0; i < this.m_hPushButtons.Count; i++)
			{
				if (this.m_hPushButtons[i].nPushCount != this.m_hCorrectCode[i])
				{
					flag = false;
				}
			}
		}
		return flag;
	}

	// Token: 0x06000F16 RID: 3862 RVA: 0x000776D8 File Offset: 0x000758D8
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_bConfirmed)
		{
			return;
		}
		if (!(hSelection != null))
		{
			this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[0].hSelectableObject, false, false);
			return;
		}
		int selectedButtonIndex = this.GetSelectedButtonIndex(hSelection.gameObject);
		int num = selectedButtonIndex;
		if (num == -1)
		{
			if (nInput == SGMenuNavigator.INPUTDIR.RIGHT)
			{
				num = 0;
			}
		}
		else if (nInput != SGMenuNavigator.INPUTDIR.RIGHT)
		{
			if (nInput == SGMenuNavigator.INPUTDIR.LEFT)
			{
				num--;
			}
		}
		else if (num < this.pushButtons.Length - 1)
		{
			num++;
		}
		if (num == selectedButtonIndex)
		{
			interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
			return;
		}
		this.m_nPrevButtonIndex = selectedButtonIndex;
		if (num != -1)
		{
			this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[num].hSelectableObject, false, false);
			return;
		}
		this.m_hPuzzleView.RequestSelection(this.m_hHandleButton.hSelectableObject, false, false);
	}

	// Token: 0x06000F17 RID: 3863 RVA: 0x000777DC File Offset: 0x000759DC
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		for (int i = 0; i < this.m_hPushButtons.Count; i++)
		{
			PBoxSafeBoxMorseLogic.PushButton pushButton = this.m_hPushButtons[i];
			if (pushButton.nPushCount != 0)
			{
				pushButton.fTimeSincePush += fDeltaTime;
			}
		}
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime))
		{
			for (int j = 0; j < this.m_hPushButtons.Count; j++)
			{
				PBoxSafeBoxMorseLogic.PushButton pushButton2 = this.m_hPushButtons[j];
				if (pushButton2.nPushCount != 0 && pushButton2.fTimeSincePush >= 0.8f)
				{
					GameObject gameObject = ((j < this.codeIndication.Length) ? this.codeIndication[j] : null);
					if (gameObject != null && !gameObject.activeSelf)
					{
						gameObject.SetActive(true);
						this.m_hReactHandler.ClearEvents(gameObject);
						if (this.codeIndicationPreset != null)
						{
							this.m_hReactHandler.RequestEvents(gameObject, this.codeIndicationPreset, 0f, false, false, false, false);
							this.m_hReactHandler.UpdateEvents(0f);
						}
					}
				}
			}
			if ((!this.m_bSolved && !this.m_bFailed && this.m_bConfirmed) || SGFW.IsDebugSolveRequested())
			{
				this.m_bSolved = this.IsCorrectCode() || SGFW.IsDebugSolveRequested();
				this.m_bFailed = !this.m_bSolved;
				base.OnSolutionAttempt();
				this.m_hPuzzleView.RequestSelection(null, false, false);
				if (this.m_bSolved)
				{
					for (int k = 0; k < this.solvedEvents.Count; k++)
					{
						PuzzleViewLogicShared.PuzzleSolutionEvent puzzleSolutionEvent = this.solvedEvents[k];
						if (puzzleSolutionEvent.hReactPreset != null)
						{
							this.m_hReactHandler.RequestEvents(puzzleSolutionEvent.hTarget, puzzleSolutionEvent.hReactPreset, 0f, false, false, false, false);
						}
					}
				}
			}
		}
	}

	// Token: 0x040010E6 RID: 4326
	[HideInInspector]
	public string correctCode = string.Empty;

	// Token: 0x040010E7 RID: 4327
	[HideInInspector]
	public DocumentAsset hintDocument;

	// Token: 0x040010E8 RID: 4328
	[HideInInspector]
	public Interact hintInteractInRoom;

	// Token: 0x040010E9 RID: 4329
	[HideInInspector]
	public GameObject[] pushButtons = new GameObject[4];

	// Token: 0x040010EA RID: 4330
	[HideInInspector]
	public ReactPreset pushDownPreset;

	// Token: 0x040010EB RID: 4331
	[HideInInspector]
	public GameObject confirmButton;

	// Token: 0x040010EC RID: 4332
	[HideInInspector]
	public ReactPreset confirmOpenPreset;

	// Token: 0x040010ED RID: 4333
	[HideInInspector]
	public ReactPreset confirmLockedPreset;

	// Token: 0x040010EE RID: 4334
	[HideInInspector]
	public GameObject[] codeIndication = new GameObject[4];

	// Token: 0x040010EF RID: 4335
	[HideInInspector]
	public ReactPreset codeIndicationPreset;

	// Token: 0x040010F0 RID: 4336
	private bool m_bConfirmed;

	// Token: 0x040010F1 RID: 4337
	private List<int> m_hCorrectCode = new List<int>();

	// Token: 0x040010F2 RID: 4338
	private int m_nPrevButtonIndex = -1;

	// Token: 0x040010F3 RID: 4339
	private PBoxSafeBoxMorseLogic.SafeBoxButton m_hHandleButton;

	// Token: 0x040010F4 RID: 4340
	private List<PBoxSafeBoxMorseLogic.PushButton> m_hPushButtons;

	// Token: 0x020003A5 RID: 933
	protected class PushButton
	{
		// Token: 0x040027C3 RID: 10179
		public int nPushCount;

		// Token: 0x040027C4 RID: 10180
		public float fTimeSincePush;

		// Token: 0x040027C5 RID: 10181
		public GameObject hGameObject;

		// Token: 0x040027C6 RID: 10182
		public SelectableObject hSelectableObject;
	}

	// Token: 0x020003A6 RID: 934
	protected class SafeBoxButton
	{
		// Token: 0x040027C7 RID: 10183
		public GameObject hGameObject;

		// Token: 0x040027C8 RID: 10184
		public SelectableObject hSelectableObject;
	}
}
