using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x0200012F RID: 303
[RequireComponent(typeof(PuzzleView))]
public class PBoxClockLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000E90 RID: 3728 RVA: 0x0007175F File Offset: 0x0006F95F
	protected override bool WantsControllerAudio()
	{
		return false;
	}

	// Token: 0x06000E91 RID: 3729 RVA: 0x00071764 File Offset: 0x0006F964
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 0);
		this.m_hPuzzleView.GetMenuNavigator().SetCustomInputRepeatTime(0.4f, 0.05f);
		hSelectableObjects = new List<SelectableObject>();
		this.m_nCurrentTimeTick = this.initialHours % 12 * 60;
		this.m_nCurrentTimeTick += this.initialMinutes % 60;
		this.m_hHoursHand = new PBoxClockLogic.ClockHand();
		this.m_hHoursHand.hGameObject = this.hoursHand;
		if (this.m_hHoursHand.hGameObject != null)
		{
			this.m_hHoursHand.hTransform = this.m_hHoursHand.hGameObject.transform;
			this.m_hHoursHand.hSelectableObject = this.m_hHoursHand.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hHoursHand.hSelectableObject);
		this.m_hMinutesHand = new PBoxClockLogic.ClockHand();
		this.m_hMinutesHand.hGameObject = this.minutesHand;
		if (this.m_hMinutesHand.hGameObject != null)
		{
			this.m_hMinutesHand.hTransform = this.m_hMinutesHand.hGameObject.transform;
			this.m_hMinutesHand.hSelectableObject = this.m_hMinutesHand.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hMinutesHand.hSelectableObject);
		this.m_hConfirmButton = new PBoxClockLogic.ConfirmButton();
		this.m_hConfirmButton.hGameObject = this.confirmButton;
		if (this.m_hConfirmButton.hGameObject != null)
		{
			this.m_hConfirmButton.hSelectableObject = this.m_hConfirmButton.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hConfirmButton.hSelectableObject);
		this.SnapHandRotation(true);
	}

	// Token: 0x06000E92 RID: 3730 RVA: 0x00071929 File Offset: 0x0006FB29
	public override void GetNonBatchableObjects(List<GameObject> hNonBatchableObjects)
	{
		hNonBatchableObjects.Add(this.hoursHandInRoom01);
		hNonBatchableObjects.Add(this.minutesHandInRoom01);
		hNonBatchableObjects.Add(this.hoursHandInRoom02);
		hNonBatchableObjects.Add(this.minutesHandInRoom02);
	}

	// Token: 0x06000E93 RID: 3731 RVA: 0x0007195C File Offset: 0x0006FB5C
	public void OnClockHintShow(out string sDiff)
	{
		while (!this.m_bPuzzleCanBeSolved)
		{
			this.m_nRandomSolutionDiff = global::UnityEngine.Random.Range(this.solutionRandomDiffMin, this.solutionRandomDiffMax);
			int num = this.m_nCurrentTimeTick + this.m_nRandomSolutionDiff;
			int num2 = this.m_nCurrentTimeTick - this.m_nRandomSolutionDiff;
			if ((num / 60 != this.solutionHours % 12 || num % 60 != this.solutionMinutes % 60) && (num2 / 60 != this.solutionHours % 12 || num2 % 60 != this.solutionMinutes % 60))
			{
				this.m_bPuzzleCanBeSolved = true;
				this.m_sRandomSolutionDiff = this.m_nRandomSolutionDiff.ToString();
			}
		}
		sDiff = this.m_sRandomSolutionDiff;
	}

	// Token: 0x06000E94 RID: 3732 RVA: 0x00071A08 File Offset: 0x0006FC08
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_bPreSolveInProgress = false;
		this.m_bSolvedSpinInProgress = false;
		this.m_hConfirmButton.bIsPushed = false;
		if (!bLoadState)
		{
			this.m_bPuzzleCanBeSolved = false;
			this.m_nCurrentTimeTick = this.initialHours % 12 * 60;
			this.m_nCurrentTimeTick += this.initialMinutes % 60;
		}
		this.SnapHandRotation(true);
	}

	// Token: 0x06000E95 RID: 3733 RVA: 0x00071A70 File Offset: 0x0006FC70
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			PBoxClockLogic.CLOCKLOGICSTATE clocklogicstate = (PBoxClockLogic.CLOCKLOGICSTATE)objectstate;
			this.m_nCurrentTimeTick = clocklogicstate.nCurrentTimeTick;
			this.m_nRandomSolutionDiff = clocklogicstate.nRandomSolutionDiff;
			this.m_sRandomSolutionDiff = this.m_nRandomSolutionDiff.ToString();
			this.m_bPuzzleCanBeSolved = clocklogicstate.bPuzzleCanBeSolved;
		}
	}

	// Token: 0x06000E96 RID: 3734 RVA: 0x00071ACC File Offset: 0x0006FCCC
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
		PBoxClockLogic.CLOCKLOGICSTATE clocklogicstate = new PBoxClockLogic.CLOCKLOGICSTATE();
		clocklogicstate.nCurrentTimeTick = this.m_nCurrentTimeTick;
		clocklogicstate.nRandomSolutionDiff = this.m_nRandomSolutionDiff;
		clocklogicstate.bPuzzleCanBeSolved = this.m_bPuzzleCanBeSolved;
		hSaveData.hObjectStates.Add(this, clocklogicstate);
	}

	// Token: 0x06000E97 RID: 3735 RVA: 0x00071B10 File Offset: 0x0006FD10
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_hPuzzleView.RequestSelection(this.m_hConfirmButton.hSelectableObject, true, true);
		this.m_hMinutesHand.hSelectableObject.SetHighlightValue(1f);
	}

	// Token: 0x06000E98 RID: 3736 RVA: 0x00071B45 File Offset: 0x0006FD45
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		this.m_bPreSolveInProgress = false;
		this.m_bSolvedSpinInProgress = false;
		this.m_hConfirmButton.bIsPushed = false;
		this.m_hMinutesHand.hSelectableObject.SetHighlightValue(0f);
		this.SnapHandRotation(true);
	}

	// Token: 0x06000E99 RID: 3737 RVA: 0x00071B84 File Offset: 0x0006FD84
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || hSelection == null || this.m_hConfirmButton.bIsPushed)
		{
			return false;
		}
		if (this.m_hConfirmButton.hSelectableObject == hSelection && this.m_hReactHandler.IsEventsFinished(this.m_hConfirmButton.hGameObject))
		{
			this.m_hConfirmButton.bIsPushed = true;
			if (this.confirmPushPreset != null)
			{
				this.m_hReactHandler.RequestEvents(this.m_hConfirmButton.hGameObject, this.confirmPushPreset, 0f, false, false, false, false);
			}
			return true;
		}
		return false;
	}

	// Token: 0x06000E9A RID: 3738 RVA: 0x00071C28 File Offset: 0x0006FE28
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_hConfirmButton.bIsPushed)
		{
			return;
		}
		if (nInput != SGMenuNavigator.INPUTDIR.RIGHT)
		{
			if (nInput == SGMenuNavigator.INPUTDIR.LEFT)
			{
				this.m_nCurrentTimeTick--;
				this.m_nCurrentRotationTick--;
				if (this.m_nCurrentTimeTick < 0)
				{
					this.m_nCurrentTimeTick = 719;
				}
				this.handTickSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
				return;
			}
		}
		else
		{
			this.m_nCurrentTimeTick++;
			this.m_nCurrentRotationTick++;
			if (this.m_nCurrentTimeTick == 720)
			{
				this.m_nCurrentTimeTick = 0;
			}
			this.handTickSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
		}
	}

	// Token: 0x06000E9B RID: 3739 RVA: 0x00071D1C File Offset: 0x0006FF1C
	private void SnapHandRotation(bool bIncludeRoom = false)
	{
		float num = (float)(this.m_nCurrentTimeTick / 60) * 30f + (float)(this.m_nCurrentTimeTick % 60) / 60f * 30f;
		float num2 = (float)(this.m_nCurrentTimeTick % 60) * 6f;
		this.m_nCurrentRotationTick = this.m_nCurrentTimeTick;
		if (this.m_hHoursHand.hTransform != null)
		{
			this.m_hHoursHand.qCurrentRotation = Quaternion.Euler(0f, 0f, num);
			this.m_hHoursHand.hTransform.localRotation = this.m_hHoursHand.qCurrentRotation;
		}
		if (this.m_hMinutesHand.hTransform != null)
		{
			this.m_hMinutesHand.qCurrentRotation = Quaternion.Euler(0f, 0f, num2);
			this.m_hMinutesHand.hTransform.localRotation = this.m_hMinutesHand.qCurrentRotation;
		}
		if (bIncludeRoom)
		{
			if (this.hoursHandInRoom01 != null)
			{
				this.hoursHandInRoom01.transform.localRotation = this.m_hHoursHand.qCurrentRotation;
			}
			if (this.minutesHandInRoom01 != null)
			{
				this.minutesHandInRoom01.transform.localRotation = this.m_hMinutesHand.qCurrentRotation;
			}
			if (this.hoursHandInRoom02 != null)
			{
				this.hoursHandInRoom02.transform.localRotation = this.m_hHoursHand.qCurrentRotation;
			}
			if (this.minutesHandInRoom02 != null)
			{
				this.minutesHandInRoom02.transform.localRotation = this.m_hMinutesHand.qCurrentRotation;
			}
		}
	}

	// Token: 0x06000E9C RID: 3740 RVA: 0x00071EAC File Offset: 0x000700AC
	private void UpdateHandRotation(float fDeltaTime)
	{
		float num3;
		float num4;
		if (this.m_nCurrentRotationTick < 0)
		{
			float num = (float)(11 - -(float)this.m_nCurrentRotationTick / 60);
			int num2 = 59 - -this.m_nCurrentRotationTick % 60;
			num3 = num * 30f + (float)num2 / 60f * 30f;
			num4 = (float)num2 * 6f;
		}
		else
		{
			num3 = (float)(this.m_nCurrentRotationTick / 60) * 30f + (float)(this.m_nCurrentRotationTick % 60) / 60f * 30f;
			num4 = (float)(this.m_nCurrentRotationTick % 60) * 6f;
		}
		if (this.m_hHoursHand.hTransform != null)
		{
			this.m_hHoursHand.qCurrentRotation = Quaternion.Slerp(this.m_hHoursHand.qCurrentRotation, Quaternion.Euler(0f, 0f, num3), fDeltaTime * 12f);
			this.m_hHoursHand.hTransform.localRotation = this.m_hHoursHand.qCurrentRotation;
		}
		if (this.m_hMinutesHand.hTransform != null)
		{
			this.m_hMinutesHand.qCurrentRotation = Quaternion.Slerp(this.m_hMinutesHand.qCurrentRotation, Quaternion.Euler(0f, 0f, num4), fDeltaTime * 12f);
			this.m_hMinutesHand.hTransform.localRotation = this.m_hMinutesHand.qCurrentRotation;
		}
	}

	// Token: 0x06000E9D RID: 3741 RVA: 0x00072004 File Offset: 0x00070204
	public override bool IsPuzzleViewFinished(out Interact hInteract)
	{
		if (this.m_bPreSolveInProgress)
		{
			hInteract = null;
			if (this.m_bFailed && this.m_hReactHandler.GetTimeSinceReactsFinished() > this.failedDelay)
			{
				hInteract = this.preSolvedInteract;
			}
			return hInteract != null;
		}
		return base.IsPuzzleViewFinished(out hInteract);
	}

	// Token: 0x06000E9E RID: 3742 RVA: 0x00072044 File Offset: 0x00070244
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		if (this.m_bSolvedSpinInProgress)
		{
			this.m_fTimeSinceSolvedSpin += fDeltaTime;
			this.m_fTimeSinceSolvedSpinSound += fDeltaTime;
			float num = this.solvedSpinCurve.Evaluate(Mathf.Clamp01(this.m_fTimeSinceSolvedSpin / this.solvedSpinDuration));
			int num2 = (int)((float)(720 - this.m_nCurrentTimeTick + this.solutionHours % 12 * 60 + this.solutionMinutes) * num);
			int nCurrentRotationTick = this.m_nCurrentRotationTick;
			this.m_nCurrentRotationTick = this.m_nCurrentTimeTick + num2;
			if (Mathf.Abs(this.m_nCurrentRotationTick - nCurrentRotationTick) > 0 && this.m_fTimeSinceSolvedSpinSound > 0.04f)
			{
				this.m_fTimeSinceSolvedSpinSound = 0f;
				this.handTickSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
			}
			if (this.m_fTimeSinceSolvedSpin > this.solvedSpinDuration)
			{
				this.m_bSolved = true;
				this.m_bFailed = !this.m_bSolved;
				this.m_bSolvedSpinInProgress = false;
				this.m_nCurrentTimeTick = this.solutionHours % 12 * 60 + this.solutionMinutes;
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
		else
		{
			this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		}
		this.UpdateHandRotation(fDeltaTime);
		if (!this.m_bSolvedSpinInProgress && this.m_hReactHandler.UpdateEvents(fDeltaTime) && ((!this.m_bSolved && !this.m_bFailed && this.m_hConfirmButton.bIsPushed) || SGFW.IsDebugSolveRequested()))
		{
			this.m_bSolvedSpinInProgress = true;
			if (!SGFW.IsDebugSolveRequested())
			{
				if (this.m_bPuzzleCanBeSolved)
				{
					int num3 = this.m_nCurrentTimeTick + this.m_nRandomSolutionDiff;
					int num4 = this.m_nCurrentTimeTick - this.m_nRandomSolutionDiff;
					this.m_bSolvedSpinInProgress = num3 / 60 == this.solutionHours % 12 && num3 % 60 == this.solutionMinutes % 60;
					if (!this.m_bSolvedSpinInProgress)
					{
						this.m_bSolvedSpinInProgress = num4 / 60 == this.solutionHours % 12 && num4 % 60 == this.solutionMinutes % 60;
					}
				}
				else
				{
					this.m_bSolvedSpinInProgress = false;
					if (this.preSolvedInteract != null && !this.preSolvedInteract.HasBeenShown())
					{
						this.m_bPreSolveInProgress = this.m_nCurrentTimeTick / 60 == this.solutionHours % 12 && this.m_nCurrentTimeTick % 60 == this.solutionMinutes % 60;
					}
				}
			}
			if (this.m_bSolvedSpinInProgress)
			{
				this.SnapHandRotation(true);
				this.m_fTimeSinceSolvedSpin = 0f;
				this.m_fTimeSinceSolvedSpinSound = float.MaxValue;
				this.solvedSpinOnceSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
			}
			else
			{
				this.m_bSolved = false;
				this.m_bFailed = !this.m_bSolved;
			}
			base.OnSolutionAttempt();
			this.m_hPuzzleView.RequestSelection(null, false, false);
			this.m_hMinutesHand.hSelectableObject.SetHighlightValue(0f);
		}
	}

	// Token: 0x04001046 RID: 4166
	[HideInInspector]
	public int initialHours = 11;

	// Token: 0x04001047 RID: 4167
	[HideInInspector]
	public int initialMinutes = 7;

	// Token: 0x04001048 RID: 4168
	[HideInInspector]
	public int solutionHours = 12;

	// Token: 0x04001049 RID: 4169
	[HideInInspector]
	public int solutionMinutes = 15;

	// Token: 0x0400104A RID: 4170
	[HideInInspector]
	public int solutionRandomDiffMin = 2;

	// Token: 0x0400104B RID: 4171
	[HideInInspector]
	public int solutionRandomDiffMax = 59;

	// Token: 0x0400104C RID: 4172
	[HideInInspector]
	public Interact preSolvedInteract;

	// Token: 0x0400104D RID: 4173
	[HideInInspector]
	public GameObject hoursHand;

	// Token: 0x0400104E RID: 4174
	[HideInInspector]
	public GameObject minutesHand;

	// Token: 0x0400104F RID: 4175
	[HideInInspector]
	public SGScriptAudio handTickSound = new SGScriptAudio();

	// Token: 0x04001050 RID: 4176
	[HideInInspector]
	public GameObject confirmButton;

	// Token: 0x04001051 RID: 4177
	[HideInInspector]
	public ReactPreset confirmPushPreset;

	// Token: 0x04001052 RID: 4178
	[HideInInspector]
	public GameObject hoursHandInRoom01;

	// Token: 0x04001053 RID: 4179
	[HideInInspector]
	public GameObject minutesHandInRoom01;

	// Token: 0x04001054 RID: 4180
	[HideInInspector]
	public GameObject hoursHandInRoom02;

	// Token: 0x04001055 RID: 4181
	[HideInInspector]
	public GameObject minutesHandInRoom02;

	// Token: 0x04001056 RID: 4182
	[HideInInspector]
	public float solvedSpinDuration = 7f;

	// Token: 0x04001057 RID: 4183
	[HideInInspector]
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve solvedSpinCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04001058 RID: 4184
	[HideInInspector]
	public SGScriptAudio solvedSpinOnceSound = new SGScriptAudio();

	// Token: 0x04001059 RID: 4185
	private int m_nCurrentTimeTick;

	// Token: 0x0400105A RID: 4186
	private int m_nCurrentRotationTick;

	// Token: 0x0400105B RID: 4187
	private int m_nRandomSolutionDiff;

	// Token: 0x0400105C RID: 4188
	private string m_sRandomSolutionDiff = "0";

	// Token: 0x0400105D RID: 4189
	private bool m_bPuzzleCanBeSolved;

	// Token: 0x0400105E RID: 4190
	private PBoxClockLogic.ClockHand m_hHoursHand;

	// Token: 0x0400105F RID: 4191
	private PBoxClockLogic.ClockHand m_hMinutesHand;

	// Token: 0x04001060 RID: 4192
	private PBoxClockLogic.ConfirmButton m_hConfirmButton;

	// Token: 0x04001061 RID: 4193
	private float m_fTimeSinceSolvedSpin = float.MaxValue;

	// Token: 0x04001062 RID: 4194
	private float m_fTimeSinceSolvedSpinSound = float.MaxValue;

	// Token: 0x04001063 RID: 4195
	private bool m_bPreSolveInProgress;

	// Token: 0x04001064 RID: 4196
	private bool m_bSolvedSpinInProgress;

	// Token: 0x02000394 RID: 916
	protected class ClockHand
	{
		// Token: 0x0400278F RID: 10127
		public Quaternion qCurrentRotation = Quaternion.identity;

		// Token: 0x04002790 RID: 10128
		public Transform hTransform;

		// Token: 0x04002791 RID: 10129
		public GameObject hGameObject;

		// Token: 0x04002792 RID: 10130
		public SelectableObject hSelectableObject;
	}

	// Token: 0x02000395 RID: 917
	protected class ConfirmButton
	{
		// Token: 0x04002793 RID: 10131
		public bool bIsPushed;

		// Token: 0x04002794 RID: 10132
		public GameObject hGameObject;

		// Token: 0x04002795 RID: 10133
		public SelectableObject hSelectableObject;
	}

	// Token: 0x02000396 RID: 918
	public class CLOCKLOGICSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001E4E RID: 7758 RVA: 0x000EECBA File Offset: 0x000ECEBA
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.nCurrentTimeTick = hBinaryReader.ReadInt32();
			this.nRandomSolutionDiff = hBinaryReader.ReadInt32();
			this.bPuzzleCanBeSolved = hBinaryReader.ReadBoolean();
		}

		// Token: 0x06001E4F RID: 7759 RVA: 0x000EECE0 File Offset: 0x000ECEE0
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.nCurrentTimeTick);
			hBinaryWriter.Write(this.nRandomSolutionDiff);
			hBinaryWriter.Write(this.bPuzzleCanBeSolved);
		}

		// Token: 0x04002796 RID: 10134
		public int nCurrentTimeTick;

		// Token: 0x04002797 RID: 10135
		public int nRandomSolutionDiff;

		// Token: 0x04002798 RID: 10136
		public bool bPuzzleCanBeSolved;
	}
}
