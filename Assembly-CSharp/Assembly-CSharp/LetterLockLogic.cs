using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x02000128 RID: 296
[RequireComponent(typeof(PuzzleView))]
public class LetterLockLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000E2A RID: 3626 RVA: 0x0006B714 File Offset: 0x00069914
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPuzzleView.GetMenuNavigator().SetCustomInputRepeatTime(0.4f, 0.05f);
		this.m_hPuzzleView.EnableConfirmRepeatMode();
		this.m_hWheelButtons = new List<LetterLockLogic.WheelButton>();
		hSelectableObjects = new List<SelectableObject>();
		this.m_hConfirmButton = new LetterLockLogic.ConfirmButton();
		this.m_hConfirmButton.hGameObject = this.confirmButton;
		if (this.m_hConfirmButton.hGameObject != null)
		{
			this.m_hConfirmButton.hSelectableObject = this.m_hConfirmButton.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hConfirmButton.hSelectableObject);
		for (int i = 0; i < this.wheelCount; i++)
		{
			LetterLockLogic.WheelButton wheelButton = new LetterLockLogic.WheelButton();
			wheelButton.hGameObject = this.wheelButtons[i];
			wheelButton.STEPANGLE = 360f / (float)this.lettersPerWheel;
			if (wheelButton.hGameObject != null)
			{
				wheelButton.hSelectableObject = wheelButton.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hWheelButtons.Add(wheelButton);
			hSelectableObjects.Add(wheelButton.hSelectableObject);
		}
		this.m_hLeftShakePresets.Clear();
		this.m_hRightShakePresets.Clear();
		for (int j = 0; j < this.leftSideShakePresets.Length; j++)
		{
			if (this.leftSideShakePresets[j] != null)
			{
				this.m_hLeftShakePresets.Add(this.leftSideShakePresets[j]);
			}
		}
		for (int k = 0; k < this.rightSideShakePresets.Length; k++)
		{
			if (this.rightSideShakePresets[k] != null)
			{
				this.m_hRightShakePresets.Add(this.rightSideShakePresets[k]);
			}
		}
		this.SnapWheelRotation();
	}

	// Token: 0x06000E2B RID: 3627 RVA: 0x0006B8CC File Offset: 0x00069ACC
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_nLastWheelIndex = 0;
		this.m_hConfirmButton.bIsPushed = false;
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			LetterLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null)
			{
				if (!bLoadState)
				{
					wheelButton.nCurrentStep = wheelButton.nInitialStep;
				}
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler((float)wheelButton.nCurrentStep * wheelButton.STEPANGLE, 0f, 0f);
			}
		}
	}

	// Token: 0x06000E2C RID: 3628 RVA: 0x0006B960 File Offset: 0x00069B60
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			LetterLockLogic.LETTERLOCKSTATE letterlockstate = (LetterLockLogic.LETTERLOCKSTATE)objectstate;
			for (int i = 0; i < letterlockstate.nWheelCount; i++)
			{
				this.m_hWheelButtons[i].nCurrentStep = letterlockstate.hCurrentSteps[i];
			}
			this.OnPuzzleViewReset(true);
		}
	}

	// Token: 0x06000E2D RID: 3629 RVA: 0x0006B9BC File Offset: 0x00069BBC
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
		LetterLockLogic.LETTERLOCKSTATE letterlockstate = new LetterLockLogic.LETTERLOCKSTATE();
		letterlockstate.nWheelCount = this.m_hWheelButtons.Count;
		letterlockstate.hCurrentSteps.Clear();
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			LetterLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			letterlockstate.hCurrentSteps.Add(wheelButton.nCurrentStep);
		}
		hSaveData.hObjectStates.Add(this, letterlockstate);
	}

	// Token: 0x06000E2E RID: 3630 RVA: 0x0006BA2C File Offset: 0x00069C2C
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			LetterLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null && wheelButton.nCurrentStep != -1)
			{
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler((float)wheelButton.nCurrentStep * wheelButton.STEPANGLE, 0f, 0f);
			}
		}
		this.m_hPuzzleView.RequestSelection(this.m_hWheelButtons[0].hSelectableObject, true, true);
	}

	// Token: 0x06000E2F RID: 3631 RVA: 0x0006BAC4 File Offset: 0x00069CC4
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		this.m_nLastWheelIndex = 0;
		this.m_hConfirmButton.bIsPushed = false;
	}

	// Token: 0x06000E30 RID: 3632 RVA: 0x0006BAE0 File Offset: 0x00069CE0
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || hSelection == null || this.m_hConfirmButton.bIsPushed)
		{
			return false;
		}
		if (this.m_hConfirmButton.hSelectableObject == hSelection)
		{
			if (this.m_hReactHandler.IsEventsFinished(this.m_hConfirmButton.hGameObject))
			{
				this.m_hConfirmButton.bIsPushed = true;
				if (this.confirmPushPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hConfirmButton.hGameObject, this.confirmPushPreset, 0f, false, false, false, false);
				}
				if (this.confirmPartPushPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.confirmButtonPart, this.confirmPartPushPreset, 0f, false, false, false, false);
				}
				return true;
			}
		}
		else
		{
			int i = 0;
			while (i < this.m_hWheelButtons.Count)
			{
				LetterLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
				if (!(wheelButton.hSelectableObject != hSelection))
				{
					if (this.m_hReactHandler.IsEventsFinished(wheelButton.hGameObject))
					{
						this.m_bSnapWheelRotation = true;
						if (this.wheelSpinPreset != null)
						{
							this.m_hReactHandler.RequestEvents(wheelButton.hGameObject, this.wheelSpinPreset, 0f, false, false, false, false);
						}
						if (i < this.m_hWheelButtons.Count / 2)
						{
							this.RequestLockShake(this.leftSideShakeParent, this.m_hLeftShakePresets, ref this.m_nLastLeftShakeIndex);
						}
						else
						{
							this.RequestLockShake(this.rightSideShakeParent, this.m_hRightShakePresets, ref this.m_nLastRightShakeIndex);
						}
						return true;
					}
					break;
				}
				else
				{
					i++;
				}
			}
		}
		return false;
	}

	// Token: 0x06000E31 RID: 3633 RVA: 0x0006BC80 File Offset: 0x00069E80
	private void RequestLockShake(GameObject hGameObject, List<ReactPreset> hPresets, ref int nLastIndex)
	{
		if (hGameObject == null || hPresets.Count == 0)
		{
			return;
		}
		int num = global::UnityEngine.Random.Range(0, hPresets.Count);
		while (num == nLastIndex && hPresets.Count > 1)
		{
			num = global::UnityEngine.Random.Range(0, hPresets.Count);
		}
		this.m_hReactHandler.RequestEvents(hGameObject, hPresets[num], 0f, false, true, false, false);
		nLastIndex = num;
	}

	// Token: 0x06000E32 RID: 3634 RVA: 0x0006BCE8 File Offset: 0x00069EE8
	private int GetSelectedWheelIndex(GameObject hSelectedObject)
	{
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			if (this.m_hWheelButtons[i].hGameObject != null && this.m_hWheelButtons[i].hGameObject == hSelectedObject)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000E33 RID: 3635 RVA: 0x0006BD40 File Offset: 0x00069F40
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_hConfirmButton.bIsPushed)
		{
			return;
		}
		if (!(hSelection != null))
		{
			this.m_hPuzzleView.RequestSelection(this.m_hWheelButtons[0].hSelectableObject, false, false);
			return;
		}
		if (this.m_hConfirmButton.hSelectableObject == hSelection)
		{
			if (nInput == SGMenuNavigator.INPUTDIR.DOWN)
			{
				this.m_hPuzzleView.RequestSelection(this.m_hWheelButtons[this.m_nLastWheelIndex].hSelectableObject, false, false);
				return;
			}
			interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
			return;
		}
		else
		{
			int selectedWheelIndex = this.GetSelectedWheelIndex(hSelection.gameObject);
			int num = selectedWheelIndex;
			switch (nInput)
			{
			case SGMenuNavigator.INPUTDIR.UP:
				num = -1;
				break;
			case SGMenuNavigator.INPUTDIR.RIGHT:
				if (num < this.m_hWheelButtons.Count - 1)
				{
					num++;
				}
				break;
			case SGMenuNavigator.INPUTDIR.LEFT:
				if (num > 0)
				{
					num--;
				}
				break;
			}
			if (num == -1)
			{
				this.m_hPuzzleView.RequestSelection(this.m_hConfirmButton.hSelectableObject, false, false);
				return;
			}
			if (num != selectedWheelIndex)
			{
				this.m_nLastWheelIndex = num;
				this.m_hPuzzleView.RequestSelection(this.m_hWheelButtons[num].hSelectableObject, false, false);
				return;
			}
			interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
			return;
		}
	}

	// Token: 0x06000E34 RID: 3636 RVA: 0x0006BEC0 File Offset: 0x0006A0C0
	private void SnapWheelRotation()
	{
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			LetterLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null)
			{
				Quaternion localRotation = wheelButton.hGameObject.transform.localRotation;
				float num;
				for (num = Vector3.SignedAngle(Vector3.up, localRotation * Vector3.up, Vector3.right); num < 0f; num += 360f)
				{
				}
				num -= (float)((int)(num / 360f) * 360);
				wheelButton.nCurrentStep = (int)((num + 1f) / wheelButton.STEPANGLE) % this.lettersPerWheel;
				if (wheelButton.nInitialStep == -1)
				{
					wheelButton.nInitialStep = wheelButton.nCurrentStep;
				}
				num = (float)wheelButton.nCurrentStep * wheelButton.STEPANGLE;
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler(num, 0f, 0f);
			}
		}
	}

	// Token: 0x06000E35 RID: 3637 RVA: 0x0006BFB8 File Offset: 0x0006A1B8
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime))
		{
			if (this.m_bSnapWheelRotation)
			{
				this.SnapWheelRotation();
				this.m_bSnapWheelRotation = false;
			}
			if ((!this.m_bSolved && !this.m_bFailed && this.m_hConfirmButton.bIsPushed) || SGFW.IsDebugSolveRequested())
			{
				this.m_bSolved = true;
				if (!SGFW.IsDebugSolveRequested())
				{
					if (this.correctCode.Length == this.m_hWheelButtons.Count)
					{
						for (int i = 0; i < this.m_hWheelButtons.Count; i++)
						{
							LetterLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
							string text = this.wheelButtonLetters[i];
							if (text.Length != this.lettersPerWheel)
							{
								this.m_bSolved = false;
							}
							else if (text[wheelButton.nCurrentStep] != this.correctCode[i])
							{
								this.m_bSolved = false;
							}
						}
					}
					else
					{
						this.m_bSolved = false;
					}
				}
				this.m_bFailed = !this.m_bSolved;
				base.OnSolutionAttempt();
				this.m_hPuzzleView.RequestSelection(null, false, false);
				if (this.m_bSolved)
				{
					for (int j = 0; j < this.solvedEvents.Count; j++)
					{
						PuzzleViewLogicShared.PuzzleSolutionEvent puzzleSolutionEvent = this.solvedEvents[j];
						if (puzzleSolutionEvent.hReactPreset != null)
						{
							this.m_hReactHandler.RequestEvents(puzzleSolutionEvent.hTarget, puzzleSolutionEvent.hReactPreset, 0f, false, false, false, false);
						}
					}
					return;
				}
				if (this.confirmRestorePreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hConfirmButton.hGameObject, this.confirmRestorePreset, 0f, false, false, false, false);
				}
				if (this.confirmPartRestorePreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.confirmButtonPart, this.confirmPartRestorePreset, 0f, false, false, false, false);
				}
			}
		}
	}

	// Token: 0x04000FA5 RID: 4005
	[HideInInspector]
	public int wheelCount = 3;

	// Token: 0x04000FA6 RID: 4006
	[HideInInspector]
	public int lettersPerWheel = 9;

	// Token: 0x04000FA7 RID: 4007
	[HideInInspector]
	public GameObject[] wheelButtons = new GameObject[10];

	// Token: 0x04000FA8 RID: 4008
	[HideInInspector]
	public ReactPreset wheelSpinPreset;

	// Token: 0x04000FA9 RID: 4009
	[HideInInspector]
	public string[] wheelButtonLetters = new string[10];

	// Token: 0x04000FAA RID: 4010
	[HideInInspector]
	public GameObject leftSideShakeParent;

	// Token: 0x04000FAB RID: 4011
	[HideInInspector]
	public ReactPreset[] leftSideShakePresets;

	// Token: 0x04000FAC RID: 4012
	[HideInInspector]
	public GameObject rightSideShakeParent;

	// Token: 0x04000FAD RID: 4013
	[HideInInspector]
	public ReactPreset[] rightSideShakePresets;

	// Token: 0x04000FAE RID: 4014
	[HideInInspector]
	public GameObject confirmButton;

	// Token: 0x04000FAF RID: 4015
	[HideInInspector]
	public ReactPreset confirmPushPreset;

	// Token: 0x04000FB0 RID: 4016
	[HideInInspector]
	public ReactPreset confirmRestorePreset;

	// Token: 0x04000FB1 RID: 4017
	[HideInInspector]
	public GameObject confirmButtonPart;

	// Token: 0x04000FB2 RID: 4018
	[HideInInspector]
	public ReactPreset confirmPartPushPreset;

	// Token: 0x04000FB3 RID: 4019
	[HideInInspector]
	public ReactPreset confirmPartRestorePreset;

	// Token: 0x04000FB4 RID: 4020
	[HideInInspector]
	public string correctCode = "ABC";

	// Token: 0x04000FB5 RID: 4021
	private int m_nLastWheelIndex;

	// Token: 0x04000FB6 RID: 4022
	private bool m_bSnapWheelRotation;

	// Token: 0x04000FB7 RID: 4023
	private LetterLockLogic.ConfirmButton m_hConfirmButton;

	// Token: 0x04000FB8 RID: 4024
	private List<LetterLockLogic.WheelButton> m_hWheelButtons;

	// Token: 0x04000FB9 RID: 4025
	private int m_nLastLeftShakeIndex = -1;

	// Token: 0x04000FBA RID: 4026
	private int m_nLastRightShakeIndex = -1;

	// Token: 0x04000FBB RID: 4027
	private List<ReactPreset> m_hLeftShakePresets = new List<ReactPreset>();

	// Token: 0x04000FBC RID: 4028
	private List<ReactPreset> m_hRightShakePresets = new List<ReactPreset>();

	// Token: 0x02000380 RID: 896
	protected class WheelButton
	{
		// Token: 0x04002741 RID: 10049
		public float STEPANGLE = 36f;

		// Token: 0x04002742 RID: 10050
		public int nCurrentStep = -1;

		// Token: 0x04002743 RID: 10051
		public int nInitialStep = -1;

		// Token: 0x04002744 RID: 10052
		public GameObject hGameObject;

		// Token: 0x04002745 RID: 10053
		public SelectableObject hSelectableObject;
	}

	// Token: 0x02000381 RID: 897
	protected class ConfirmButton
	{
		// Token: 0x04002746 RID: 10054
		public bool bIsPushed;

		// Token: 0x04002747 RID: 10055
		public GameObject hGameObject;

		// Token: 0x04002748 RID: 10056
		public SelectableObject hSelectableObject;
	}

	// Token: 0x02000382 RID: 898
	public class LETTERLOCKSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001E30 RID: 7728 RVA: 0x000EE91C File Offset: 0x000ECB1C
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.nWheelCount = hBinaryReader.ReadInt32();
			this.hCurrentSteps.Clear();
			for (int i = 0; i < this.nWheelCount; i++)
			{
				this.hCurrentSteps.Add(hBinaryReader.ReadInt32());
			}
		}

		// Token: 0x06001E31 RID: 7729 RVA: 0x000EE964 File Offset: 0x000ECB64
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.nWheelCount);
			for (int i = 0; i < this.nWheelCount; i++)
			{
				hBinaryWriter.Write(this.hCurrentSteps[i]);
			}
		}

		// Token: 0x04002749 RID: 10057
		public int nWheelCount;

		// Token: 0x0400274A RID: 10058
		public List<int> hCurrentSteps = new List<int>();
	}
}
