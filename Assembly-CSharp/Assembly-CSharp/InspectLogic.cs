using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000123 RID: 291
[RequireComponent(typeof(PuzzleView))]
public class InspectLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000DE1 RID: 3553 RVA: 0x000686CC File Offset: 0x000668CC
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(0, 0);
		hSelectableObjects = new List<SelectableObject>();
		if (this.inspectHAxis != null)
		{
			this.m_hInspectHAxis = this.inspectHAxis.transform;
			this.m_qInitialRotationHAxis = this.m_hInspectHAxis.localRotation;
		}
		if (this.inspectVAxis != null)
		{
			this.m_hInspectVAxis = this.inspectVAxis.transform;
			this.m_qInitialRotationVAxis = this.m_hInspectVAxis.localRotation;
		}
	}

	// Token: 0x06000DE2 RID: 3554 RVA: 0x0006875E File Offset: 0x0006695E
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
	}

	// Token: 0x06000DE3 RID: 3555 RVA: 0x00068766 File Offset: 0x00066966
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
	}

	// Token: 0x06000DE4 RID: 3556 RVA: 0x00068768 File Offset: 0x00066968
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
	}

	// Token: 0x06000DE5 RID: 3557 RVA: 0x0006876C File Offset: 0x0006696C
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_bConfirmIsPushed = false;
		this.m_fTickSoundDelay = 0f;
		this.m_fHAxisCurrentSpeed = 0f;
		this.m_fHAxisCurrentTickAngle = 0f;
		this.m_fVAxisCurrentSpeed = 0f;
		this.m_fVAxisCurrentTickAngle = 0f;
		if (this.alwaysResetRotation)
		{
			this.m_hInspectHAxis.localRotation = this.m_qInitialRotationHAxis;
			this.m_hInspectVAxis.localRotation = this.m_qInitialRotationVAxis;
		}
	}

	// Token: 0x06000DE6 RID: 3558 RVA: 0x000687E7 File Offset: 0x000669E7
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
	}

	// Token: 0x06000DE7 RID: 3559 RVA: 0x000687EF File Offset: 0x000669EF
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || this.m_bConfirmIsPushed)
		{
			return false;
		}
		this.m_bConfirmIsPushed = true;
		return true;
	}

	// Token: 0x06000DE8 RID: 3560 RVA: 0x00068813 File Offset: 0x00066A13
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
	}

	// Token: 0x06000DE9 RID: 3561 RVA: 0x00068815 File Offset: 0x00066A15
	public override bool IsPuzzleViewFinished(out Interact hInteract)
	{
		if (this.m_bConfirmIsPushed)
		{
			hInteract = this.exitInteract;
			return true;
		}
		hInteract = null;
		return false;
	}

	// Token: 0x06000DEA RID: 3562 RVA: 0x00068830 File Offset: 0x00066A30
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		if (this.m_hPuzzleView.GetTimeSinceActivate() < 0.3f)
		{
			return;
		}
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		float x = FuzzyGameState.LoreleiState.l_hLoreleiInput.m_hMove.m_vInput.x;
		float y = FuzzyGameState.LoreleiState.l_hLoreleiInput.m_hMove.m_vInput.y;
		this.m_fTickSoundDelay -= fDeltaTime;
		if (this.m_hInspectHAxis != null)
		{
			this.m_fHAxisCurrentSpeed = Mathf.Lerp(this.m_fHAxisCurrentSpeed, this.rotateSpeedHAxis * x, fDeltaTime * this.rotateLerpHAxis);
			float num = this.m_fHAxisCurrentSpeed * fDeltaTime;
			this.m_hInspectHAxis.Rotate(Vector3.up, num);
			if (Mathf.Abs(this.m_fHAxisCurrentSpeed) < 0.01f)
			{
				this.m_fHAxisCurrentTickAngle = 0f;
			}
			else
			{
				this.m_fHAxisCurrentTickAngle -= Mathf.Abs(num);
				if (this.m_fHAxisCurrentTickAngle < 0f)
				{
					this.m_fHAxisCurrentTickAngle = this.tickRandomAngle.GetRandom();
					if (this.m_fTickSoundDelay < 0f)
					{
						this.m_fTickSoundDelay = interactShared.puzzleViewTimeBetweenSelectSounds.GetRandom();
						interactShared.puzzleViewSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
					}
				}
			}
		}
		if (this.m_hInspectVAxis != null)
		{
			this.m_fVAxisCurrentSpeed = Mathf.Lerp(this.m_fVAxisCurrentSpeed, this.rotateSpeedVAxis * y, fDeltaTime * this.rotateLerpVAxis);
			float num2 = this.m_fVAxisCurrentSpeed * fDeltaTime;
			this.m_hInspectVAxis.Rotate(SGFW.GameLogic.LevelLogic.GetLevelCameraInst().GetTransform().right, num2);
			if (Mathf.Abs(this.m_fVAxisCurrentSpeed) < 0.01f)
			{
				this.m_fVAxisCurrentTickAngle = 0f;
				return;
			}
			this.m_fVAxisCurrentTickAngle -= Mathf.Abs(num2);
			if (this.m_fVAxisCurrentTickAngle < 0f)
			{
				this.m_fVAxisCurrentTickAngle = this.tickRandomAngle.GetRandom();
				if (this.m_fTickSoundDelay < 0f)
				{
					this.m_fTickSoundDelay = interactShared.puzzleViewTimeBetweenSelectSounds.GetRandom();
					interactShared.puzzleViewSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
				}
			}
		}
	}

	// Token: 0x04000F55 RID: 3925
	[HideInInspector]
	public bool alwaysResetRotation = true;

	// Token: 0x04000F56 RID: 3926
	[HideInInspector]
	public Interact exitInteract;

	// Token: 0x04000F57 RID: 3927
	[HideInInspector]
	public SGRandomMinMax tickRandomAngle = new SGRandomMinMax(8f, 12f);

	// Token: 0x04000F58 RID: 3928
	[HideInInspector]
	public GameObject inspectHAxis;

	// Token: 0x04000F59 RID: 3929
	[HideInInspector]
	public float rotateSpeedHAxis = 10f;

	// Token: 0x04000F5A RID: 3930
	[HideInInspector]
	[SGClampFloat(1f, 60f)]
	public float rotateLerpHAxis = 8f;

	// Token: 0x04000F5B RID: 3931
	[HideInInspector]
	public GameObject inspectVAxis;

	// Token: 0x04000F5C RID: 3932
	[HideInInspector]
	public float rotateSpeedVAxis = 10f;

	// Token: 0x04000F5D RID: 3933
	[HideInInspector]
	[SGClampFloat(1f, 60f)]
	public float rotateLerpVAxis = 8f;

	// Token: 0x04000F5E RID: 3934
	private Transform m_hInspectHAxis;

	// Token: 0x04000F5F RID: 3935
	private float m_fHAxisCurrentSpeed;

	// Token: 0x04000F60 RID: 3936
	private float m_fHAxisCurrentTickAngle;

	// Token: 0x04000F61 RID: 3937
	private Quaternion m_qInitialRotationHAxis = Quaternion.identity;

	// Token: 0x04000F62 RID: 3938
	private Transform m_hInspectVAxis;

	// Token: 0x04000F63 RID: 3939
	private float m_fVAxisCurrentSpeed;

	// Token: 0x04000F64 RID: 3940
	private float m_fVAxisCurrentTickAngle;

	// Token: 0x04000F65 RID: 3941
	private Quaternion m_qInitialRotationVAxis = Quaternion.identity;

	// Token: 0x04000F66 RID: 3942
	private bool m_bConfirmIsPushed;

	// Token: 0x04000F67 RID: 3943
	private float m_fTickSoundDelay;
}
