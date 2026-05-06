using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x02000116 RID: 278
[RequireComponent(typeof(PuzzleView))]
public class CCTVLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000D1B RID: 3355 RVA: 0x0005DB88 File Offset: 0x0005BD88
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_vGridValues.x = (float)(this.gridSize / 2);
		this.m_vGridValues.y = (float)(this.gridSize / 2);
		this.m_hPanelButtons = new List<CCTVLogic.PanelButton>();
		hSelectableObjects = new List<SelectableObject>();
		for (int i = 0; i < this.panelButtons.Length; i++)
		{
			CCTVLogic.PanelButton panelButton = new CCTVLogic.PanelButton();
			panelButton.hGameObject = this.panelButtons[i];
			this.m_hPanelButtons.Add(panelButton);
		}
		this.m_hMiniViewScreen = base.GetComponentInChildren<MiniViewScreen>(true);
		if (this.m_hMiniViewScreen != null && this.m_hMiniViewScreen.miniViewType == MiniViewScreen.MiniViewType.SpecifiedCameraZone && this.m_hMiniViewScreen.specifiedCameraZone != null)
		{
			this.m_hRoomCameraModifier = this.m_hMiniViewScreen.specifiedCameraZone.GetComponentInChildren<RoomCameraModifier>();
		}
		this.UpdateModifierInfluence(0f, 0f, 0f, true);
	}

	// Token: 0x06000D1C RID: 3356 RVA: 0x0005DC88 File Offset: 0x0005BE88
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_fGridSolvedTimer = 0f;
		this.xAxisLoopSound.Stop(true, 0f, true);
		this.yAxisLoopSound.Stop(true, 0f, true);
		if (!bLoadState)
		{
			this.m_bHasBeenSolved = false;
			this.m_vGridValues.x = (float)(this.gridSize / 2);
			this.m_vGridValues.y = (float)(this.gridSize / 2);
		}
		this.UpdateModifierInfluence(0f, 0f, 0f, true);
	}

	// Token: 0x06000D1D RID: 3357 RVA: 0x0005DD14 File Offset: 0x0005BF14
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			CCTVLogic.CCTVLOGICSTATE cctvlogicstate = (CCTVLogic.CCTVLOGICSTATE)objectstate;
			this.m_vGridValues.x = cctvlogicstate.fGridValueX;
			this.m_vGridValues.y = cctvlogicstate.fGridValueY;
			this.m_bHasBeenSolved = cctvlogicstate.bHasBeenSolved;
			this.OnPuzzleViewReset(true);
		}
	}

	// Token: 0x06000D1E RID: 3358 RVA: 0x0005DD70 File Offset: 0x0005BF70
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
		CCTVLogic.CCTVLOGICSTATE cctvlogicstate = new CCTVLogic.CCTVLOGICSTATE();
		cctvlogicstate.fGridValueX = this.m_vGridValues.x;
		cctvlogicstate.fGridValueY = this.m_vGridValues.y;
		cctvlogicstate.bHasBeenSolved = this.m_bHasBeenSolved;
		hSaveData.hObjectStates.Add(this, cctvlogicstate);
	}

	// Token: 0x06000D1F RID: 3359 RVA: 0x0005DDC0 File Offset: 0x0005BFC0
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		if (this.xAxisLoopSound.CanPlay())
		{
			this.xAxisLoopSound.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
			this.xAxisLoopSound.PlayDedicated(0f, 0f);
			this.xAxisLoopSound.SetVolume(this.m_fLoopXVolume);
		}
		if (this.yAxisLoopSound.CanPlay())
		{
			this.yAxisLoopSound.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
			this.yAxisLoopSound.PlayDedicated(0f, 0f);
			this.yAxisLoopSound.SetVolume(this.m_fLoopYVolume);
		}
		this.UpdateButtonRotation(0f, true);
	}

	// Token: 0x06000D20 RID: 3360 RVA: 0x0005DE64 File Offset: 0x0005C064
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		this.xAxisLoopSound.Stop(true, 0f, false);
		this.yAxisLoopSound.Stop(true, 0f, false);
		this.UpdateModifierInfluence(0f, 0f, 0f, true);
	}

	// Token: 0x06000D21 RID: 3361 RVA: 0x0005DEB1 File Offset: 0x0005C0B1
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		this.m_bFailed = true;
		base.OnSolutionAttempt();
		return false;
	}

	// Token: 0x06000D22 RID: 3362 RVA: 0x0005DEC1 File Offset: 0x0005C0C1
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
	}

	// Token: 0x06000D23 RID: 3363 RVA: 0x0005DEC4 File Offset: 0x0005C0C4
	private void UpdateButtonRotation(float fDeltaTime, bool bSnap = false)
	{
		if (this.m_hPanelButtons[0].hGameObject != null)
		{
			Quaternion quaternion = this.m_hPanelButtons[0].hGameObject.transform.localRotation;
			Quaternion quaternion2 = Quaternion.Euler(0f, 0f, -180f + this.m_vGridValues.x / (float)this.gridSize * 360f);
			if (bSnap)
			{
				quaternion = quaternion2;
			}
			this.m_hPanelButtons[0].hGameObject.transform.localRotation = Quaternion.Slerp(quaternion, quaternion2, fDeltaTime * this.panelButtonRotationLerp);
		}
		if (this.m_hPanelButtons[1].hGameObject != null)
		{
			Quaternion quaternion3 = this.m_hPanelButtons[1].hGameObject.transform.localRotation;
			Quaternion quaternion4 = Quaternion.Euler(180f - this.m_vGridValues.y / (float)this.gridSize * 360f, 0f, 0f);
			if (bSnap)
			{
				quaternion3 = quaternion4;
			}
			this.m_hPanelButtons[1].hGameObject.transform.localRotation = Quaternion.Slerp(quaternion3, quaternion4, fDeltaTime * this.panelButtonRotationLerp);
		}
	}

	// Token: 0x06000D24 RID: 3364 RVA: 0x0005DFF8 File Offset: 0x0005C1F8
	private void UpdateModifierInfluence(float fDeltaTime, float fGridInputX, float fGridInputY, bool bSnapVolume = false)
	{
		if (this.m_hRoomCameraModifier != null)
		{
			float num = Mathf.Abs(this.m_vGridValues.x - (float)this.solutionX);
			float num2 = Mathf.Abs(this.m_vGridValues.y - (float)this.solutionY);
			if (num > (float)(this.gridSize / 2))
			{
				num = (float)this.gridSize - num;
			}
			if (num2 > (float)(this.gridSize / 2))
			{
				num2 = (float)this.gridSize - num2;
			}
			this.m_fCurrentInfluence = this.modifierInfluence.Evaluate((num + num2) / (float)this.gridSize);
			this.m_hRoomCameraModifier.SetPuzzleViewAmount(this.m_fCurrentInfluence);
			if (!bSnapVolume)
			{
				this.m_fLoopXVolume = Mathf.Lerp(this.m_fLoopXVolume, Mathf.Lerp(this.loopSoundVolumeMin, this.loopSoundVolumeMax, num / (float)this.gridSize * 2f), fDeltaTime * 12f);
				this.m_fLoopYVolume = Mathf.Lerp(this.m_fLoopYVolume, Mathf.Lerp(this.loopSoundVolumeMin, this.loopSoundVolumeMax, num2 / (float)this.gridSize * 2f), fDeltaTime * 12f);
				this.xAxisLoopSound.SetVolume(this.m_fLoopXVolume);
				this.yAxisLoopSound.SetVolume(this.m_fLoopYVolume);
				return;
			}
			this.m_fLoopXVolume = num / (float)this.gridSize * 2f;
			this.m_fLoopYVolume = num2 / (float)this.gridSize * 2f;
			if (this.loopSoundInRoom != null)
			{
				this.loopSoundInRoom.External_SetVolume(Mathf.Max(this.loopSoundInRoomVolumeMin, Mathf.Max(this.m_fLoopXVolume, this.m_fLoopYVolume)));
			}
		}
	}

	// Token: 0x06000D25 RID: 3365 RVA: 0x0005E19C File Offset: 0x0005C39C
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		float axis = SGFW.GameInput.GetAxis("HInput_MOVE", false);
		float axis2 = SGFW.GameInput.GetAxis("VInput_MOVE", false);
		if (Mathf.Abs(axis) > Mathf.Abs(axis2))
		{
			float num = axis * this.gridSpeed * fDeltaTime;
			this.m_vGridValues.x = this.m_vGridValues.x + num;
			if (this.m_vGridValues.x > (float)this.gridSize)
			{
				this.m_vGridValues.x = this.m_vGridValues.x - (float)this.gridSize;
			}
			else if (this.m_vGridValues.x < 0f)
			{
				this.m_vGridValues.x = this.m_vGridValues.x + (float)this.gridSize;
			}
			this.m_vGridTick.x = this.m_vGridTick.x + Mathf.Abs(num);
		}
		else
		{
			float num2 = axis2 * this.gridSpeed * fDeltaTime;
			this.m_vGridValues.y = this.m_vGridValues.y + num2;
			if (this.m_vGridValues.y > (float)this.gridSize)
			{
				this.m_vGridValues.y = this.m_vGridValues.y - (float)this.gridSize;
			}
			else if (this.m_vGridValues.y < 0f)
			{
				this.m_vGridValues.y = this.m_vGridValues.y + (float)this.gridSize;
			}
			this.m_vGridTick.y = this.m_vGridTick.y + Mathf.Abs(num2);
		}
		this.UpdateButtonRotation(fDeltaTime, false);
		this.UpdateModifierInfluence(fDeltaTime, axis, axis2, false);
		if (this.m_fCurrentInfluence > 0.04f)
		{
			this.m_fGridSolvedTimer = 0f;
		}
		else if (!this.m_bHasBeenSolved)
		{
			this.m_fGridSolvedTimer += fDeltaTime;
			if (this.m_fGridSolvedTimer > 0.2f)
			{
				this.m_bHasBeenSolved = true;
				if (this.rewardInteract != null)
				{
					FuzzyGameState.LoreleiState.l_hLoreleiInstance.QueuePendingInteract(this.rewardInteract);
					FuzzyGameState.LoreleiState.l_hLoreleiInstance.ProcessPendingInteractQueue();
				}
				this.m_hPuzzleView.OnSolved();
			}
		}
		this.m_fTimeSinceGridTick += fDeltaTime;
		if (this.m_vGridTick.x > 1.4f || this.m_vGridTick.y > 1.4f)
		{
			if (this.m_vGridTick.x > 1.4f)
			{
				this.m_vGridTick.x = this.m_vGridTick.x - 1.4f;
			}
			if (this.m_vGridTick.y > 1.4f)
			{
				this.m_vGridTick.y = this.m_vGridTick.y - 1.4f;
			}
			if (this.m_fTimeSinceGridTick > 0.04f)
			{
				this.m_fTimeSinceGridTick = 0f;
				this.panelButtonTickSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
			}
		}
	}

	// Token: 0x04000E39 RID: 3641
	[HideInInspector]
	public Interact rewardInteract;

	// Token: 0x04000E3A RID: 3642
	[HideInInspector]
	public int gridSize = 100;

	// Token: 0x04000E3B RID: 3643
	[HideInInspector]
	public float gridSpeed = 20f;

	// Token: 0x04000E3C RID: 3644
	[HideInInspector]
	public int solutionX = 50;

	// Token: 0x04000E3D RID: 3645
	[HideInInspector]
	public int solutionY = 50;

	// Token: 0x04000E3E RID: 3646
	[HideInInspector]
	public SGScriptAudio xAxisLoopSound = new SGScriptAudio();

	// Token: 0x04000E3F RID: 3647
	[HideInInspector]
	public SGScriptAudio yAxisLoopSound = new SGScriptAudio();

	// Token: 0x04000E40 RID: 3648
	[HideInInspector]
	public float loopSoundVolumeMin = 0.2f;

	// Token: 0x04000E41 RID: 3649
	[HideInInspector]
	public float loopSoundVolumeMax = 1f;

	// Token: 0x04000E42 RID: 3650
	[HideInInspector]
	public RoomAudio loopSoundInRoom;

	// Token: 0x04000E43 RID: 3651
	[HideInInspector]
	public float loopSoundInRoomVolumeMin = 0.1f;

	// Token: 0x04000E44 RID: 3652
	[HideInInspector]
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve modifierInfluence = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f, 1f, 1f),
		new Keyframe(1f, 1f, 1f, 1f)
	});

	// Token: 0x04000E45 RID: 3653
	[HideInInspector]
	public GameObject[] panelButtons = new GameObject[2];

	// Token: 0x04000E46 RID: 3654
	[HideInInspector]
	[SGClampFloat(1f, 60f)]
	public float panelButtonRotationLerp = 4f;

	// Token: 0x04000E47 RID: 3655
	[HideInInspector]
	public SGScriptAudio panelButtonTickSound = new SGScriptAudio();

	// Token: 0x04000E48 RID: 3656
	private List<CCTVLogic.PanelButton> m_hPanelButtons;

	// Token: 0x04000E49 RID: 3657
	private float m_fLoopXVolume;

	// Token: 0x04000E4A RID: 3658
	private float m_fLoopYVolume;

	// Token: 0x04000E4B RID: 3659
	private float m_fTimeSinceGridTick;

	// Token: 0x04000E4C RID: 3660
	private Vector2 m_vGridTick = Vector2.zero;

	// Token: 0x04000E4D RID: 3661
	private Vector2 m_vGridValues = Vector2.zero;

	// Token: 0x04000E4E RID: 3662
	private MiniViewScreen m_hMiniViewScreen;

	// Token: 0x04000E4F RID: 3663
	private float m_fCurrentInfluence;

	// Token: 0x04000E50 RID: 3664
	private RoomCameraModifier m_hRoomCameraModifier;

	// Token: 0x04000E51 RID: 3665
	private bool m_bHasBeenSolved;

	// Token: 0x04000E52 RID: 3666
	private float m_fGridSolvedTimer;

	// Token: 0x0200035A RID: 858
	protected class PanelButton
	{
		// Token: 0x040026B8 RID: 9912
		public GameObject hGameObject;
	}

	// Token: 0x0200035B RID: 859
	public class CCTVLOGICSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001DF8 RID: 7672 RVA: 0x000EE11C File Offset: 0x000EC31C
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.fGridValueX = hBinaryReader.ReadSingle();
			this.fGridValueY = hBinaryReader.ReadSingle();
			this.bHasBeenSolved = hBinaryReader.ReadBoolean();
		}

		// Token: 0x06001DF9 RID: 7673 RVA: 0x000EE142 File Offset: 0x000EC342
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.fGridValueX);
			hBinaryWriter.Write(this.fGridValueY);
			hBinaryWriter.Write(this.bHasBeenSolved);
		}

		// Token: 0x040026B9 RID: 9913
		public float fGridValueX;

		// Token: 0x040026BA RID: 9914
		public float fGridValueY;

		// Token: 0x040026BB RID: 9915
		public bool bHasBeenSolved;
	}
}
