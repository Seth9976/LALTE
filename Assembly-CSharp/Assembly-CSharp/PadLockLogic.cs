using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x0200012D RID: 301
[RequireComponent(typeof(PuzzleView))]
public class PadLockLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000E75 RID: 3701 RVA: 0x000704E8 File Offset: 0x0006E6E8
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPuzzleView.GetMenuNavigator().SetCustomInputRepeatTime(0.4f, 0.05f);
		this.m_hPuzzleView.EnableConfirmRepeatMode();
		this.m_hWheelButtons = new List<PadLockLogic.WheelButton>();
		hSelectableObjects = new List<SelectableObject>();
		this.m_hConfirmButton = new PadLockLogic.ConfirmButton();
		this.m_hConfirmButton.hGameObject = this.confirmButton;
		if (this.m_hConfirmButton.hGameObject != null)
		{
			this.m_hConfirmButton.hSelectableObject = this.m_hConfirmButton.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hConfirmButton.hSelectableObject);
		for (int i = 0; i < this.wheelCount; i++)
		{
			PadLockLogic.WheelButton wheelButton = new PadLockLogic.WheelButton();
			wheelButton.hGameObject = this.wheelButtons[i];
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
		this.m_hCurrentCorrectCode.Clear();
		for (int l = 0; l < this.correctCode.Length; l++)
		{
			this.m_hCurrentCorrectCode.Add((int)(this.correctCode[l] - '0'));
		}
	}

	// Token: 0x06000E76 RID: 3702 RVA: 0x000706CC File Offset: 0x0006E8CC
	public override void ApplyCustomSolution(string sCode)
	{
		this.correctCode = sCode;
		this.m_hCurrentCorrectCode.Clear();
		for (int i = 0; i < this.correctCode.Length; i++)
		{
			this.m_hCurrentCorrectCode.Add((int)(this.correctCode[i] - '0'));
		}
	}

	// Token: 0x06000E77 RID: 3703 RVA: 0x0007071C File Offset: 0x0006E91C
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_nLastWheelIndex = 0;
		this.m_hConfirmButton.bIsPushed = false;
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			PadLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null)
			{
				if (!bLoadState)
				{
					wheelButton.nCurrentStep = wheelButton.nInitialStep;
				}
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler((float)wheelButton.nCurrentStep * 36f, 0f, 0f);
			}
		}
	}

	// Token: 0x06000E78 RID: 3704 RVA: 0x000707B0 File Offset: 0x0006E9B0
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			PadLockLogic.PADLOCKSTATE padlockstate = (PadLockLogic.PADLOCKSTATE)objectstate;
			for (int i = 0; i < padlockstate.nWheelCount; i++)
			{
				this.m_hWheelButtons[i].nCurrentStep = padlockstate.hCurrentSteps[i];
			}
			this.OnPuzzleViewReset(true);
		}
	}

	// Token: 0x06000E79 RID: 3705 RVA: 0x0007080C File Offset: 0x0006EA0C
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
		PadLockLogic.PADLOCKSTATE padlockstate = new PadLockLogic.PADLOCKSTATE();
		padlockstate.nWheelCount = this.m_hWheelButtons.Count;
		padlockstate.hCurrentSteps.Clear();
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			PadLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			padlockstate.hCurrentSteps.Add(wheelButton.nCurrentStep);
		}
		hSaveData.hObjectStates.Add(this, padlockstate);
	}

	// Token: 0x06000E7A RID: 3706 RVA: 0x0007087C File Offset: 0x0006EA7C
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			PadLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null && wheelButton.nCurrentStep != -1)
			{
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler((float)wheelButton.nCurrentStep * 36f, 0f, 0f);
			}
		}
		this.m_hPuzzleView.RequestSelection(this.m_hWheelButtons[0].hSelectableObject, true, true);
	}

	// Token: 0x06000E7B RID: 3707 RVA: 0x00070913 File Offset: 0x0006EB13
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		this.m_nLastWheelIndex = 0;
		this.m_hConfirmButton.bIsPushed = false;
	}

	// Token: 0x06000E7C RID: 3708 RVA: 0x00070930 File Offset: 0x0006EB30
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
				PadLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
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
							this.RequestPadLockShake(this.leftSideShakeParent, this.m_hLeftShakePresets, ref this.m_nLastLeftShakeIndex);
						}
						else
						{
							this.RequestPadLockShake(this.rightSideShakeParent, this.m_hRightShakePresets, ref this.m_nLastRightShakeIndex);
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

	// Token: 0x06000E7D RID: 3709 RVA: 0x00070AD0 File Offset: 0x0006ECD0
	private void RequestPadLockShake(GameObject hGameObject, List<ReactPreset> hPresets, ref int nLastIndex)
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

	// Token: 0x06000E7E RID: 3710 RVA: 0x00070B38 File Offset: 0x0006ED38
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

	// Token: 0x06000E7F RID: 3711 RVA: 0x00070B90 File Offset: 0x0006ED90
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

	// Token: 0x06000E80 RID: 3712 RVA: 0x00070D10 File Offset: 0x0006EF10
	private void SnapWheelRotation()
	{
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			PadLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null)
			{
				Quaternion localRotation = wheelButton.hGameObject.transform.localRotation;
				float num;
				for (num = Vector3.SignedAngle(Vector3.up, localRotation * Vector3.up, Vector3.right); num < 0f; num += 360f)
				{
				}
				num -= (float)((int)(num / 360f) * 360);
				wheelButton.nCurrentStep = (int)((num + 1f) / 36f) % 10;
				if (wheelButton.nInitialStep == -1)
				{
					wheelButton.nInitialStep = wheelButton.nCurrentStep;
				}
				num = (float)wheelButton.nCurrentStep * 36f;
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler(num, 0f, 0f);
			}
		}
	}

	// Token: 0x06000E81 RID: 3713 RVA: 0x00070E04 File Offset: 0x0006F004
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
					if (this.m_hWheelButtons.Count == this.m_hCurrentCorrectCode.Count)
					{
						for (int i = 0; i < this.m_hWheelButtons.Count; i++)
						{
							if (this.m_hWheelButtons[i].nCurrentStep != this.m_hCurrentCorrectCode[i])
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

	// Token: 0x04001024 RID: 4132
	[HideInInspector]
	public int wheelCount = 4;

	// Token: 0x04001025 RID: 4133
	[HideInInspector]
	public GameObject[] wheelButtons = new GameObject[5];

	// Token: 0x04001026 RID: 4134
	[HideInInspector]
	public ReactPreset wheelSpinPreset;

	// Token: 0x04001027 RID: 4135
	[HideInInspector]
	public GameObject leftSideShakeParent;

	// Token: 0x04001028 RID: 4136
	[HideInInspector]
	public ReactPreset[] leftSideShakePresets;

	// Token: 0x04001029 RID: 4137
	[HideInInspector]
	public GameObject rightSideShakeParent;

	// Token: 0x0400102A RID: 4138
	[HideInInspector]
	public ReactPreset[] rightSideShakePresets;

	// Token: 0x0400102B RID: 4139
	[HideInInspector]
	public GameObject confirmButton;

	// Token: 0x0400102C RID: 4140
	[HideInInspector]
	public ReactPreset confirmPushPreset;

	// Token: 0x0400102D RID: 4141
	[HideInInspector]
	public ReactPreset confirmRestorePreset;

	// Token: 0x0400102E RID: 4142
	[HideInInspector]
	public GameObject confirmButtonPart;

	// Token: 0x0400102F RID: 4143
	[HideInInspector]
	public ReactPreset confirmPartPushPreset;

	// Token: 0x04001030 RID: 4144
	[HideInInspector]
	public ReactPreset confirmPartRestorePreset;

	// Token: 0x04001031 RID: 4145
	[HideInInspector]
	public string correctCode = "1234";

	// Token: 0x04001032 RID: 4146
	private int m_nLastWheelIndex;

	// Token: 0x04001033 RID: 4147
	private bool m_bSnapWheelRotation;

	// Token: 0x04001034 RID: 4148
	private PadLockLogic.ConfirmButton m_hConfirmButton;

	// Token: 0x04001035 RID: 4149
	private List<PadLockLogic.WheelButton> m_hWheelButtons;

	// Token: 0x04001036 RID: 4150
	private List<int> m_hCurrentCorrectCode = new List<int>();

	// Token: 0x04001037 RID: 4151
	private int m_nLastLeftShakeIndex = -1;

	// Token: 0x04001038 RID: 4152
	private int m_nLastRightShakeIndex = -1;

	// Token: 0x04001039 RID: 4153
	private List<ReactPreset> m_hLeftShakePresets = new List<ReactPreset>();

	// Token: 0x0400103A RID: 4154
	private List<ReactPreset> m_hRightShakePresets = new List<ReactPreset>();

	// Token: 0x02000390 RID: 912
	protected class WheelButton
	{
		// Token: 0x04002782 RID: 10114
		public const float STEPANGLE = 36f;

		// Token: 0x04002783 RID: 10115
		public int nCurrentStep = -1;

		// Token: 0x04002784 RID: 10116
		public int nInitialStep = -1;

		// Token: 0x04002785 RID: 10117
		public GameObject hGameObject;

		// Token: 0x04002786 RID: 10118
		public SelectableObject hSelectableObject;
	}

	// Token: 0x02000391 RID: 913
	protected class ConfirmButton
	{
		// Token: 0x04002787 RID: 10119
		public bool bIsPushed;

		// Token: 0x04002788 RID: 10120
		public GameObject hGameObject;

		// Token: 0x04002789 RID: 10121
		public SelectableObject hSelectableObject;
	}

	// Token: 0x02000392 RID: 914
	public class PADLOCKSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001E48 RID: 7752 RVA: 0x000EEC00 File Offset: 0x000ECE00
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.nWheelCount = hBinaryReader.ReadInt32();
			this.hCurrentSteps.Clear();
			for (int i = 0; i < this.nWheelCount; i++)
			{
				this.hCurrentSteps.Add(hBinaryReader.ReadInt32());
			}
		}

		// Token: 0x06001E49 RID: 7753 RVA: 0x000EEC48 File Offset: 0x000ECE48
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.nWheelCount);
			for (int i = 0; i < this.nWheelCount; i++)
			{
				hBinaryWriter.Write(this.hCurrentSteps[i]);
			}
		}

		// Token: 0x0400278A RID: 10122
		public int nWheelCount;

		// Token: 0x0400278B RID: 10123
		public List<int> hCurrentSteps = new List<int>();
	}
}
