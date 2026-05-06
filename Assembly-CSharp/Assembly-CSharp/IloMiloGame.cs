using System;
using UnityEngine;

// Token: 0x020001A9 RID: 425
public class IloMiloGame : MiniGame
{
	// Token: 0x060015BD RID: 5565 RVA: 0x000BA673 File Offset: 0x000B8873
	public override void OnInit()
	{
		this.logicScript.Init();
	}

	// Token: 0x060015BE RID: 5566 RVA: 0x000BA680 File Offset: 0x000B8880
	public override void OnReset(bool bLoadState = false)
	{
		this.logicScript.OnReset(bLoadState);
	}

	// Token: 0x060015BF RID: 5567 RVA: 0x000BA68E File Offset: 0x000B888E
	public override void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		this.logicScript.LoadState(hLoadData);
		this.logicScript.OnReset(true);
	}

	// Token: 0x060015C0 RID: 5568 RVA: 0x000BA6A8 File Offset: 0x000B88A8
	public override void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		this.logicScript.SaveState(hSaveData);
	}

	// Token: 0x060015C1 RID: 5569 RVA: 0x000BA6B6 File Offset: 0x000B88B6
	public override void OnActivate()
	{
		base.gameObject.SetActive(true);
		this.logicScript.OnActivate();
	}

	// Token: 0x060015C2 RID: 5570 RVA: 0x000BA6CF File Offset: 0x000B88CF
	public override void OnDeactivate()
	{
		this.logicScript.OnDeactivate();
		base.gameObject.SetActive(false);
	}

	// Token: 0x060015C3 RID: 5571 RVA: 0x000BA6E8 File Offset: 0x000B88E8
	public override bool IsFinished()
	{
		return this.logicScript.IsQuitGameRequested();
	}

	// Token: 0x060015C4 RID: 5572 RVA: 0x000BA6F5 File Offset: 0x000B88F5
	public override void OnUpdate(float fDeltaTime)
	{
		this.logicScript.OnUpdate(fDeltaTime);
	}

	// Token: 0x04001A31 RID: 6705
	public IloMiloLogic logicScript;

	// Token: 0x04001A32 RID: 6706
	public IloMiloConfig gameConfig;

	// Token: 0x04001A33 RID: 6707
	public Camera gameCamera;

	// Token: 0x04001A34 RID: 6708
	public GameObject mainMenuParent;

	// Token: 0x04001A35 RID: 6709
	public GameObject howToPlayParent;

	// Token: 0x04001A36 RID: 6710
	public GameObject ingameParent;

	// Token: 0x04001A37 RID: 6711
	public GameObject ingameMenuParent;
}
