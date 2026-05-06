using System;
using UnityEngine;

// Token: 0x02000011 RID: 17
public class LoreleiBodyFunctions
{
	// Token: 0x06000078 RID: 120 RVA: 0x00003C2D File Offset: 0x00001E2D
	public void Init(Lorelei hOwner)
	{
		this.m_hBodyOwner = hOwner;
		this.m_hConfig = (ContemplateLogic.IsInitiated ? ContemplateLogic.Instance.config.statusBodyFunctions : new ContemplateConfig.BodyFunctionConfig());
		this.OnReset();
	}

	// Token: 0x06000079 RID: 121 RVA: 0x00003C5F File Offset: 0x00001E5F
	public void OnReset()
	{
		this.m_fBladderLevel = 0f;
		this.m_fTimeSinceRudiInteraction = float.MaxValue;
	}

	// Token: 0x0600007A RID: 122 RVA: 0x00003C77 File Offset: 0x00001E77
	public void LoadState(Lorelei.LORELEISAVESTATE hLoadState)
	{
		this.m_fBladderLevel = hLoadState.fBladderLevel;
		this.m_fTimeSinceRudiInteraction = hLoadState.fTimeSinceRudiInteraction;
	}

	// Token: 0x0600007B RID: 123 RVA: 0x00003C91 File Offset: 0x00001E91
	public void SaveState(Lorelei.LORELEISAVESTATE hSaveState)
	{
		hSaveState.fBladderLevel = this.m_fBladderLevel;
		hSaveState.fTimeSinceRudiInteraction = this.m_fTimeSinceRudiInteraction;
	}

	// Token: 0x0600007C RID: 124 RVA: 0x00003CAB File Offset: 0x00001EAB
	public float GetBodyTempLevel()
	{
		return this.m_fBodyTempLevel;
	}

	// Token: 0x0600007D RID: 125 RVA: 0x00003CB3 File Offset: 0x00001EB3
	public float GetStressLevel()
	{
		return this.m_fStressLevel;
	}

	// Token: 0x0600007E RID: 126 RVA: 0x00003CBB File Offset: 0x00001EBB
	public float GetBladderLevel()
	{
		return this.m_fBladderLevel;
	}

	// Token: 0x0600007F RID: 127 RVA: 0x00003CC4 File Offset: 0x00001EC4
	public float GetCaffeineLevel()
	{
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		return Mathf.Clamp01((float)this.m_hBodyOwner.GetCurrentRunningQuota() / (float)loreleiSettings.runningStepsPerCoffee);
	}

	// Token: 0x06000080 RID: 128 RVA: 0x00003CF0 File Offset: 0x00001EF0
	public void RecalculateLevels()
	{
		this.m_fBodyTempLevel = this.m_hConfig.bodyTempNormalLevel;
		RoomParent currentRoom = this.m_hBodyOwner.GetCurrentRoom();
		if (currentRoom != null)
		{
			RoomParent.RoomClimate roomClimate = currentRoom.roomClimate;
			if (roomClimate != RoomParent.RoomClimate.Indoors)
			{
				if (roomClimate == RoomParent.RoomClimate.Outdoors)
				{
					if (!this.m_hBodyOwner.IsWearingJacket())
					{
						this.m_fBodyTempLevel = this.m_hConfig.bodyTempMinByClimate;
					}
				}
			}
			else if (this.m_hBodyOwner.IsWearingJacket())
			{
				this.m_fBodyTempLevel = this.m_hConfig.bodyTempMaxByClimate;
			}
		}
		if (this.m_hBodyOwner.IsRunning())
		{
			this.m_fBodyTempLevel += this.m_hConfig.bodyTempRunningIncrement;
		}
		this.m_fBodyTempLevel = Mathf.Clamp01(this.m_fBodyTempLevel);
		this.m_fStressLevel = this.m_hConfig.stressNormalLevel;
		if (this.m_hBodyOwner.IsLaserEyesActivated())
		{
			this.m_fStressLevel += this.m_hConfig.stressLaserEyesIncrement;
		}
		float num;
		if (MazeManLogic.IsInitiated && MazeManLogic.Instance.IsMazeManNearby(out num))
		{
			this.m_fStressLevel += this.m_hConfig.stressMazemanIncrement;
		}
		float num2 = this.m_hConfig.rudiDecreaseStressCurve.Evaluate(Mathf.Clamp01(this.m_fTimeSinceRudiInteraction / Mathf.Max(Mathf.Epsilon, this.m_hConfig.rudiDecreaseStressDuration)));
		this.m_fStressLevel += num2;
		this.m_fStressLevel = Mathf.Clamp01(this.m_fStressLevel);
	}

	// Token: 0x06000081 RID: 129 RVA: 0x00003E5B File Offset: 0x0000205B
	public void OnDrinkCoffee()
	{
		this.m_fBladderLevel += this.m_hConfig.bladderIncrementPerCoffee;
		this.m_fBladderLevel = Mathf.Clamp01(this.m_fBladderLevel);
	}

	// Token: 0x06000082 RID: 130 RVA: 0x00003E86 File Offset: 0x00002086
	public void OnTolietRelief()
	{
		this.m_fBladderLevel = 0f;
	}

	// Token: 0x06000083 RID: 131 RVA: 0x00003E93 File Offset: 0x00002093
	public void OnRudiInteract()
	{
		this.m_fTimeSinceRudiInteraction = 0f;
	}

	// Token: 0x06000084 RID: 132 RVA: 0x00003EA0 File Offset: 0x000020A0
	public void OnUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceRudiInteraction += fDeltaTime;
	}

	// Token: 0x0400006C RID: 108
	private float m_fStressLevel;

	// Token: 0x0400006D RID: 109
	private float m_fBladderLevel;

	// Token: 0x0400006E RID: 110
	private float m_fBodyTempLevel;

	// Token: 0x0400006F RID: 111
	private float m_fTimeSinceRudiInteraction = float.MaxValue;

	// Token: 0x04000070 RID: 112
	private Lorelei m_hBodyOwner;

	// Token: 0x04000071 RID: 113
	private ContemplateConfig.BodyFunctionConfig m_hConfig;
}
