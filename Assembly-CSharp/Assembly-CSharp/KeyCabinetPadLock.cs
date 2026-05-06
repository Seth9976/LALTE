using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x02000126 RID: 294
[RequireComponent(typeof(PuzzleView))]
public class KeyCabinetPadLock : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000E0F RID: 3599 RVA: 0x0006A4BC File Offset: 0x000686BC
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hWheelButtons = new List<KeyCabinetPadLock.WheelButton>();
		hSelectableObjects = new List<SelectableObject>();
		this.m_hConfirmButton = new KeyCabinetPadLock.ConfirmButton();
		this.m_hConfirmButton.hGameObject = this.confirmButton;
		if (this.m_hConfirmButton.hGameObject != null)
		{
			this.m_hConfirmButton.hSelectableObject = this.m_hConfirmButton.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hConfirmButton.hSelectableObject);
		for (int i = 0; i < this.wheelButtons.Length; i++)
		{
			KeyCabinetPadLock.WheelButton wheelButton = new KeyCabinetPadLock.WheelButton();
			wheelButton.hGameObject = this.wheelButtons[i];
			if (wheelButton.hGameObject != null)
			{
				wheelButton.hSelectableObject = wheelButton.hGameObject.AddComponent<SelectableObject>();
				if (this.noHighlightRenderers != null && this.noHighlightRenderers.Count > 0)
				{
					wheelButton.hSelectableObject.Init(this.noHighlightRenderers);
				}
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

	// Token: 0x06000E10 RID: 3600 RVA: 0x0006A668 File Offset: 0x00068868
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_nLastWheelIndex = 0;
		this.m_hConfirmButton.bIsPushed = false;
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			KeyCabinetPadLock.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null)
			{
				if (!bLoadState)
				{
					wheelButton.nCurrentStep = wheelButton.nInitialStep;
				}
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, (float)wheelButton.nCurrentStep * 90f);
			}
		}
	}

	// Token: 0x06000E11 RID: 3601 RVA: 0x0006A6FC File Offset: 0x000688FC
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			KeyCabinetPadLock.KEYCABINETSTATE keycabinetstate = (KeyCabinetPadLock.KEYCABINETSTATE)objectstate;
			for (int i = 0; i < 8; i++)
			{
				this.m_hWheelButtons[i].nCurrentStep = keycabinetstate.hCurrentSteps[i];
			}
			this.OnPuzzleViewReset(true);
		}
	}

	// Token: 0x06000E12 RID: 3602 RVA: 0x0006A750 File Offset: 0x00068950
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
		KeyCabinetPadLock.KEYCABINETSTATE keycabinetstate = new KeyCabinetPadLock.KEYCABINETSTATE();
		keycabinetstate.hCurrentSteps.Clear();
		for (int i = 0; i < 8; i++)
		{
			KeyCabinetPadLock.WheelButton wheelButton = this.m_hWheelButtons[i];
			keycabinetstate.hCurrentSteps.Add(wheelButton.nCurrentStep);
		}
		hSaveData.hObjectStates.Add(this, keycabinetstate);
	}

	// Token: 0x06000E13 RID: 3603 RVA: 0x0006A7A8 File Offset: 0x000689A8
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			KeyCabinetPadLock.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null && wheelButton.nCurrentStep != -1)
			{
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, (float)wheelButton.nCurrentStep * 90f);
			}
		}
		this.m_hPuzzleView.RequestSelection(this.m_hWheelButtons[0].hSelectableObject, true, true);
	}

	// Token: 0x06000E14 RID: 3604 RVA: 0x0006A83F File Offset: 0x00068A3F
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		this.m_nLastWheelIndex = 0;
		this.m_hConfirmButton.bIsPushed = false;
	}

	// Token: 0x06000E15 RID: 3605 RVA: 0x0006A85C File Offset: 0x00068A5C
	public override SelectableObject GetLookAtSelection()
	{
		SelectableObject currentSelection = this.m_hPuzzleView.GetCurrentSelection();
		if (currentSelection != null)
		{
			return currentSelection;
		}
		return this.m_hConfirmButton.hSelectableObject;
	}

	// Token: 0x06000E16 RID: 3606 RVA: 0x0006A88C File Offset: 0x00068A8C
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
				KeyCabinetPadLock.WheelButton wheelButton = this.m_hWheelButtons[i];
				if (!(wheelButton.hSelectableObject != hSelection))
				{
					if (this.m_hReactHandler.IsEventsFinished(wheelButton.hGameObject))
					{
						this.m_bSnapWheelRotation = true;
						if (this.wheelSpinPreset != null)
						{
							this.m_hReactHandler.RequestEvents(wheelButton.hGameObject, this.wheelSpinPreset, 0f, false, false, false, false);
						}
						if (i % 4 < 2)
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

	// Token: 0x06000E17 RID: 3607 RVA: 0x0006AA24 File Offset: 0x00068C24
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

	// Token: 0x06000E18 RID: 3608 RVA: 0x0006AA8C File Offset: 0x00068C8C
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

	// Token: 0x06000E19 RID: 3609 RVA: 0x0006AAD0 File Offset: 0x00068CD0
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
			int num2 = ((num != -1) ? (num / 4) : 2);
			switch (nInput)
			{
			case SGMenuNavigator.INPUTDIR.UP:
				if (num2 == 1)
				{
					num -= 4;
				}
				else if (num2 == 0)
				{
					num = -1;
				}
				break;
			case SGMenuNavigator.INPUTDIR.RIGHT:
				if (num2 == 0 && num < 3)
				{
					num++;
				}
				else if (num2 == 1 && num < 7)
				{
					num++;
				}
				break;
			case SGMenuNavigator.INPUTDIR.DOWN:
				if (num2 == 0)
				{
					num += 4;
				}
				break;
			case SGMenuNavigator.INPUTDIR.LEFT:
				if (num2 == 0 && num > 0)
				{
					num--;
				}
				else if (num2 == 1 && num > 4)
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

	// Token: 0x06000E1A RID: 3610 RVA: 0x0006AC90 File Offset: 0x00068E90
	private void SnapWheelRotation()
	{
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			KeyCabinetPadLock.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null)
			{
				Quaternion localRotation = wheelButton.hGameObject.transform.localRotation;
				float num;
				for (num = Vector3.SignedAngle(Vector3.up, localRotation * Vector3.up, Vector3.forward); num < 0f; num += 360f)
				{
				}
				num -= (float)((int)(num / 360f) * 360);
				wheelButton.nCurrentStep = (int)((num + 1f) / 90f) % 4;
				if (wheelButton.nInitialStep == -1)
				{
					wheelButton.nInitialStep = wheelButton.nCurrentStep;
				}
				num = (float)wheelButton.nCurrentStep * 90f;
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, num);
			}
		}
	}

	// Token: 0x06000E1B RID: 3611 RVA: 0x0006AD80 File Offset: 0x00068F80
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
					for (int i = 0; i < this.m_hWheelButtons.Count; i++)
					{
						if (this.m_hWheelButtons[i].nCurrentStep != 0)
						{
							this.m_bSolved = false;
						}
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

	// Token: 0x04000F83 RID: 3971
	[HideInInspector]
	public GameObject[] wheelButtons = new GameObject[8];

	// Token: 0x04000F84 RID: 3972
	[HideInInspector]
	public ReactPreset wheelSpinPreset;

	// Token: 0x04000F85 RID: 3973
	[HideInInspector]
	public GameObject leftSideShakeParent;

	// Token: 0x04000F86 RID: 3974
	[HideInInspector]
	public ReactPreset[] leftSideShakePresets;

	// Token: 0x04000F87 RID: 3975
	[HideInInspector]
	public GameObject rightSideShakeParent;

	// Token: 0x04000F88 RID: 3976
	[HideInInspector]
	public ReactPreset[] rightSideShakePresets;

	// Token: 0x04000F89 RID: 3977
	[HideInInspector]
	public GameObject confirmButton;

	// Token: 0x04000F8A RID: 3978
	[HideInInspector]
	public ReactPreset confirmPushPreset;

	// Token: 0x04000F8B RID: 3979
	[HideInInspector]
	public ReactPreset confirmRestorePreset;

	// Token: 0x04000F8C RID: 3980
	[HideInInspector]
	public GameObject confirmButtonPart;

	// Token: 0x04000F8D RID: 3981
	[HideInInspector]
	public ReactPreset confirmPartPushPreset;

	// Token: 0x04000F8E RID: 3982
	[HideInInspector]
	public ReactPreset confirmPartRestorePreset;

	// Token: 0x04000F8F RID: 3983
	[HideInInspector]
	public List<Renderer> noHighlightRenderers;

	// Token: 0x04000F90 RID: 3984
	private int m_nLastWheelIndex;

	// Token: 0x04000F91 RID: 3985
	private bool m_bSnapWheelRotation;

	// Token: 0x04000F92 RID: 3986
	private KeyCabinetPadLock.ConfirmButton m_hConfirmButton;

	// Token: 0x04000F93 RID: 3987
	private List<KeyCabinetPadLock.WheelButton> m_hWheelButtons;

	// Token: 0x04000F94 RID: 3988
	private int m_nLastLeftShakeIndex = -1;

	// Token: 0x04000F95 RID: 3989
	private int m_nLastRightShakeIndex = -1;

	// Token: 0x04000F96 RID: 3990
	private List<ReactPreset> m_hLeftShakePresets = new List<ReactPreset>();

	// Token: 0x04000F97 RID: 3991
	private List<ReactPreset> m_hRightShakePresets = new List<ReactPreset>();

	// Token: 0x0200037C RID: 892
	protected class WheelButton
	{
		// Token: 0x04002736 RID: 10038
		public const float STEPANGLE = 90f;

		// Token: 0x04002737 RID: 10039
		public int nCurrentStep = -1;

		// Token: 0x04002738 RID: 10040
		public int nInitialStep = -1;

		// Token: 0x04002739 RID: 10041
		public GameObject hGameObject;

		// Token: 0x0400273A RID: 10042
		public SelectableObject hSelectableObject;
	}

	// Token: 0x0200037D RID: 893
	protected class ConfirmButton
	{
		// Token: 0x0400273B RID: 10043
		public bool bIsPushed;

		// Token: 0x0400273C RID: 10044
		public GameObject hGameObject;

		// Token: 0x0400273D RID: 10045
		public SelectableObject hSelectableObject;
	}

	// Token: 0x0200037E RID: 894
	public class KEYCABINETSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001E2A RID: 7722 RVA: 0x000EE874 File Offset: 0x000ECA74
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.hCurrentSteps.Clear();
			for (int i = 0; i < 8; i++)
			{
				this.hCurrentSteps.Add(hBinaryReader.ReadInt32());
			}
		}

		// Token: 0x06001E2B RID: 7723 RVA: 0x000EE8AC File Offset: 0x000ECAAC
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			for (int i = 0; i < 8; i++)
			{
				hBinaryWriter.Write(this.hCurrentSteps[i]);
			}
		}

		// Token: 0x0400273E RID: 10046
		public List<int> hCurrentSteps = new List<int>();
	}
}
