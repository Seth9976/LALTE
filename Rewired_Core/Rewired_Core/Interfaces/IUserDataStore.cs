using System;

namespace Rewired.Interfaces
{
	// Token: 0x02000215 RID: 533
	public interface IUserDataStore
	{
		// Token: 0x0600193C RID: 6460
		void Save();

		// Token: 0x0600193D RID: 6461
		void SaveControllerData(int playerId, ControllerType controllerType, int controllerId);

		// Token: 0x0600193E RID: 6462
		void SaveControllerData(ControllerType controllerType, int controllerId);

		// Token: 0x0600193F RID: 6463
		void SavePlayerData(int playerId);

		// Token: 0x06001940 RID: 6464
		void SaveInputBehavior(int playerId, int behaviorId);

		// Token: 0x06001941 RID: 6465
		void Load();

		// Token: 0x06001942 RID: 6466
		void LoadControllerData(int playerId, ControllerType controllerType, int controllerId);

		// Token: 0x06001943 RID: 6467
		void LoadControllerData(ControllerType controllerType, int controllerId);

		// Token: 0x06001944 RID: 6468
		void LoadPlayerData(int playerId);

		// Token: 0x06001945 RID: 6469
		void LoadInputBehavior(int playerId, int behaviorId);
	}
}
