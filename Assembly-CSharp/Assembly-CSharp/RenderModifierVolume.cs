using System;

// Token: 0x0200014D RID: 333
public class RenderModifierVolume : RoomModifiersBase
{
	// Token: 0x0600103A RID: 4154 RVA: 0x00084E4C File Offset: 0x0008304C
	public bool IsActive()
	{
		return this.m_bIsActive;
	}

	// Token: 0x0600103B RID: 4155 RVA: 0x00084E54 File Offset: 0x00083054
	public void OnUpdate(float fDeltaTime)
	{
		if (this.m_bIsActive)
		{
			this.m_fTimeInZone += fDeltaTime;
			if (this.useTimeInVolume && this.m_fTimeInZone > this.timeInZoneDuration)
			{
				this.m_bIsActive = false;
				if (this.onLeaveTransition != null)
				{
					SGFW.GameLogic.LevelLogic.SetGameViewTransition(this.onLeaveTransition, FuzzyTransition.TransitionType.Generic, 0f);
				}
			}
		}
	}

	// Token: 0x0600103C RID: 4156 RVA: 0x00084EC0 File Offset: 0x000830C0
	public void OnEnterVolume(bool bSnapIn)
	{
		this.m_bIsActive = true;
		this.m_fTimeInZone = 0f;
		if (!bSnapIn && this.onEnterTransition != null)
		{
			SGFW.GameLogic.LevelLogic.SetGameViewTransition(this.onEnterTransition, FuzzyTransition.TransitionType.Generic, 0f);
		}
	}

	// Token: 0x0600103D RID: 4157 RVA: 0x00084F0C File Offset: 0x0008310C
	public void OnLeaveVolume(bool bSnapOut)
	{
		if (this.m_bIsActive)
		{
			this.m_bIsActive = false;
			if (!bSnapOut && this.onLeaveTransition != null)
			{
				SGFW.GameLogic.LevelLogic.SetGameViewTransition(this.onLeaveTransition, FuzzyTransition.TransitionType.Generic, 0f);
			}
		}
	}

	// Token: 0x0600103E RID: 4158 RVA: 0x00084F4A File Offset: 0x0008314A
	public void OnDisable()
	{
		this.m_bIsActive = false;
	}

	// Token: 0x04001294 RID: 4756
	public TransitionSettings onEnterTransition;

	// Token: 0x04001295 RID: 4757
	public TransitionSettings onLeaveTransition;

	// Token: 0x04001296 RID: 4758
	public FogSettings renderSettingsOverride;

	// Token: 0x04001297 RID: 4759
	public GlobalShaderParams.ShaderParamsOverride shaderParamsOverride = new GlobalShaderParams.ShaderParamsOverride();

	// Token: 0x04001298 RID: 4760
	public bool useTimeInVolume;

	// Token: 0x04001299 RID: 4761
	public bool mainViewModifier = true;

	// Token: 0x0400129A RID: 4762
	public bool miniViewModifier;

	// Token: 0x0400129B RID: 4763
	private float m_fTimeInZone;

	// Token: 0x0400129C RID: 4764
	private bool m_bIsActive = true;
}
