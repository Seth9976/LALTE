using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x02000136 RID: 310
[RequireComponent(typeof(PuzzleView))]
public class PBoxSafeBoxClock : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000EF3 RID: 3827 RVA: 0x0007593C File Offset: 0x00073B3C
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPuzzleView.GetMenuNavigator().SetCustomInputRepeatTime(0.4f, 0.05f);
		this.m_hPuzzleView.EnableConfirmRepeatMode();
		hSelectableObjects = new List<SelectableObject>();
		this.m_hHandleButton = new PBoxSafeBoxClock.ConfirmButton();
		this.m_hHandleButton.hGameObject = this.confirmButton;
		if (this.m_hHandleButton.hGameObject != null)
		{
			this.m_hHandleButton.hSelectableObject = this.m_hHandleButton.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hHandleButton.hSelectableObject);
		this.m_hHourButton = new PBoxSafeBoxClock.HourButton();
		this.m_hHourButton.hGameObject = this.hourButton;
		if (this.m_hHourButton.hGameObject != null)
		{
			this.m_hHourButton.hSelectableObject = this.m_hHourButton.hGameObject.AddComponent<SelectableObject>();
			if (this.noHighlightRenderers != null && this.noHighlightRenderers.Count > 0)
			{
				this.m_hHourButton.hSelectableObject.Init(this.noHighlightRenderers);
			}
		}
		hSelectableObjects.Add(this.m_hHourButton.hSelectableObject);
		this.m_hMinuteButton = new PBoxSafeBoxClock.MinuteButton();
		this.m_hMinuteButton.hGameObject = this.minuteButton;
		if (this.m_hMinuteButton.hGameObject != null)
		{
			this.m_hMinuteButton.hSelectableObject = this.m_hMinuteButton.hGameObject.AddComponent<SelectableObject>();
			if (this.noHighlightRenderers != null && this.noHighlightRenderers.Count > 0)
			{
				this.m_hMinuteButton.hSelectableObject.Init(this.noHighlightRenderers);
			}
		}
		hSelectableObjects.Add(this.m_hMinuteButton.hSelectableObject);
		this.SnapWheelRotation();
		try
		{
			this.m_nCurrentCorrectCode = Convert.ToInt32(this.correctCode);
		}
		catch
		{
		}
	}

	// Token: 0x06000EF4 RID: 3828 RVA: 0x00075B2C File Offset: 0x00073D2C
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_bConfirmed = false;
		if (this.m_hHourButton.hGameObject != null)
		{
			if (!bLoadState)
			{
				this.m_hHourButton.nCurrentStep = this.m_hHourButton.nInitialStep;
			}
			this.m_hHourButton.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, (float)this.m_hHourButton.nCurrentStep * 30f);
		}
		if (this.m_hMinuteButton.hGameObject != null)
		{
			if (!bLoadState)
			{
				this.m_hMinuteButton.nCurrentStep = this.m_hMinuteButton.nInitialStep;
			}
			this.m_hMinuteButton.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, (float)this.m_hMinuteButton.nCurrentStep * 6f);
		}
	}

	// Token: 0x06000EF5 RID: 3829 RVA: 0x00075C0C File Offset: 0x00073E0C
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			PBoxSafeBoxClock.SAFEBOXCLOCKSTATE safeboxclockstate = (PBoxSafeBoxClock.SAFEBOXCLOCKSTATE)objectstate;
			this.m_hHourButton.nCurrentStep = safeboxclockstate.nHourStep;
			this.m_hMinuteButton.nCurrentStep = safeboxclockstate.nMinuteStep;
			this.OnPuzzleViewReset(true);
		}
	}

	// Token: 0x06000EF6 RID: 3830 RVA: 0x00075C5C File Offset: 0x00073E5C
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
		PBoxSafeBoxClock.SAFEBOXCLOCKSTATE safeboxclockstate = new PBoxSafeBoxClock.SAFEBOXCLOCKSTATE();
		safeboxclockstate.nHourStep = this.m_hHourButton.nCurrentStep;
		safeboxclockstate.nMinuteStep = this.m_hMinuteButton.nCurrentStep;
		hSaveData.hObjectStates.Add(this, safeboxclockstate);
	}

	// Token: 0x06000EF7 RID: 3831 RVA: 0x00075CA0 File Offset: 0x00073EA0
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		if (this.m_hHourButton.hGameObject != null && this.m_hHourButton.nCurrentStep != -1)
		{
			this.m_hHourButton.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, (float)this.m_hHourButton.nCurrentStep * 30f);
		}
		if (this.m_hMinuteButton.hGameObject != null && this.m_hMinuteButton.nCurrentStep != -1)
		{
			this.m_hMinuteButton.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, (float)this.m_hMinuteButton.nCurrentStep * 6f);
		}
		this.m_hPuzzleView.RequestSelection(this.m_hHourButton.hSelectableObject, true, true);
	}

	// Token: 0x06000EF8 RID: 3832 RVA: 0x00075D79 File Offset: 0x00073F79
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		this.m_bConfirmed = false;
	}

	// Token: 0x06000EF9 RID: 3833 RVA: 0x00075D88 File Offset: 0x00073F88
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
				if (this.CheckSolution())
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
		else if (this.m_hHourButton.hSelectableObject == hSelection)
		{
			if (this.m_hReactHandler.IsEventsFinished(this.m_hHourButton.hGameObject))
			{
				this.m_bSnapWheelRotation = true;
				if (this.hourSpinPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hHourButton.hGameObject, this.hourSpinPreset, 0f, false, false, false, false);
				}
				return true;
			}
		}
		else if (this.m_hMinuteButton.hSelectableObject == hSelection && this.m_hReactHandler.IsEventsFinished(this.m_hMinuteButton.hGameObject))
		{
			this.m_bSnapWheelRotation = true;
			if (this.minuteSpinPreset != null)
			{
				this.m_hReactHandler.RequestEvents(this.m_hMinuteButton.hGameObject, this.minuteSpinPreset, 0f, false, false, false, false);
			}
			return true;
		}
		return false;
	}

	// Token: 0x06000EFA RID: 3834 RVA: 0x00075F44 File Offset: 0x00074144
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_bConfirmed)
		{
			return;
		}
		if (hSelection != null)
		{
			if (this.m_hHandleButton.hSelectableObject == hSelection)
			{
				if (nInput == SGMenuNavigator.INPUTDIR.RIGHT)
				{
					this.m_hPuzzleView.RequestSelection(this.m_hMinuteButton.hSelectableObject, false, false);
					return;
				}
				interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
				return;
			}
			else if (this.m_hHourButton.hSelectableObject == hSelection || this.m_hMinuteButton.hSelectableObject == hSelection)
			{
				int num = ((this.m_hHourButton.hSelectableObject == hSelection) ? 1 : 0);
				int num2 = num;
				switch (nInput)
				{
				case SGMenuNavigator.INPUTDIR.UP:
					if (num2 > 0)
					{
						num2--;
					}
					break;
				case SGMenuNavigator.INPUTDIR.RIGHT:
				case SGMenuNavigator.INPUTDIR.DOWN:
					if (num2 < 1)
					{
						num2++;
					}
					break;
				case SGMenuNavigator.INPUTDIR.LEFT:
					if (num2 > 0)
					{
						num2--;
					}
					else
					{
						num2 = -1;
					}
					break;
				}
				if (num2 == -1)
				{
					this.m_hPuzzleView.RequestSelection(this.m_hHandleButton.hSelectableObject, false, false);
					return;
				}
				if (num2 == num)
				{
					interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
					return;
				}
				if (num2 == 1)
				{
					this.m_hPuzzleView.RequestSelection(this.m_hHourButton.hSelectableObject, false, false);
					return;
				}
				this.m_hPuzzleView.RequestSelection(this.m_hMinuteButton.hSelectableObject, false, false);
				return;
			}
		}
		else
		{
			this.m_hPuzzleView.RequestSelection(this.m_hMinuteButton.hSelectableObject, false, false);
		}
	}

	// Token: 0x06000EFB RID: 3835 RVA: 0x000760F0 File Offset: 0x000742F0
	private void SnapWheelRotation()
	{
		if (this.m_hHourButton.hGameObject != null)
		{
			Quaternion localRotation = this.m_hHourButton.hGameObject.transform.localRotation;
			float num;
			for (num = Vector3.SignedAngle(Vector3.up, localRotation * Vector3.up, Vector3.forward); num < 0f; num += 360f)
			{
			}
			num -= (float)((int)(num / 360f) * 360);
			this.m_hHourButton.nCurrentStep = (int)((num + 1f) / 30f) % 12;
			if (this.m_hHourButton.nInitialStep == -1)
			{
				this.m_hHourButton.nInitialStep = this.m_hHourButton.nCurrentStep;
			}
			num = (float)this.m_hHourButton.nCurrentStep * 30f;
			this.m_hHourButton.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, num);
		}
		if (this.m_hMinuteButton.hGameObject != null)
		{
			Quaternion localRotation2 = this.m_hMinuteButton.hGameObject.transform.localRotation;
			float num2;
			for (num2 = Vector3.SignedAngle(Vector3.up, localRotation2 * Vector3.up, Vector3.forward); num2 < 0f; num2 += 360f)
			{
			}
			num2 -= (float)((int)(num2 / 360f) * 360);
			this.m_hMinuteButton.nCurrentStep = (int)((num2 + 1f) / 6f) % 60;
			if (this.m_hMinuteButton.nInitialStep == -1)
			{
				this.m_hMinuteButton.nInitialStep = this.m_hMinuteButton.nCurrentStep;
			}
			num2 = (float)this.m_hMinuteButton.nCurrentStep * 6f;
			this.m_hMinuteButton.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, num2);
		}
	}

	// Token: 0x06000EFC RID: 3836 RVA: 0x000762C3 File Offset: 0x000744C3
	private bool CheckSolution()
	{
		return this.m_hMinuteButton.nCurrentStep + (12 + this.m_hHourButton.nCurrentStep) * 100 == this.m_nCurrentCorrectCode;
	}

	// Token: 0x06000EFD RID: 3837 RVA: 0x000762EC File Offset: 0x000744EC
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
					this.m_bSolved = this.CheckSolution();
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
				}
			}
		}
	}

	// Token: 0x040010BD RID: 4285
	[HideInInspector]
	public string correctCode = "1847";

	// Token: 0x040010BE RID: 4286
	[HideInInspector]
	public DocumentAsset hintDocument;

	// Token: 0x040010BF RID: 4287
	[HideInInspector]
	public Interact hintInteractInRoom;

	// Token: 0x040010C0 RID: 4288
	[HideInInspector]
	public GameObject hourButton;

	// Token: 0x040010C1 RID: 4289
	[HideInInspector]
	public ReactPreset hourSpinPreset;

	// Token: 0x040010C2 RID: 4290
	[HideInInspector]
	public GameObject minuteButton;

	// Token: 0x040010C3 RID: 4291
	[HideInInspector]
	public ReactPreset minuteSpinPreset;

	// Token: 0x040010C4 RID: 4292
	[HideInInspector]
	public GameObject confirmButton;

	// Token: 0x040010C5 RID: 4293
	[HideInInspector]
	public ReactPreset confirmOpenPreset;

	// Token: 0x040010C6 RID: 4294
	[HideInInspector]
	public ReactPreset confirmLockedPreset;

	// Token: 0x040010C7 RID: 4295
	[HideInInspector]
	public List<Renderer> noHighlightRenderers;

	// Token: 0x040010C8 RID: 4296
	private bool m_bConfirmed;

	// Token: 0x040010C9 RID: 4297
	private bool m_bSnapWheelRotation;

	// Token: 0x040010CA RID: 4298
	private PBoxSafeBoxClock.HourButton m_hHourButton;

	// Token: 0x040010CB RID: 4299
	private PBoxSafeBoxClock.MinuteButton m_hMinuteButton;

	// Token: 0x040010CC RID: 4300
	private PBoxSafeBoxClock.ConfirmButton m_hHandleButton;

	// Token: 0x040010CD RID: 4301
	private int m_nCurrentCorrectCode;

	// Token: 0x0200039F RID: 927
	protected class HourButton
	{
		// Token: 0x040027AF RID: 10159
		public const float STEPANGLE = 30f;

		// Token: 0x040027B0 RID: 10160
		public int nCurrentStep = -1;

		// Token: 0x040027B1 RID: 10161
		public int nInitialStep = -1;

		// Token: 0x040027B2 RID: 10162
		public GameObject hGameObject;

		// Token: 0x040027B3 RID: 10163
		public SelectableObject hSelectableObject;
	}

	// Token: 0x020003A0 RID: 928
	protected class MinuteButton
	{
		// Token: 0x040027B4 RID: 10164
		public const float STEPANGLE = 6f;

		// Token: 0x040027B5 RID: 10165
		public int nCurrentStep = -1;

		// Token: 0x040027B6 RID: 10166
		public int nInitialStep = -1;

		// Token: 0x040027B7 RID: 10167
		public GameObject hGameObject;

		// Token: 0x040027B8 RID: 10168
		public SelectableObject hSelectableObject;
	}

	// Token: 0x020003A1 RID: 929
	protected class ConfirmButton
	{
		// Token: 0x040027B9 RID: 10169
		public GameObject hGameObject;

		// Token: 0x040027BA RID: 10170
		public SelectableObject hSelectableObject;
	}

	// Token: 0x020003A2 RID: 930
	public class SAFEBOXCLOCKSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001E5E RID: 7774 RVA: 0x000EEE16 File Offset: 0x000ED016
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.nHourStep = hBinaryReader.ReadInt32();
			this.nMinuteStep = hBinaryReader.ReadInt32();
		}

		// Token: 0x06001E5F RID: 7775 RVA: 0x000EEE30 File Offset: 0x000ED030
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.nHourStep);
			hBinaryWriter.Write(this.nMinuteStep);
		}

		// Token: 0x040027BB RID: 10171
		public int nHourStep;

		// Token: 0x040027BC RID: 10172
		public int nMinuteStep;
	}
}
