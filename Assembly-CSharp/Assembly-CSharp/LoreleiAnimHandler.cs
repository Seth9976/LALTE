using System;
using UnityEngine;

// Token: 0x02000010 RID: 16
public class LoreleiAnimHandler : MonoBehaviour
{
	// Token: 0x0600006E RID: 110 RVA: 0x000038FC File Offset: 0x00001AFC
	private void Awake()
	{
		if (this.leftFoot != null)
		{
			this.m_hLeftFoot = new LoreleiAnimHandler.FootDesc();
			this.m_hLeftFoot.hTransform = this.leftFoot.transform;
		}
		if (this.rightFoot != null)
		{
			this.m_hRightFoot = new LoreleiAnimHandler.FootDesc();
			this.m_hRightFoot.hTransform = this.rightFoot.transform;
		}
	}

	// Token: 0x0600006F RID: 111 RVA: 0x00003968 File Offset: 0x00001B68
	private bool GetNextStepSound(LoreleiAnimHandler.FootDesc hFootDesc, out SGAudioSettings.StepSoundProfile nStepProfile, out SGScriptAudio hStepSound)
	{
		SGAudioSettings audioSettings = LevelConfig.Active.audioSettings;
		if (FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom != null)
		{
			nStepProfile = FuzzyLogic.GetStepSoundProfile(FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom, hFootDesc.hTransform.position + Vector3.up * 0.01f);
			hStepSound = audioSettings.stepSoundConfig.GetStepSound(nStepProfile);
			return hStepSound != null;
		}
		hStepSound = null;
		nStepProfile = SGAudioSettings.StepSoundProfile.ROOMPARENT;
		return false;
	}

	// Token: 0x06000070 RID: 112 RVA: 0x000039CF File Offset: 0x00001BCF
	public void LeftStep()
	{
		if (this.m_hLeftFoot == null || Time.time - this.m_fLastStepTimeStamp < LevelConfig.Active.audioSettings.minTimeBetweenSteps)
		{
			return;
		}
		this.m_bLeftStepPending = true;
	}

	// Token: 0x06000071 RID: 113 RVA: 0x000039F9 File Offset: 0x00001BF9
	public void RightStep()
	{
		if (this.m_hRightFoot == null || Time.time - this.m_fLastStepTimeStamp < LevelConfig.Active.audioSettings.minTimeBetweenSteps)
		{
			return;
		}
		this.m_bRightStepPending = true;
	}

	// Token: 0x06000072 RID: 114 RVA: 0x00003A23 File Offset: 0x00001C23
	public void Clothes()
	{
		if (!Application.isPlaying || Time.time - this.m_fLastClothTimeStamp < LevelConfig.Active.audioSettings.minTimeBetweenClothSound)
		{
			return;
		}
		this.m_bClothSoundPending = true;
	}

	// Token: 0x06000073 RID: 115 RVA: 0x00003A4C File Offset: 0x00001C4C
	public void Issue_BindPose_End()
	{
		if (ConsoleLogic.IsInitiated)
		{
			ConsoleLogic.Instance.OnAnimTrigger(ConsoleLogic.ConsoleIssueAnimTrigger.LoreleiBindPoseEnd);
		}
	}

	// Token: 0x06000074 RID: 116 RVA: 0x00003A60 File Offset: 0x00001C60
	public void Issue_Corrupt_Loop()
	{
		if (ConsoleLogic.IsInitiated)
		{
			ConsoleLogic.Instance.OnAnimTrigger(ConsoleLogic.ConsoleIssueAnimTrigger.RenateCorruptLoop);
		}
	}

	// Token: 0x06000075 RID: 117 RVA: 0x00003A74 File Offset: 0x00001C74
	public void Issue_Walk_Loop()
	{
		if (ConsoleLogic.IsInitiated)
		{
			ConsoleLogic.Instance.OnAnimTrigger(ConsoleLogic.ConsoleIssueAnimTrigger.LoreleiCorruptLoop);
		}
	}

	// Token: 0x06000076 RID: 118 RVA: 0x00003A88 File Offset: 0x00001C88
	public bool ProcessQueue(float fVolumeScaler, bool bIsFirstPerson, LaserAim.FirstPersonMode nFirstPersonMode = LaserAim.FirstPersonMode.LookAround)
	{
		SGAudioSettings audioSettings = LevelConfig.Active.audioSettings;
		bool flag = false;
		if (this.m_bLeftStepPending || this.m_bRightStepPending)
		{
			LoreleiAnimHandler.FootDesc footDesc = (this.m_bLeftStepPending ? this.m_hLeftFoot : this.m_hRightFoot);
			SGAudioSettings.StepSoundProfile stepSoundProfile;
			SGScriptAudio sgscriptAudio;
			if (this.GetNextStepSound(footDesc, out stepSoundProfile, out sgscriptAudio))
			{
				bool flag2 = true;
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
					if (bIsFirstPerson)
					{
						num *= audioSettings.stepSoundVolumeMultiplierFirstPerson;
					}
					sgscriptAudio.PlayOnce(SGGameAudio.CHANNEL.ID.SFX, new Vector3?(footDesc.hTransform.position), 0f, num, audioSettings.stepSoundFalloff, 0f, audioSettings.stepSoundFalloffMaxDistance);
					flag = true;
				}
				this.m_bSilentSteps = !flag2;
				footDesc.nLastStepProfile = stepSoundProfile;
			}
			else
			{
				this.m_bSilentSteps = true;
			}
			this.m_bLeftStepPending = false;
			this.m_bRightStepPending = false;
			this.m_fLastStepTimeStamp = Time.time;
		}
		if (this.m_bClothSoundPending)
		{
			if (!this.m_bSilentSteps && this.m_hLeftFoot.PlayClothSounds() && this.m_hRightFoot.PlayClothSounds())
			{
				SGScriptAudio sgscriptAudio2 = audioSettings.clothDefaultSounds;
				if (bIsFirstPerson)
				{
					sgscriptAudio2 = audioSettings.clothFirstPersonSounds;
				}
				else if (this.m_hLeftFoot.nLastStepProfile == SGAudioSettings.StepSoundProfile.OBSERVATION || this.m_hRightFoot.nLastStepProfile == SGAudioSettings.StepSoundProfile.OBSERVATION)
				{
					sgscriptAudio2 = audioSettings.clothObservationSounds;
				}
				if (sgscriptAudio2 != null && sgscriptAudio2.CanPlay())
				{
					sgscriptAudio2.PlayOnce(SGGameAudio.CHANNEL.ID.SFX, new Vector3?(FuzzyGameState.LoreleiState.l_vPosition), 0f, fVolumeScaler, null, 0f, 0f);
				}
			}
			this.m_bClothSoundPending = false;
			this.m_fLastClothTimeStamp = Time.time;
		}
		return flag;
	}

	// Token: 0x04000062 RID: 98
	public GameObject leftFoot;

	// Token: 0x04000063 RID: 99
	public GameObject rightFoot;

	// Token: 0x04000064 RID: 100
	private float m_fLastStepTimeStamp;

	// Token: 0x04000065 RID: 101
	private float m_fLastClothTimeStamp;

	// Token: 0x04000066 RID: 102
	private LoreleiAnimHandler.FootDesc m_hLeftFoot;

	// Token: 0x04000067 RID: 103
	private LoreleiAnimHandler.FootDesc m_hRightFoot;

	// Token: 0x04000068 RID: 104
	private bool m_bSilentSteps;

	// Token: 0x04000069 RID: 105
	private bool m_bLeftStepPending;

	// Token: 0x0400006A RID: 106
	private bool m_bRightStepPending;

	// Token: 0x0400006B RID: 107
	private bool m_bClothSoundPending;

	// Token: 0x020001D0 RID: 464
	private class FootDesc
	{
		// Token: 0x06001A28 RID: 6696 RVA: 0x000DE230 File Offset: 0x000DC430
		public bool PlayClothSounds()
		{
			SGAudioSettings.StepSoundProfile stepSoundProfile = this.nLastStepProfile;
			return stepSoundProfile - SGAudioSettings.StepSoundProfile.PIXEL > 1 && stepSoundProfile - SGAudioSettings.StepSoundProfile.PIXELMAZE > 1;
		}

		// Token: 0x04001EF3 RID: 7923
		public Transform hTransform;

		// Token: 0x04001EF4 RID: 7924
		public SGAudioSettings.StepSoundProfile nLastStepProfile = SGAudioSettings.StepSoundProfile.ROOMPARENT;
	}
}
