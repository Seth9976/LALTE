using System;

// Token: 0x02000082 RID: 130
public class FuzzyTransition : TransitionSettings.RunningInstance
{
	// Token: 0x0600060F RID: 1551 RVA: 0x00028348 File Offset: 0x00026548
	public FuzzyTransition(FuzzyTransition.Target nTarget)
	{
		this.m_nTransitionTarget = nTarget;
	}

	// Token: 0x06000610 RID: 1552 RVA: 0x0002835E File Offset: 0x0002655E
	public FuzzyTransition.Target GetTarget()
	{
		return this.m_nTransitionTarget;
	}

	// Token: 0x06000611 RID: 1553 RVA: 0x00028368 File Offset: 0x00026568
	public void ConnectFuzzyLogicCallbacks(FuzzyLogic hFuzzyLogic)
	{
		this.OnBegin = (Action<TransitionSettings.RunningInstance>)Delegate.Combine(this.OnBegin, new Action<TransitionSettings.RunningInstance>(hFuzzyLogic.OnTransitionBegin));
		this.OnDelayedTrigger = (Action<TransitionSettings.RunningInstance>)Delegate.Combine(this.OnDelayedTrigger, new Action<TransitionSettings.RunningInstance>(hFuzzyLogic.OnTransitionDelayedTrigger));
		this.OnFinished = (Action<TransitionSettings.RunningInstance>)Delegate.Combine(this.OnFinished, new Action<TransitionSettings.RunningInstance>(hFuzzyLogic.OnTransitionFinished));
	}

	// Token: 0x04000749 RID: 1865
	public FuzzyTransition.TransitionType m_nTransitionType = FuzzyTransition.TransitionType.Unknown;

	// Token: 0x0400074A RID: 1866
	private FuzzyTransition.Target m_nTransitionTarget;

	// Token: 0x0200027E RID: 638
	public enum TransitionType
	{
		// Token: 0x0400226A RID: 8810
		Unknown = -1,
		// Token: 0x0400226B RID: 8811
		Generic,
		// Token: 0x0400226C RID: 8812
		Respawn,
		// Token: 0x0400226D RID: 8813
		Interact,
		// Token: 0x0400226E RID: 8814
		CameraZone,
		// Token: 0x0400226F RID: 8815
		OnRoomEnter,
		// Token: 0x04002270 RID: 8816
		CutsceneTrigger,
		// Token: 0x04002271 RID: 8817
		Contemplate,
		// Token: 0x04002272 RID: 8818
		Menu
	}

	// Token: 0x0200027F RID: 639
	public enum Target
	{
		// Token: 0x04002274 RID: 8820
		GameView,
		// Token: 0x04002275 RID: 8821
		MiniView
	}
}
