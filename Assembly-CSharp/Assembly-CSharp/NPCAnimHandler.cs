using System;
using UnityEngine;

// Token: 0x02000014 RID: 20
public class NPCAnimHandler : MonoBehaviour
{
	// Token: 0x060000A3 RID: 163 RVA: 0x000042EC File Offset: 0x000024EC
	private void Awake()
	{
		if (this.leftFoot != null)
		{
			this.m_hLeftFoot = new NPCAnimHandler.FootDesc();
			this.m_hLeftFoot.hTransform = this.leftFoot.transform;
		}
		else
		{
			Debug.LogError("Missing foot reference in " + base.gameObject.name, base.gameObject);
		}
		if (this.rightFoot != null)
		{
			this.m_hRightFoot = new NPCAnimHandler.FootDesc();
			this.m_hRightFoot.hTransform = this.rightFoot.transform;
			return;
		}
		if (this.leftFoot != null)
		{
			Debug.LogError("Missing foot reference in " + base.gameObject.name, base.gameObject);
		}
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x000043A8 File Offset: 0x000025A8
	private RoomParent GetCurrentRoom()
	{
		if (this.m_bUseLoreleiRoom)
		{
			return FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom;
		}
		if (this.m_hRoomParent == null)
		{
			this.m_hRoomParent = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<RoomParent>(base.transform);
		}
		if (this.m_hRoomParent == null)
		{
			this.m_bUseLoreleiRoom = true;
		}
		if (!this.m_bUseLoreleiRoom)
		{
			return this.m_hRoomParent;
		}
		return FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom;
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x0000440C File Offset: 0x0000260C
	private bool GetNextStepSound(NPCAnimHandler.FootDesc hFootDesc, out SGAudioSettings.StepSoundProfile nStepProfile, out SGScriptAudio hStepSound)
	{
		if (this.GetCurrentRoom() != null)
		{
			nStepProfile = FuzzyLogic.GetStepSoundProfile(this.GetCurrentRoom(), hFootDesc.hTransform.position + Vector3.up * 0.01f);
			hStepSound = this.stepSoundConfig.GetStepSound(nStepProfile);
			if (hStepSound == null || !hStepSound.CanPlay())
			{
				hStepSound = this.fallbackStepSound;
			}
			return true;
		}
		hStepSound = null;
		nStepProfile = SGAudioSettings.StepSoundProfile.ROOMPARENT;
		return false;
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x00004480 File Offset: 0x00002680
	public void LeftStep()
	{
		if (this.m_hLeftFoot == null || Time.time - this.m_fLastStepTimeStamp < this.minTimeBetweenSteps)
		{
			return;
		}
		this.m_bLeftStepPending = true;
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x000044A6 File Offset: 0x000026A6
	public void RightStep()
	{
		if (this.m_hRightFoot == null || Time.time - this.m_fLastStepTimeStamp < this.minTimeBetweenSteps)
		{
			return;
		}
		this.m_bRightStepPending = true;
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x000044CC File Offset: 0x000026CC
	public bool ProcessQueue(float fVolumeScaler)
	{
		bool flag = false;
		if (this.m_bLeftStepPending || this.m_bRightStepPending)
		{
			NPCAnimHandler.FootDesc footDesc = (this.m_bLeftStepPending ? this.m_hLeftFoot : this.m_hRightFoot);
			SGAudioSettings.StepSoundProfile stepSoundProfile;
			SGScriptAudio sgscriptAudio;
			if (this.GetNextStepSound(footDesc, out stepSoundProfile, out sgscriptAudio))
			{
				bool flag2 = fVolumeScaler > 0f;
				if (stepSoundProfile - SGAudioSettings.StepSoundProfile.PIXEL <= 1 || stepSoundProfile - SGAudioSettings.StepSoundProfile.PIXELMAZE <= 1)
				{
					if (fVolumeScaler <= 0.1f)
					{
						flag2 = false;
					}
					else
					{
						fVolumeScaler = 1f;
					}
				}
				if (flag2)
				{
					float num = fVolumeScaler;
					sgscriptAudio.PlayOnce(SGGameAudio.CHANNEL.ID.SFX, new Vector3?(footDesc.hTransform.position), 0f, num, this.stepSoundFalloff, 0f, this.stepSoundFalloffMaxDistance);
					flag = true;
				}
				footDesc.nLastStepProfile = stepSoundProfile;
			}
			this.m_bLeftStepPending = false;
			this.m_bRightStepPending = false;
			this.m_fLastStepTimeStamp = Time.time;
		}
		return flag;
	}

	// Token: 0x0400007F RID: 127
	public GameObject leftFoot;

	// Token: 0x04000080 RID: 128
	public GameObject rightFoot;

	// Token: 0x04000081 RID: 129
	public SGScriptAudio fallbackStepSound = new SGScriptAudio();

	// Token: 0x04000082 RID: 130
	public StepSoundConfig stepSoundConfig = new StepSoundConfig();

	// Token: 0x04000083 RID: 131
	public float minTimeBetweenSteps = 0.2f;

	// Token: 0x04000084 RID: 132
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve stepSoundVolume = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04000085 RID: 133
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve stepSoundFalloff = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 1f),
		new Keyframe(1f, 0f)
	});

	// Token: 0x04000086 RID: 134
	public float stepSoundFalloffMaxDistance = 30f;

	// Token: 0x04000087 RID: 135
	private float m_fLastStepTimeStamp;

	// Token: 0x04000088 RID: 136
	private NPCAnimHandler.FootDesc m_hLeftFoot;

	// Token: 0x04000089 RID: 137
	private NPCAnimHandler.FootDesc m_hRightFoot;

	// Token: 0x0400008A RID: 138
	private bool m_bLeftStepPending;

	// Token: 0x0400008B RID: 139
	private bool m_bRightStepPending;

	// Token: 0x0400008C RID: 140
	private bool m_bUseLoreleiRoom;

	// Token: 0x0400008D RID: 141
	private RoomParent m_hRoomParent;

	// Token: 0x020001D6 RID: 470
	private class FootDesc
	{
		// Token: 0x04001F11 RID: 7953
		public Transform hTransform;

		// Token: 0x04001F12 RID: 7954
		public SGAudioSettings.StepSoundProfile nLastStepProfile = SGAudioSettings.StepSoundProfile.ROOMPARENT;
	}
}
