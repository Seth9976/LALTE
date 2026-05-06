using System;
using UnityEngine;

namespace Rewired.Interfaces
{
	// Token: 0x0200020E RID: 526
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = false)]
	internal interface IUnifiedMouseSource
	{
		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x0600191D RID: 6429
		InputSource inputSource { get; }

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x0600191E RID: 6430
		HardwareControllerMap_Game hardwareMap { get; }

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x0600191F RID: 6431
		int axisCount { get; }

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06001920 RID: 6432
		int buttonCount { get; }

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06001921 RID: 6433
		Vector2 mousePosition { get; }

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06001922 RID: 6434
		Controller.Extension controllerExtension { get; }

		// Token: 0x06001923 RID: 6435
		void UpdateInputData(ControllerDataUpdater dataUpdater);

		// Token: 0x06001924 RID: 6436
		void Clear();
	}
}
