using System;

namespace Rewired.Interfaces
{
	// Token: 0x0200020F RID: 527
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = false)]
	[CustomObfuscation(rename = false)]
	internal interface IUnifiedKeyboardSource
	{
		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06001925 RID: 6437
		InputSource inputSource { get; }

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06001926 RID: 6438
		HardwareControllerMap_Game hardwareMap { get; }

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06001927 RID: 6439
		int buttonCount { get; }

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06001928 RID: 6440
		Controller.Extension controllerExtension { get; }

		// Token: 0x06001929 RID: 6441
		void UpdateInputData(ControllerDataUpdater dataUpdater);

		// Token: 0x0600192A RID: 6442
		void Clear();
	}
}
