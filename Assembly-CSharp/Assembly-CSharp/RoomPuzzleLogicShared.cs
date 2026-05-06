using System;
using UnityEngine;

// Token: 0x0200015E RID: 350
public class RoomPuzzleLogicShared : MonoBehaviour
{
	// Token: 0x0600113F RID: 4415 RVA: 0x0008DBF7 File Offset: 0x0008BDF7
	public ReactHandler GetReactHandler()
	{
		return this.m_hReactHandler;
	}

	// Token: 0x06001140 RID: 4416 RVA: 0x0008DC00 File Offset: 0x0008BE00
	protected void SharedRoomPuzzleReset()
	{
		if (this.m_hReactHandler != null)
		{
			this.m_hReactHandler.ClearAll();
			FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
			levelLogic.OnApplyRenderParamsCallback = (FuzzyLogic.ApplyRenderParamsCallback)Delegate.Remove(levelLogic.OnApplyRenderParamsCallback, new FuzzyLogic.ApplyRenderParamsCallback(this.m_hReactHandler.ApplyRenderParams));
		}
	}

	// Token: 0x06001141 RID: 4417 RVA: 0x0008DC50 File Offset: 0x0008BE50
	protected void SharedRoomPuzzleActivate()
	{
		if (this.m_hReactHandler == null)
		{
			this.m_hReactHandler = new ReactHandler();
			this.m_hReactHandler.Init(false);
		}
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		levelLogic.OnApplyRenderParamsCallback = (FuzzyLogic.ApplyRenderParamsCallback)Delegate.Remove(levelLogic.OnApplyRenderParamsCallback, new FuzzyLogic.ApplyRenderParamsCallback(this.m_hReactHandler.ApplyRenderParams));
		FuzzyLogic levelLogic2 = SGFW.GameLogic.LevelLogic;
		levelLogic2.OnApplyRenderParamsCallback = (FuzzyLogic.ApplyRenderParamsCallback)Delegate.Combine(levelLogic2.OnApplyRenderParamsCallback, new FuzzyLogic.ApplyRenderParamsCallback(this.m_hReactHandler.ApplyRenderParams));
	}

	// Token: 0x06001142 RID: 4418 RVA: 0x0008DCDC File Offset: 0x0008BEDC
	protected void SharedRoomPuzzleDeactivate()
	{
		this.m_hReactHandler.ClearAll();
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		levelLogic.OnApplyRenderParamsCallback = (FuzzyLogic.ApplyRenderParamsCallback)Delegate.Remove(levelLogic.OnApplyRenderParamsCallback, new FuzzyLogic.ApplyRenderParamsCallback(this.m_hReactHandler.ApplyRenderParams));
	}

	// Token: 0x04001413 RID: 5139
	protected ReactHandler m_hReactHandler;
}
