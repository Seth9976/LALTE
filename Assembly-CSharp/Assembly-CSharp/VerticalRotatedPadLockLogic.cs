using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x02000148 RID: 328
[RequireComponent(typeof(PuzzleView))]
public class VerticalRotatedPadLockLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000FFD RID: 4093 RVA: 0x000815C4 File Offset: 0x0007F7C4
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPuzzleView.GetMenuNavigator().SetCustomInputRepeatTime(0.4f, 0.05f);
		this.m_hPuzzleView.EnableConfirmRepeatMode();
		this.m_hWheelButtons = new List<VerticalRotatedPadLockLogic.WheelButton>();
		hSelectableObjects = new List<SelectableObject>();
		this.m_hConfirmButton = new VerticalRotatedPadLockLogic.ConfirmButton();
		this.m_hConfirmButton.hGameObject = this.confirmButton;
		if (this.m_hConfirmButton.hGameObject != null)
		{
			this.m_hConfirmButton.hSelectableObject = this.m_hConfirmButton.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hConfirmButton.hSelectableObject);
		for (int i = 0; i < this.wheelCount; i++)
		{
			VerticalRotatedPadLockLogic.WheelButton wheelButton = new VerticalRotatedPadLockLogic.WheelButton();
			wheelButton.hGameObject = this.wheelButtons[i];
			if (wheelButton.hGameObject != null)
			{
				wheelButton.hSelectableObject = wheelButton.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hWheelButtons.Add(wheelButton);
			hSelectableObjects.Add(wheelButton.hSelectableObject);
		}
		this.m_hShakePresets.Clear();
		for (int j = 0; j < this.shakePresets.Length; j++)
		{
			if (this.shakePresets[j] != null)
			{
				this.m_hShakePresets.Add(this.shakePresets[j]);
			}
		}
		this.SnapWheelRotation();
		this.m_hCurrentCorrectCode.Clear();
		for (int k = 0; k < this.correctCode.Length; k++)
		{
			this.m_hCurrentCorrectCode.Add((int)(this.correctCode[k] - '0'));
		}
	}

	// Token: 0x06000FFE RID: 4094 RVA: 0x00081764 File Offset: 0x0007F964
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_hConfirmButton.bIsPushed = false;
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			VerticalRotatedPadLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null)
			{
				if (!bLoadState)
				{
					wheelButton.nCurrentStep = wheelButton.nInitialStep;
				}
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler(0f, (float)wheelButton.nCurrentStep * 36f, 0f);
			}
		}
	}

	// Token: 0x06000FFF RID: 4095 RVA: 0x000817F0 File Offset: 0x0007F9F0
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			VerticalRotatedPadLockLogic.PADLOCKSTATE padlockstate = (VerticalRotatedPadLockLogic.PADLOCKSTATE)objectstate;
			for (int i = 0; i < padlockstate.nWheelCount; i++)
			{
				this.m_hWheelButtons[i].nCurrentStep = padlockstate.hCurrentSteps[i];
			}
			this.OnPuzzleViewReset(true);
		}
	}

	// Token: 0x06001000 RID: 4096 RVA: 0x0008184C File Offset: 0x0007FA4C
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
		VerticalRotatedPadLockLogic.PADLOCKSTATE padlockstate = new VerticalRotatedPadLockLogic.PADLOCKSTATE();
		padlockstate.nWheelCount = this.m_hWheelButtons.Count;
		padlockstate.hCurrentSteps.Clear();
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			VerticalRotatedPadLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			padlockstate.hCurrentSteps.Add(wheelButton.nCurrentStep);
		}
		hSaveData.hObjectStates.Add(this, padlockstate);
	}

	// Token: 0x06001001 RID: 4097 RVA: 0x000818BC File Offset: 0x0007FABC
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			VerticalRotatedPadLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null && wheelButton.nCurrentStep != -1)
			{
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler(0f, (float)wheelButton.nCurrentStep * 36f, 0f);
			}
		}
		this.m_hPuzzleView.RequestSelection(this.m_hWheelButtons[0].hSelectableObject, true, true);
	}

	// Token: 0x06001002 RID: 4098 RVA: 0x00081953 File Offset: 0x0007FB53
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		this.m_hConfirmButton.bIsPushed = false;
	}

	// Token: 0x06001003 RID: 4099 RVA: 0x00081968 File Offset: 0x0007FB68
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
				VerticalRotatedPadLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
				if (!(wheelButton.hSelectableObject != hSelection))
				{
					if (this.m_hReactHandler.IsEventsFinished(wheelButton.hGameObject))
					{
						this.m_bSnapWheelRotation = true;
						if (this.wheelSpinPreset != null)
						{
							this.m_hReactHandler.RequestEvents(wheelButton.hGameObject, this.wheelSpinPreset, 0f, false, false, false, false);
						}
						this.RequestPadLockShake(this.shakeParent, this.m_hShakePresets, ref this.m_nLastShakeIndex);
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

	// Token: 0x06001004 RID: 4100 RVA: 0x00081AD8 File Offset: 0x0007FCD8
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

	// Token: 0x06001005 RID: 4101 RVA: 0x00081B40 File Offset: 0x0007FD40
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

	// Token: 0x06001006 RID: 4102 RVA: 0x00081B98 File Offset: 0x0007FD98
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
				this.m_hPuzzleView.RequestSelection(this.m_hWheelButtons[this.m_hWheelButtons.Count - 1].hSelectableObject, false, false);
				return;
			}
			interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
			return;
		}
		else
		{
			int selectedWheelIndex = this.GetSelectedWheelIndex(hSelection.gameObject);
			int num = selectedWheelIndex;
			if (nInput != SGMenuNavigator.INPUTDIR.UP)
			{
				if (nInput == SGMenuNavigator.INPUTDIR.DOWN)
				{
					if (num > 0)
					{
						num--;
					}
				}
			}
			else if (num < this.m_hWheelButtons.Count - 1)
			{
				num++;
			}
			else
			{
				num = -1;
			}
			if (num == -1)
			{
				this.m_hPuzzleView.RequestSelection(this.m_hConfirmButton.hSelectableObject, false, false);
				return;
			}
			if (num != selectedWheelIndex)
			{
				this.m_hPuzzleView.RequestSelection(this.m_hWheelButtons[num].hSelectableObject, false, false);
				return;
			}
			interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
			return;
		}
	}

	// Token: 0x06001007 RID: 4103 RVA: 0x00081D08 File Offset: 0x0007FF08
	private void SnapWheelRotation()
	{
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			VerticalRotatedPadLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null)
			{
				Quaternion localRotation = wheelButton.hGameObject.transform.localRotation;
				float num;
				for (num = Vector3.SignedAngle(Vector3.forward, localRotation * Vector3.forward, Vector3.up); num < 0f; num += 360f)
				{
				}
				num -= (float)((int)(num / 360f) * 360);
				wheelButton.nCurrentStep = (int)((num + 1f) / 36f) % 10;
				if (wheelButton.nInitialStep == -1)
				{
					wheelButton.nInitialStep = wheelButton.nCurrentStep;
				}
				num = (float)wheelButton.nCurrentStep * 36f;
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler(0f, num, 0f);
			}
		}
	}

	// Token: 0x06001008 RID: 4104 RVA: 0x00081DFC File Offset: 0x0007FFFC
	private int InvertRotationStep(int nStep)
	{
		int num = -1;
		switch (nStep)
		{
		case 0:
			num = 0;
			break;
		case 1:
			num = 9;
			break;
		case 2:
			num = 8;
			break;
		case 3:
			num = 7;
			break;
		case 4:
			num = 6;
			break;
		case 5:
			num = 5;
			break;
		case 6:
			num = 4;
			break;
		case 7:
			num = 3;
			break;
		case 8:
			num = 2;
			break;
		case 9:
			num = 1;
			break;
		}
		return num;
	}

	// Token: 0x06001009 RID: 4105 RVA: 0x00081E64 File Offset: 0x00080064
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
							VerticalRotatedPadLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
							if (this.InvertRotationStep(wheelButton.nCurrentStep) != this.m_hCurrentCorrectCode[i])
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

	// Token: 0x04001230 RID: 4656
	[HideInInspector]
	public int wheelCount = 4;

	// Token: 0x04001231 RID: 4657
	[HideInInspector]
	public GameObject[] wheelButtons = new GameObject[5];

	// Token: 0x04001232 RID: 4658
	[HideInInspector]
	public ReactPreset wheelSpinPreset;

	// Token: 0x04001233 RID: 4659
	[HideInInspector]
	public GameObject shakeParent;

	// Token: 0x04001234 RID: 4660
	[HideInInspector]
	public ReactPreset[] shakePresets;

	// Token: 0x04001235 RID: 4661
	[HideInInspector]
	public GameObject confirmButton;

	// Token: 0x04001236 RID: 4662
	[HideInInspector]
	public ReactPreset confirmPushPreset;

	// Token: 0x04001237 RID: 4663
	[HideInInspector]
	public ReactPreset confirmRestorePreset;

	// Token: 0x04001238 RID: 4664
	[HideInInspector]
	public GameObject confirmButtonPart;

	// Token: 0x04001239 RID: 4665
	[HideInInspector]
	public ReactPreset confirmPartPushPreset;

	// Token: 0x0400123A RID: 4666
	[HideInInspector]
	public ReactPreset confirmPartRestorePreset;

	// Token: 0x0400123B RID: 4667
	[HideInInspector]
	public string correctCode = "1234";

	// Token: 0x0400123C RID: 4668
	private bool m_bSnapWheelRotation;

	// Token: 0x0400123D RID: 4669
	private VerticalRotatedPadLockLogic.ConfirmButton m_hConfirmButton;

	// Token: 0x0400123E RID: 4670
	private List<VerticalRotatedPadLockLogic.WheelButton> m_hWheelButtons;

	// Token: 0x0400123F RID: 4671
	private List<int> m_hCurrentCorrectCode = new List<int>();

	// Token: 0x04001240 RID: 4672
	private int m_nLastShakeIndex = -1;

	// Token: 0x04001241 RID: 4673
	private List<ReactPreset> m_hShakePresets = new List<ReactPreset>();

	// Token: 0x020003C5 RID: 965
	protected class WheelButton
	{
		// Token: 0x04002837 RID: 10295
		public const float STEPANGLE = 36f;

		// Token: 0x04002838 RID: 10296
		public int nCurrentStep = -1;

		// Token: 0x04002839 RID: 10297
		public int nInitialStep = -1;

		// Token: 0x0400283A RID: 10298
		public GameObject hGameObject;

		// Token: 0x0400283B RID: 10299
		public SelectableObject hSelectableObject;
	}

	// Token: 0x020003C6 RID: 966
	protected class ConfirmButton
	{
		// Token: 0x0400283C RID: 10300
		public bool bIsPushed;

		// Token: 0x0400283D RID: 10301
		public GameObject hGameObject;

		// Token: 0x0400283E RID: 10302
		public SelectableObject hSelectableObject;
	}

	// Token: 0x020003C7 RID: 967
	public class PADLOCKSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001E8B RID: 7819 RVA: 0x000EF2B0 File Offset: 0x000ED4B0
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.nWheelCount = hBinaryReader.ReadInt32();
			this.hCurrentSteps.Clear();
			for (int i = 0; i < this.nWheelCount; i++)
			{
				this.hCurrentSteps.Add(hBinaryReader.ReadInt32());
			}
		}

		// Token: 0x06001E8C RID: 7820 RVA: 0x000EF2F8 File Offset: 0x000ED4F8
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.nWheelCount);
			for (int i = 0; i < this.nWheelCount; i++)
			{
				hBinaryWriter.Write(this.hCurrentSteps[i]);
			}
		}

		// Token: 0x0400283F RID: 10303
		public int nWheelCount;

		// Token: 0x04002840 RID: 10304
		public List<int> hCurrentSteps = new List<int>();
	}
}
