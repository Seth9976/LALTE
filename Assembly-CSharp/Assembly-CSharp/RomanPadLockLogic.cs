using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x02000143 RID: 323
[RequireComponent(typeof(PuzzleView))]
public class RomanPadLockLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000FB1 RID: 4017 RVA: 0x0007DB08 File Offset: 0x0007BD08
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPuzzleView.GetMenuNavigator().SetCustomInputRepeatTime(0.4f, 0.05f);
		this.m_hPuzzleView.EnableConfirmRepeatMode();
		this.m_hWheelButtons = new List<RomanPadLockLogic.WheelButton>();
		hSelectableObjects = new List<SelectableObject>();
		this.m_hConfirmButton = new RomanPadLockLogic.ConfirmButton();
		this.m_hConfirmButton.hGameObject = this.confirmButton;
		if (this.m_hConfirmButton.hGameObject != null)
		{
			this.m_hConfirmButton.hSelectableObject = this.m_hConfirmButton.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hConfirmButton.hSelectableObject);
		for (int i = 0; i < this.wheelButtons.Length; i++)
		{
			RomanPadLockLogic.WheelButton wheelButton = new RomanPadLockLogic.WheelButton();
			wheelButton.hGameObject = this.wheelButtons[i];
			if (wheelButton.hGameObject != null)
			{
				wheelButton.hSelectableObject = wheelButton.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hWheelButtons.Add(wheelButton);
			hSelectableObjects.Add(wheelButton.hSelectableObject);
		}
		this.m_hCurrentCorrectCode.Clear();
		for (int j = 0; j < this.correctCode.Length; j++)
		{
			this.m_hCurrentCorrectCode.Add(RomanPadLockLogic.l_hRomanLookup.IndexOf(this.correctCode[j]));
		}
		this.m_hLeftShakePresets.Clear();
		this.m_hRightShakePresets.Clear();
		for (int k = 0; k < this.leftSideShakePresets.Length; k++)
		{
			if (this.leftSideShakePresets[k] != null)
			{
				this.m_hLeftShakePresets.Add(this.leftSideShakePresets[k]);
			}
		}
		for (int l = 0; l < this.rightSideShakePresets.Length; l++)
		{
			if (this.rightSideShakePresets[l] != null)
			{
				this.m_hRightShakePresets.Add(this.rightSideShakePresets[l]);
			}
		}
		this.SnapWheelRotation();
	}

	// Token: 0x06000FB2 RID: 4018 RVA: 0x0007DCF8 File Offset: 0x0007BEF8
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_hConfirmButton.bIsPushed = false;
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			RomanPadLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null)
			{
				if (!bLoadState)
				{
					wheelButton.nCurrentStep = wheelButton.nInitialStep;
				}
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler((float)wheelButton.nCurrentStep * 51.42857f, 0f, 0f);
			}
		}
	}

	// Token: 0x06000FB3 RID: 4019 RVA: 0x0007DD84 File Offset: 0x0007BF84
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			RomanPadLockLogic.PADLOCKSTATE padlockstate = (RomanPadLockLogic.PADLOCKSTATE)objectstate;
			for (int i = 0; i < padlockstate.nWheelCount; i++)
			{
				this.m_hWheelButtons[i].nCurrentStep = padlockstate.hCurrentSteps[i];
			}
			this.OnPuzzleViewReset(true);
		}
	}

	// Token: 0x06000FB4 RID: 4020 RVA: 0x0007DDE0 File Offset: 0x0007BFE0
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
		RomanPadLockLogic.PADLOCKSTATE padlockstate = new RomanPadLockLogic.PADLOCKSTATE();
		padlockstate.nWheelCount = this.m_hWheelButtons.Count;
		padlockstate.hCurrentSteps.Clear();
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			RomanPadLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			padlockstate.hCurrentSteps.Add(wheelButton.nCurrentStep);
		}
		hSaveData.hObjectStates.Add(this, padlockstate);
	}

	// Token: 0x06000FB5 RID: 4021 RVA: 0x0007DE50 File Offset: 0x0007C050
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			RomanPadLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null && wheelButton.nCurrentStep != -1)
			{
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler((float)wheelButton.nCurrentStep * 51.42857f, 0f, 0f);
			}
		}
		this.m_hPuzzleView.RequestSelection(this.m_hWheelButtons[0].hSelectableObject, true, true);
	}

	// Token: 0x06000FB6 RID: 4022 RVA: 0x0007DEE7 File Offset: 0x0007C0E7
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		this.m_hConfirmButton.bIsPushed = false;
	}

	// Token: 0x06000FB7 RID: 4023 RVA: 0x0007DEFC File Offset: 0x0007C0FC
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
				return true;
			}
		}
		else
		{
			int i = 0;
			while (i < this.m_hWheelButtons.Count)
			{
				RomanPadLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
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

	// Token: 0x06000FB8 RID: 4024 RVA: 0x0007E06C File Offset: 0x0007C26C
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

	// Token: 0x06000FB9 RID: 4025 RVA: 0x0007E0D4 File Offset: 0x0007C2D4
	private int GetSelectedWheelIndex(GameObject hSelectedObject)
	{
		for (int i = 0; i < this.wheelButtons.Length; i++)
		{
			if (this.wheelButtons[i] != null && this.wheelButtons[i] == hSelectedObject)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000FBA RID: 4026 RVA: 0x0007E118 File Offset: 0x0007C318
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
			if (nInput == SGMenuNavigator.INPUTDIR.LEFT)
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
			if (nInput != SGMenuNavigator.INPUTDIR.RIGHT)
			{
				if (nInput == SGMenuNavigator.INPUTDIR.LEFT && num > 0)
				{
					num--;
				}
			}
			else if (num < this.wheelButtons.Length - 1)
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

	// Token: 0x06000FBB RID: 4027 RVA: 0x0007E284 File Offset: 0x0007C484
	private void SnapWheelRotation()
	{
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			RomanPadLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null)
			{
				Quaternion localRotation = wheelButton.hGameObject.transform.localRotation;
				float num;
				for (num = Vector3.SignedAngle(Vector3.up, localRotation * Vector3.up, Vector3.right); num < 0f; num += 360f)
				{
				}
				num -= (float)((int)(num / 360f) * 360);
				wheelButton.nCurrentStep = (int)((num + 1f) / 51.42857f) % 7;
				if (wheelButton.nInitialStep == -1)
				{
					wheelButton.nInitialStep = wheelButton.nCurrentStep;
				}
				num = (float)wheelButton.nCurrentStep * 51.42857f;
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler(num, 0f, 0f);
			}
		}
	}

	// Token: 0x06000FBC RID: 4028 RVA: 0x0007E374 File Offset: 0x0007C574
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
			}
		}
	}

	// Token: 0x040011BC RID: 4540
	[HideInInspector]
	public GameObject[] wheelButtons = new GameObject[10];

	// Token: 0x040011BD RID: 4541
	[HideInInspector]
	public ReactPreset wheelSpinPreset;

	// Token: 0x040011BE RID: 4542
	[HideInInspector]
	public GameObject leftSideShakeParent;

	// Token: 0x040011BF RID: 4543
	[HideInInspector]
	public ReactPreset[] leftSideShakePresets;

	// Token: 0x040011C0 RID: 4544
	[HideInInspector]
	public GameObject rightSideShakeParent;

	// Token: 0x040011C1 RID: 4545
	[HideInInspector]
	public ReactPreset[] rightSideShakePresets;

	// Token: 0x040011C2 RID: 4546
	[HideInInspector]
	public GameObject confirmButton;

	// Token: 0x040011C3 RID: 4547
	[HideInInspector]
	public ReactPreset confirmPushPreset;

	// Token: 0x040011C4 RID: 4548
	[HideInInspector]
	public ReactPreset confirmRestorePreset;

	// Token: 0x040011C5 RID: 4549
	[HideInInspector]
	public string correctCode = "MDCCCXLVII";

	// Token: 0x040011C6 RID: 4550
	private bool m_bSnapWheelRotation;

	// Token: 0x040011C7 RID: 4551
	private RomanPadLockLogic.ConfirmButton m_hConfirmButton;

	// Token: 0x040011C8 RID: 4552
	private List<RomanPadLockLogic.WheelButton> m_hWheelButtons;

	// Token: 0x040011C9 RID: 4553
	private List<int> m_hCurrentCorrectCode = new List<int>();

	// Token: 0x040011CA RID: 4554
	private static List<char> l_hRomanLookup = new List<char>(new char[] { 'I', 'V', 'X', 'L', 'C', 'D', 'M' });

	// Token: 0x040011CB RID: 4555
	private int m_nLastLeftShakeIndex = -1;

	// Token: 0x040011CC RID: 4556
	private int m_nLastRightShakeIndex = -1;

	// Token: 0x040011CD RID: 4557
	private List<ReactPreset> m_hLeftShakePresets = new List<ReactPreset>();

	// Token: 0x040011CE RID: 4558
	private List<ReactPreset> m_hRightShakePresets = new List<ReactPreset>();

	// Token: 0x020003B8 RID: 952
	protected class WheelButton
	{
		// Token: 0x0400280C RID: 10252
		public const float STEPANGLE = 51.42857f;

		// Token: 0x0400280D RID: 10253
		public int nCurrentStep = -1;

		// Token: 0x0400280E RID: 10254
		public int nInitialStep = -1;

		// Token: 0x0400280F RID: 10255
		public GameObject hGameObject;

		// Token: 0x04002810 RID: 10256
		public SelectableObject hSelectableObject;
	}

	// Token: 0x020003B9 RID: 953
	protected class ConfirmButton
	{
		// Token: 0x04002811 RID: 10257
		public bool bIsPushed;

		// Token: 0x04002812 RID: 10258
		public GameObject hGameObject;

		// Token: 0x04002813 RID: 10259
		public SelectableObject hSelectableObject;
	}

	// Token: 0x020003BA RID: 954
	public class PADLOCKSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001E79 RID: 7801 RVA: 0x000EF07C File Offset: 0x000ED27C
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.nWheelCount = hBinaryReader.ReadInt32();
			this.hCurrentSteps.Clear();
			for (int i = 0; i < this.nWheelCount; i++)
			{
				this.hCurrentSteps.Add(hBinaryReader.ReadInt32());
			}
		}

		// Token: 0x06001E7A RID: 7802 RVA: 0x000EF0C4 File Offset: 0x000ED2C4
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.nWheelCount);
			for (int i = 0; i < this.nWheelCount; i++)
			{
				hBinaryWriter.Write(this.hCurrentSteps[i]);
			}
		}

		// Token: 0x04002814 RID: 10260
		public int nWheelCount;

		// Token: 0x04002815 RID: 10261
		public List<int> hCurrentSteps = new List<int>();
	}
}
