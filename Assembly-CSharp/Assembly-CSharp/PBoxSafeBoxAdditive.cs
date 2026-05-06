using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x02000135 RID: 309
[RequireComponent(typeof(PuzzleView))]
public class PBoxSafeBoxAdditive : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000EE5 RID: 3813 RVA: 0x00074D54 File Offset: 0x00072F54
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hWheelButtons = new List<PBoxSafeBoxAdditive.WheelButton>();
		hSelectableObjects = new List<SelectableObject>();
		this.m_hHandleButton = new PBoxSafeBoxAdditive.ConfirmButton();
		this.m_hHandleButton.hGameObject = this.confirmButton;
		if (this.m_hHandleButton.hGameObject != null)
		{
			this.m_hHandleButton.hSelectableObject = this.m_hHandleButton.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hHandleButton.hSelectableObject);
		for (int i = 0; i < this.wheelButtons.Length; i++)
		{
			PBoxSafeBoxAdditive.WheelButton wheelButton = new PBoxSafeBoxAdditive.WheelButton();
			wheelButton.hGameObject = this.wheelButtons[i];
			if (wheelButton.hGameObject != null)
			{
				wheelButton.hSelectableObject = wheelButton.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hWheelButtons.Add(wheelButton);
			hSelectableObjects.Add(wheelButton.hSelectableObject);
			this.m_hCurrentButtonNumbers[i] = this.wheelNumbers[i];
		}
		this.m_fDisplayCountDuration = ((this.displayNumberPreset != null) ? this.displayNumberPreset.GetTotalDuration() : 0.5f);
		this.SnapWheelRotation();
		this.ApplyCustomSolution(this.correctCode);
	}

	// Token: 0x06000EE6 RID: 3814 RVA: 0x00074E98 File Offset: 0x00073098
	public override void ApplyCustomSolution(string sCode)
	{
		this.correctCode = sCode;
		try
		{
			this.m_nCurrentCorrectCode = Convert.ToInt32(this.correctCode);
		}
		catch
		{
		}
		int nCurrentCorrectCode = this.m_nCurrentCorrectCode;
		if (nCurrentCorrectCode <= 1807)
		{
			if (nCurrentCorrectCode == 1798)
			{
				this.m_hCurrentButtonNumbers[0] = 6;
				this.m_hCurrentButtonNumbers[1] = 90;
				this.m_hCurrentButtonNumbers[2] = 400;
				return;
			}
			if (nCurrentCorrectCode != 1807)
			{
				return;
			}
			this.m_hCurrentButtonNumbers[0] = 9;
			this.m_hCurrentButtonNumbers[1] = 60;
			this.m_hCurrentButtonNumbers[2] = 400;
			return;
		}
		else
		{
			if (nCurrentCorrectCode == 1846)
			{
				this.m_hCurrentButtonNumbers[0] = 3;
				this.m_hCurrentButtonNumbers[1] = 80;
				this.m_hCurrentButtonNumbers[2] = 400;
				return;
			}
			if (nCurrentCorrectCode != 2347)
			{
				return;
			}
			this.m_hCurrentButtonNumbers[0] = 7;
			this.m_hCurrentButtonNumbers[1] = 60;
			this.m_hCurrentButtonNumbers[2] = 700;
			return;
		}
	}

	// Token: 0x06000EE7 RID: 3815 RVA: 0x00074FBC File Offset: 0x000731BC
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_bConfirmed = false;
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			PBoxSafeBoxAdditive.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null)
			{
				if (!bLoadState)
				{
					wheelButton.nCurrentStep = wheelButton.nInitialStep;
				}
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, (float)(wheelButton.nCurrentStep * this.wheelSpinStepAngle));
			}
		}
		int nCurrentDisplayValue = this.m_nCurrentDisplayValue;
		this.m_nCurrentDisplayValue = -1;
		if (!bLoadState)
		{
			this.SetDisplayValue(0);
			return;
		}
		this.SetDisplayValue(nCurrentDisplayValue);
	}

	// Token: 0x06000EE8 RID: 3816 RVA: 0x00075064 File Offset: 0x00073264
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			PBoxSafeBoxAdditive.SAFEBOXADDITIVESTATE safeboxadditivestate = (PBoxSafeBoxAdditive.SAFEBOXADDITIVESTATE)objectstate;
			this.m_nCurrentDisplayValue = safeboxadditivestate.nCurrentDisplayValue;
			for (int i = 0; i < 3; i++)
			{
				this.m_hWheelButtons[i].nCurrentStep = safeboxadditivestate.hCurrentSteps[i];
			}
			this.OnPuzzleViewReset(true);
		}
	}

	// Token: 0x06000EE9 RID: 3817 RVA: 0x000750C4 File Offset: 0x000732C4
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
		PBoxSafeBoxAdditive.SAFEBOXADDITIVESTATE safeboxadditivestate = new PBoxSafeBoxAdditive.SAFEBOXADDITIVESTATE();
		safeboxadditivestate.nCurrentDisplayValue = this.m_nCurrentDisplayValue;
		safeboxadditivestate.hCurrentSteps.Clear();
		for (int i = 0; i < 3; i++)
		{
			PBoxSafeBoxAdditive.WheelButton wheelButton = this.m_hWheelButtons[i];
			safeboxadditivestate.hCurrentSteps.Add(wheelButton.nCurrentStep);
		}
		hSaveData.hObjectStates.Add(this, safeboxadditivestate);
	}

	// Token: 0x06000EEA RID: 3818 RVA: 0x00075128 File Offset: 0x00073328
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			PBoxSafeBoxAdditive.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null && wheelButton.nCurrentStep != -1)
			{
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, (float)(wheelButton.nCurrentStep * this.wheelSpinStepAngle));
			}
		}
		this.m_hPuzzleView.RequestSelection(this.m_hWheelButtons[0].hSelectableObject, true, true);
	}

	// Token: 0x06000EEB RID: 3819 RVA: 0x000751C0 File Offset: 0x000733C0
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		this.m_bConfirmed = false;
	}

	// Token: 0x06000EEC RID: 3820 RVA: 0x000751D0 File Offset: 0x000733D0
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || hSelection == null || this.m_bConfirmed)
		{
			return false;
		}
		if (this.m_hHandleButton.hSelectableObject == hSelection)
		{
			if (this.m_hReactHandler.IsEventsFinished(this.m_hHandleButton.hGameObject))
			{
				this.m_bConfirmed = true;
				if (this.m_nCurrentDisplayValue == this.m_nCurrentCorrectCode)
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
		}
		else
		{
			int i = 0;
			while (i < this.m_hWheelButtons.Count)
			{
				PBoxSafeBoxAdditive.WheelButton wheelButton = this.m_hWheelButtons[i];
				if (!(wheelButton.hSelectableObject != hSelection))
				{
					if (this.m_hReactHandler.IsEventsFinished(wheelButton.hGameObject))
					{
						this.m_bSnapWheelRotation = true;
						if (this.wheelSpinPreset != null)
						{
							this.m_hReactHandler.RequestEvents(wheelButton.hGameObject, this.wheelSpinPreset, 0f, false, false, false, false);
						}
						for (int j = 0; j < 4; j++)
						{
							if (this.displayNumberPreset != null)
							{
								this.m_hReactHandler.RequestEvents(this.displayNumbers[j], this.displayNumberPreset, 0f, false, true, false, false);
							}
						}
						this.m_nDisplayCountAddedValue = 0;
						this.m_nDisplayCountTotalValue += this.m_hCurrentButtonNumbers[i];
						this.m_fDisplayCountTimer = 0f;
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

	// Token: 0x06000EED RID: 3821 RVA: 0x000753B0 File Offset: 0x000735B0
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

	// Token: 0x06000EEE RID: 3822 RVA: 0x000753F4 File Offset: 0x000735F4
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_bConfirmed)
		{
			return;
		}
		if (!(hSelection != null))
		{
			this.m_hPuzzleView.RequestSelection(this.m_hWheelButtons[0].hSelectableObject, false, false);
			return;
		}
		if (this.m_hHandleButton.hSelectableObject == hSelection)
		{
			if (nInput == SGMenuNavigator.INPUTDIR.RIGHT)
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
			if (nInput != SGMenuNavigator.INPUTDIR.RIGHT)
			{
				if (nInput == SGMenuNavigator.INPUTDIR.LEFT)
				{
					if (num > 0)
					{
						num--;
					}
					else
					{
						num = -1;
					}
				}
			}
			else if (num < this.wheelButtons.Length - 1)
			{
				num++;
			}
			if (num == -1)
			{
				this.m_hPuzzleView.RequestSelection(this.m_hHandleButton.hSelectableObject, false, false);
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

	// Token: 0x06000EEF RID: 3823 RVA: 0x0007554C File Offset: 0x0007374C
	private void SetDisplayValue(int nValue)
	{
		if (nValue != this.m_nCurrentDisplayValue)
		{
			for (int i = 0; i < 4; i++)
			{
				GameObject gameObject = this.displayNumbers[i];
				if (!(gameObject == null))
				{
					int num = 0;
					switch (i)
					{
					case 0:
						num = nValue / 1000;
						break;
					case 1:
						num = nValue - nValue / 1000 * 1000;
						num /= 100;
						break;
					case 2:
						num = nValue - nValue / 100 * 100;
						num /= 10;
						break;
					case 3:
						num = nValue % 10;
						break;
					}
					MeshFilter componentInChildren = gameObject.GetComponentInChildren<MeshFilter>();
					if (componentInChildren != null)
					{
						componentInChildren.mesh = null;
						componentInChildren.sharedMesh = this.meshSpriteNumbers[Mathf.Clamp(num, 0, this.meshSpriteNumbers.Length - 1)];
					}
				}
			}
			this.m_nCurrentDisplayValue = nValue;
		}
	}

	// Token: 0x06000EF0 RID: 3824 RVA: 0x0007561C File Offset: 0x0007381C
	private void SnapWheelRotation()
	{
		int num = 0;
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			PBoxSafeBoxAdditive.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null)
			{
				Quaternion localRotation = wheelButton.hGameObject.transform.localRotation;
				float num2;
				for (num2 = Vector3.SignedAngle(Vector3.up, localRotation * Vector3.up, Vector3.forward); num2 < 0f; num2 += 360f)
				{
				}
				num2 -= (float)((int)(num2 / 360f) * 360);
				wheelButton.nCurrentStep = (int)((num2 + 1f) / (float)this.wheelSpinStepAngle) % (360 / this.wheelSpinStepAngle);
				if (wheelButton.nInitialStep == -1)
				{
					wheelButton.nInitialStep = wheelButton.nCurrentStep;
				}
				num2 = (float)(wheelButton.nCurrentStep * this.wheelSpinStepAngle);
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, num2);
				num += wheelButton.nCurrentStep * this.m_hCurrentButtonNumbers[i];
			}
		}
		this.m_nDisplayCountTotalValue = 0;
		this.m_fDisplayCountTimer = float.MaxValue;
		this.SetDisplayValue(num);
	}

	// Token: 0x06000EF1 RID: 3825 RVA: 0x00075758 File Offset: 0x00073958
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
			if ((!this.m_bSolved && !this.m_bFailed && this.m_bConfirmed) || SGFW.IsDebugSolveRequested())
			{
				this.m_bSolved = true;
				if (!SGFW.IsDebugSolveRequested())
				{
					this.m_bSolved = this.m_nCurrentDisplayValue == this.m_nCurrentCorrectCode;
				}
				this.m_bFailed = !this.m_bSolved;
				base.OnSolutionAttempt();
				if (this.m_bSolved)
				{
					for (int i = 0; i < this.solvedEvents.Count; i++)
					{
						PuzzleViewLogicShared.PuzzleSolutionEvent puzzleSolutionEvent = this.solvedEvents[i];
						if (puzzleSolutionEvent.hReactPreset != null)
						{
							this.m_hReactHandler.RequestEvents(puzzleSolutionEvent.hTarget, puzzleSolutionEvent.hReactPreset, 0f, false, false, false, false);
						}
					}
					return;
				}
			}
		}
		else if (this.m_fDisplayCountTimer < this.m_fDisplayCountDuration)
		{
			this.m_fDisplayCountTimer += fDeltaTime;
			int num = (int)((float)this.m_nDisplayCountTotalValue * Mathf.Clamp01(this.m_fDisplayCountTimer / this.m_fDisplayCountDuration)) - this.m_nDisplayCountAddedValue;
			this.SetDisplayValue((this.m_nCurrentDisplayValue + num) % 10000);
			this.m_nDisplayCountAddedValue += num;
		}
	}

	// Token: 0x040010A5 RID: 4261
	[HideInInspector]
	public string correctCode = "1847";

	// Token: 0x040010A6 RID: 4262
	[HideInInspector]
	public DocumentAsset hintDocument;

	// Token: 0x040010A7 RID: 4263
	[HideInInspector]
	public Interact hintInteractInRoom;

	// Token: 0x040010A8 RID: 4264
	[HideInInspector]
	public GameObject[] wheelButtons = new GameObject[3];

	// Token: 0x040010A9 RID: 4265
	[HideInInspector]
	public int[] wheelNumbers = new int[] { 261, 46, 17 };

	// Token: 0x040010AA RID: 4266
	[HideInInspector]
	public ReactPreset wheelSpinPreset;

	// Token: 0x040010AB RID: 4267
	[HideInInspector]
	public int wheelSpinStepAngle = 45;

	// Token: 0x040010AC RID: 4268
	[HideInInspector]
	public GameObject confirmButton;

	// Token: 0x040010AD RID: 4269
	[HideInInspector]
	public ReactPreset confirmOpenPreset;

	// Token: 0x040010AE RID: 4270
	[HideInInspector]
	public ReactPreset confirmLockedPreset;

	// Token: 0x040010AF RID: 4271
	[HideInInspector]
	public GameObject[] displayNumbers = new GameObject[4];

	// Token: 0x040010B0 RID: 4272
	[HideInInspector]
	public ReactPreset displayNumberPreset;

	// Token: 0x040010B1 RID: 4273
	[HideInInspector]
	public Mesh[] meshSpriteNumbers = new Mesh[10];

	// Token: 0x040010B2 RID: 4274
	private bool m_bConfirmed;

	// Token: 0x040010B3 RID: 4275
	private bool m_bSnapWheelRotation;

	// Token: 0x040010B4 RID: 4276
	private PBoxSafeBoxAdditive.ConfirmButton m_hHandleButton;

	// Token: 0x040010B5 RID: 4277
	private List<PBoxSafeBoxAdditive.WheelButton> m_hWheelButtons;

	// Token: 0x040010B6 RID: 4278
	private int m_nCurrentCorrectCode;

	// Token: 0x040010B7 RID: 4279
	private List<int> m_hCurrentButtonNumbers = new List<int> { 0, 0, 0 };

	// Token: 0x040010B8 RID: 4280
	private int m_nCurrentDisplayValue = -1;

	// Token: 0x040010B9 RID: 4281
	private int m_nDisplayCountAddedValue;

	// Token: 0x040010BA RID: 4282
	private int m_nDisplayCountTotalValue;

	// Token: 0x040010BB RID: 4283
	private float m_fDisplayCountTimer;

	// Token: 0x040010BC RID: 4284
	private float m_fDisplayCountDuration;

	// Token: 0x0200039C RID: 924
	protected class WheelButton
	{
		// Token: 0x040027A7 RID: 10151
		public int nCurrentStep = -1;

		// Token: 0x040027A8 RID: 10152
		public int nInitialStep = -1;

		// Token: 0x040027A9 RID: 10153
		public GameObject hGameObject;

		// Token: 0x040027AA RID: 10154
		public SelectableObject hSelectableObject;
	}

	// Token: 0x0200039D RID: 925
	protected class ConfirmButton
	{
		// Token: 0x040027AB RID: 10155
		public GameObject hGameObject;

		// Token: 0x040027AC RID: 10156
		public SelectableObject hSelectableObject;
	}

	// Token: 0x0200039E RID: 926
	public class SAFEBOXADDITIVESTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001E58 RID: 7768 RVA: 0x000EED54 File Offset: 0x000ECF54
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.nCurrentDisplayValue = hBinaryReader.ReadInt32();
			this.hCurrentSteps.Clear();
			for (int i = 0; i < 3; i++)
			{
				this.hCurrentSteps.Add(hBinaryReader.ReadInt32());
			}
		}

		// Token: 0x06001E59 RID: 7769 RVA: 0x000EED98 File Offset: 0x000ECF98
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.nCurrentDisplayValue);
			for (int i = 0; i < 3; i++)
			{
				hBinaryWriter.Write(this.hCurrentSteps[i]);
			}
		}

		// Token: 0x040027AD RID: 10157
		public int nCurrentDisplayValue;

		// Token: 0x040027AE RID: 10158
		public List<int> hCurrentSteps = new List<int>();
	}
}
