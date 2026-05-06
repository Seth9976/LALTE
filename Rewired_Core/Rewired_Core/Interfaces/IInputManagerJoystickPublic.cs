using System;

namespace Rewired.Interfaces
{
	// Token: 0x0200020A RID: 522
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = false)]
	internal interface IInputManagerJoystickPublic
	{
		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06001905 RID: 6405
		int rewiredId { get; }

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06001906 RID: 6406
		int inputManagerId { get; }

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06001907 RID: 6407
		string name { get; }

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06001908 RID: 6408
		long? systemId { get; }

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06001909 RID: 6409
		int unityId { get; }

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x0600190A RID: 6410
		Controller.Extension extension { get; }

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x0600190B RID: 6411
		Guid instanceGuid { get; }

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x0600190C RID: 6412
		Guid persistentGuid { get; }

		// Token: 0x0600190D RID: 6413
		void SetVibration(float amount, int motorIndex);

		// Token: 0x0600190E RID: 6414
		void StopVibration();
	}
}
