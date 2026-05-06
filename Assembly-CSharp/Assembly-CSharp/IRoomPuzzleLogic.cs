using System;

// Token: 0x0200015D RID: 349
public interface IRoomPuzzleLogic
{
	// Token: 0x0600113A RID: 4410
	void Init(RoomParent hRoom);

	// Token: 0x0600113B RID: 4411
	void OnReset();

	// Token: 0x0600113C RID: 4412
	void OnActivate();

	// Token: 0x0600113D RID: 4413
	void OnDeactivate();

	// Token: 0x0600113E RID: 4414
	void OnUpdate(float fDeltaTime);
}
