using System;
using UnityEngine;

namespace Rewired
{
	// Token: 0x0200008E RID: 142
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	internal interface IControllerTemplateAxis3D : IControllerTemplateElement
	{
		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060005D3 RID: 1491
		Vector3 value { get; }

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060005D4 RID: 1492
		Vector3 valuePrev { get; }

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060005D5 RID: 1493
		IControllerTemplateAxis horizontal { get; }

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060005D6 RID: 1494
		IControllerTemplateAxis vertical { get; }

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060005D7 RID: 1495
		IControllerTemplateAxis depth { get; }
	}
}
