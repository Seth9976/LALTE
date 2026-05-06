using System;
using UnityEngine;

// Token: 0x020001B1 RID: 433
public class SplitGame : MiniGame
{
	// Token: 0x060016C6 RID: 5830 RVA: 0x000CEEA7 File Offset: 0x000CD0A7
	public override void OnInit()
	{
		this.logicScript.Init();
	}

	// Token: 0x060016C7 RID: 5831 RVA: 0x000CEEB4 File Offset: 0x000CD0B4
	public override void OnReset(bool bLoadState = false)
	{
		this.logicScript.OnReset(bLoadState);
	}

	// Token: 0x060016C8 RID: 5832 RVA: 0x000CEEC2 File Offset: 0x000CD0C2
	public override void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		this.logicScript.LoadState(hLoadData);
	}

	// Token: 0x060016C9 RID: 5833 RVA: 0x000CEED0 File Offset: 0x000CD0D0
	public override void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		this.logicScript.SaveState(hSaveData);
	}

	// Token: 0x060016CA RID: 5834 RVA: 0x000CEEDE File Offset: 0x000CD0DE
	public override void OnActivate()
	{
		base.gameObject.SetActive(true);
		this.logicScript.OnActivate();
	}

	// Token: 0x060016CB RID: 5835 RVA: 0x000CEEF7 File Offset: 0x000CD0F7
	public override void OnDeactivate()
	{
		this.logicScript.OnDeactivate();
		base.gameObject.SetActive(false);
	}

	// Token: 0x060016CC RID: 5836 RVA: 0x000CEF10 File Offset: 0x000CD110
	public override bool IsFinished()
	{
		return this.logicScript.IsQuitGameRequested();
	}

	// Token: 0x060016CD RID: 5837 RVA: 0x000CEF1D File Offset: 0x000CD11D
	public override void OnUpdate(float fDeltaTime)
	{
		this.logicScript.OnUpdate(fDeltaTime);
	}

	// Token: 0x04001C29 RID: 7209
	public SplitLogic logicScript;

	// Token: 0x04001C2A RID: 7210
	public SplitConfig gameConfig;

	// Token: 0x04001C2B RID: 7211
	public Camera gameCamera;

	// Token: 0x04001C2C RID: 7212
	public GameObject boardParent;

	// Token: 0x04001C2D RID: 7213
	public GameObject scoreCounterParent;

	// Token: 0x04001C2E RID: 7214
	public GameObject splitCounterParent;

	// Token: 0x04001C2F RID: 7215
	public GameObject explodeCounterParent;

	// Token: 0x04001C30 RID: 7216
	public GameObject explodePreviewParent;

	// Token: 0x04001C31 RID: 7217
	public GameObject splitDirectorParent;

	// Token: 0x04001C32 RID: 7218
	public GameObject gameResultParent;

	// Token: 0x04001C33 RID: 7219
	public GameObject mainMenuParent;

	// Token: 0x04001C34 RID: 7220
	public GameObject pauseMenuParent;

	// Token: 0x04001C35 RID: 7221
	public GameObject highScoresParent;

	// Token: 0x04001C36 RID: 7222
	public GameObject miniGameParent;
}
