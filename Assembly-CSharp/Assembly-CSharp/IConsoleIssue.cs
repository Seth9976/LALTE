using System;

// Token: 0x020000D8 RID: 216
public interface IConsoleIssue
{
	// Token: 0x06000A61 RID: 2657
	void Init();

	// Token: 0x06000A62 RID: 2658
	void OnReset();

	// Token: 0x06000A63 RID: 2659
	void LoadState(SaveHandler.SAVESLOT hLoadData);

	// Token: 0x06000A64 RID: 2660
	void SaveState(SaveHandler.SAVESLOT hSaveData);

	// Token: 0x06000A65 RID: 2661
	void OnStart();

	// Token: 0x06000A66 RID: 2662
	void OnSuspend();

	// Token: 0x06000A67 RID: 2663
	void OnAnimTrigger(ConsoleLogic.ConsoleIssueAnimTrigger nAnimEvent);

	// Token: 0x06000A68 RID: 2664
	bool IsDebugMenuBlocked();

	// Token: 0x06000A69 RID: 2665
	Interact GetCrashInteract();

	// Token: 0x06000A6A RID: 2666
	bool IsCrashPending(Interact hInteract);

	// Token: 0x06000A6B RID: 2667
	void OnUpdate(float fDeltaTime);

	// Token: 0x06000A6C RID: 2668
	void OnPassiveUpdate(float fDeltaTime);
}
