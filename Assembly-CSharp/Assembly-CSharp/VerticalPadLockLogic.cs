using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x02000147 RID: 327
[RequireComponent(typeof(PuzzleView))]
public class VerticalPadLockLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000FED RID: 4077 RVA: 0x00080A64 File Offset: 0x0007EC64
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		levelLogic.OnInitCompleteCallback = (FuzzyLogic.InitCompleteCallback)Delegate.Combine(levelLogic.OnInitCompleteCallback, new FuzzyLogic.InitCompleteCallback(this.OnInitComplete));
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPuzzleView.GetMenuNavigator().SetCustomInputRepeatTime(0.4f, 0.05f);
		this.m_hPuzzleView.EnableConfirmRepeatMode();
		this.m_hWheelButtons = new List<VerticalPadLockLogic.WheelButton>();
		hSelectableObjects = new List<SelectableObject>();
		this.m_hConfirmButton = new VerticalPadLockLogic.ConfirmButton();
		this.m_hConfirmButton.hGameObject = this.confirmButton;
		if (this.m_hConfirmButton.hGameObject != null)
		{
			this.m_hConfirmButton.hSelectableObject = this.m_hConfirmButton.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hConfirmButton.hSelectableObject);
		for (int i = 0; i < this.wheelCount; i++)
		{
			VerticalPadLockLogic.WheelButton wheelButton = new VerticalPadLockLogic.WheelButton();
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

	// Token: 0x06000FEE RID: 4078 RVA: 0x00080C2C File Offset: 0x0007EE2C
	private void OnInitComplete()
	{
		this.ApplyCorrectCodeInMap();
	}

	// Token: 0x06000FEF RID: 4079 RVA: 0x00080C34 File Offset: 0x0007EE34
	public override void RandomizeSolution()
	{
		this.m_hCurrentCorrectCode.Clear();
		while (this.m_hCurrentCorrectCode.Count != 3)
		{
			int num = global::UnityEngine.Random.Range(1, 10);
			int num2 = global::UnityEngine.Random.Range(0, 10);
			int num3 = global::UnityEngine.Random.Range(0, 10);
			if (num != num2 && num2 != num3)
			{
				this.correctCode = string.Format("{0}{1}{2}", num, num2, num3);
				for (int i = 0; i < this.correctCode.Length; i++)
				{
					this.m_hCurrentCorrectCode.Add((int)(this.correctCode[i] - '0'));
				}
			}
		}
		this.ApplyCorrectCodeInMap();
	}

	// Token: 0x06000FF0 RID: 4080 RVA: 0x00080CDC File Offset: 0x0007EEDC
	private void ApplyCorrectCodeInMap()
	{
		FuzzyMapLogic fuzzyMapLogic;
		if (FuzzyMapLogic.GetInstance(out fuzzyMapLogic))
		{
			fuzzyMapLogic.SetIconSpriteIndexOverride("MapCode_A", this.m_hCurrentCorrectCode[0]);
			fuzzyMapLogic.SetIconSpriteIndexOverride("MapCode_B", this.m_hCurrentCorrectCode[1]);
			fuzzyMapLogic.SetIconSpriteIndexOverride("MapCode_C", this.m_hCurrentCorrectCode[2]);
		}
	}

	// Token: 0x06000FF1 RID: 4081 RVA: 0x00080D38 File Offset: 0x0007EF38
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_hConfirmButton.bIsPushed = false;
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			VerticalPadLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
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

	// Token: 0x06000FF2 RID: 4082 RVA: 0x00080DC4 File Offset: 0x0007EFC4
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			VerticalPadLockLogic.PADLOCKSTATE padlockstate = (VerticalPadLockLogic.PADLOCKSTATE)objectstate;
			for (int i = 0; i < padlockstate.nWheelCount; i++)
			{
				this.m_hWheelButtons[i].nCurrentStep = padlockstate.hCurrentSteps[i];
			}
			this.OnPuzzleViewReset(true);
		}
	}

	// Token: 0x06000FF3 RID: 4083 RVA: 0x00080E20 File Offset: 0x0007F020
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
		VerticalPadLockLogic.PADLOCKSTATE padlockstate = new VerticalPadLockLogic.PADLOCKSTATE();
		padlockstate.nWheelCount = this.m_hWheelButtons.Count;
		padlockstate.hCurrentSteps.Clear();
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			VerticalPadLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			padlockstate.hCurrentSteps.Add(wheelButton.nCurrentStep);
		}
		hSaveData.hObjectStates.Add(this, padlockstate);
	}

	// Token: 0x06000FF4 RID: 4084 RVA: 0x00080E90 File Offset: 0x0007F090
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			VerticalPadLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null && wheelButton.nCurrentStep != -1)
			{
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler(0f, (float)wheelButton.nCurrentStep * 36f, 0f);
			}
		}
		this.m_hPuzzleView.RequestSelection(this.m_hWheelButtons[0].hSelectableObject, true, true);
	}

	// Token: 0x06000FF5 RID: 4085 RVA: 0x00080F27 File Offset: 0x0007F127
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		this.m_hConfirmButton.bIsPushed = false;
	}

	// Token: 0x06000FF6 RID: 4086 RVA: 0x00080F3C File Offset: 0x0007F13C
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
				VerticalPadLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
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

	// Token: 0x06000FF7 RID: 4087 RVA: 0x000810AC File Offset: 0x0007F2AC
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

	// Token: 0x06000FF8 RID: 4088 RVA: 0x00081114 File Offset: 0x0007F314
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

	// Token: 0x06000FF9 RID: 4089 RVA: 0x0008116C File Offset: 0x0007F36C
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
				this.m_hPuzzleView.RequestSelection(this.m_hWheelButtons[0].hSelectableObject, false, false);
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
					if (num < this.m_hWheelButtons.Count - 1)
					{
						num++;
					}
				}
			}
			else if (num >= 0)
			{
				num--;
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

	// Token: 0x06000FFA RID: 4090 RVA: 0x000812CC File Offset: 0x0007F4CC
	private void SnapWheelRotation()
	{
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			VerticalPadLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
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

	// Token: 0x06000FFB RID: 4091 RVA: 0x000813C0 File Offset: 0x0007F5C0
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

	// Token: 0x0400121E RID: 4638
	[HideInInspector]
	public int wheelCount = 4;

	// Token: 0x0400121F RID: 4639
	[HideInInspector]
	public GameObject[] wheelButtons = new GameObject[5];

	// Token: 0x04001220 RID: 4640
	[HideInInspector]
	public ReactPreset wheelSpinPreset;

	// Token: 0x04001221 RID: 4641
	[HideInInspector]
	public GameObject shakeParent;

	// Token: 0x04001222 RID: 4642
	[HideInInspector]
	public ReactPreset[] shakePresets;

	// Token: 0x04001223 RID: 4643
	[HideInInspector]
	public GameObject confirmButton;

	// Token: 0x04001224 RID: 4644
	[HideInInspector]
	public ReactPreset confirmPushPreset;

	// Token: 0x04001225 RID: 4645
	[HideInInspector]
	public ReactPreset confirmRestorePreset;

	// Token: 0x04001226 RID: 4646
	[HideInInspector]
	public GameObject confirmButtonPart;

	// Token: 0x04001227 RID: 4647
	[HideInInspector]
	public ReactPreset confirmPartPushPreset;

	// Token: 0x04001228 RID: 4648
	[HideInInspector]
	public ReactPreset confirmPartRestorePreset;

	// Token: 0x04001229 RID: 4649
	[HideInInspector]
	public string correctCode = "1234";

	// Token: 0x0400122A RID: 4650
	private bool m_bSnapWheelRotation;

	// Token: 0x0400122B RID: 4651
	private VerticalPadLockLogic.ConfirmButton m_hConfirmButton;

	// Token: 0x0400122C RID: 4652
	private List<VerticalPadLockLogic.WheelButton> m_hWheelButtons;

	// Token: 0x0400122D RID: 4653
	private List<int> m_hCurrentCorrectCode = new List<int>();

	// Token: 0x0400122E RID: 4654
	private int m_nLastShakeIndex = -1;

	// Token: 0x0400122F RID: 4655
	private List<ReactPreset> m_hShakePresets = new List<ReactPreset>();

	// Token: 0x020003C2 RID: 962
	protected class WheelButton
	{
		// Token: 0x0400282D RID: 10285
		public const float STEPANGLE = 36f;

		// Token: 0x0400282E RID: 10286
		public int nCurrentStep = -1;

		// Token: 0x0400282F RID: 10287
		public int nInitialStep = -1;

		// Token: 0x04002830 RID: 10288
		public GameObject hGameObject;

		// Token: 0x04002831 RID: 10289
		public SelectableObject hSelectableObject;
	}

	// Token: 0x020003C3 RID: 963
	protected class ConfirmButton
	{
		// Token: 0x04002832 RID: 10290
		public bool bIsPushed;

		// Token: 0x04002833 RID: 10291
		public GameObject hGameObject;

		// Token: 0x04002834 RID: 10292
		public SelectableObject hSelectableObject;
	}

	// Token: 0x020003C4 RID: 964
	public class PADLOCKSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001E86 RID: 7814 RVA: 0x000EF1F8 File Offset: 0x000ED3F8
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.nWheelCount = hBinaryReader.ReadInt32();
			this.hCurrentSteps.Clear();
			for (int i = 0; i < this.nWheelCount; i++)
			{
				this.hCurrentSteps.Add(hBinaryReader.ReadInt32());
			}
		}

		// Token: 0x06001E87 RID: 7815 RVA: 0x000EF240 File Offset: 0x000ED440
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.nWheelCount);
			for (int i = 0; i < this.nWheelCount; i++)
			{
				hBinaryWriter.Write(this.hCurrentSteps[i]);
			}
		}

		// Token: 0x04002835 RID: 10293
		public int nWheelCount;

		// Token: 0x04002836 RID: 10294
		public List<int> hCurrentSteps = new List<int>();
	}
}
