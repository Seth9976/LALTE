using System;
using System.Collections.Generic;

namespace Rewired.Interfaces
{
	// Token: 0x0200020B RID: 523
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = false)]
	[CustomObfuscation(rename = false)]
	internal interface IInputSource : IDisposable
	{
		// Token: 0x14000033 RID: 51
		// (add) Token: 0x0600190F RID: 6415
		// (remove) Token: 0x06001910 RID: 6416
		event Action DeviceChangedEvent;

		// Token: 0x06001911 RID: 6417
		void SystemDeviceConnected();

		// Token: 0x06001912 RID: 6418
		void SystemDeviceDisconnected();

		// Token: 0x06001913 RID: 6419
		void Update();

		// Token: 0x06001914 RID: 6420
		void UpdateDevices(UpdateLoopType updateLoop);

		// Token: 0x06001915 RID: 6421
		void UpdateFinished();

		// Token: 0x06001916 RID: 6422
		IList<TJoy> GetJoysticks<TJoy>() where TJoy : class;
	}
}
