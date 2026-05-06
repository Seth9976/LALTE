using System;
using UnityEngine;

namespace Rewired
{
	// Token: 0x0200008D RID: 141
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	internal interface IControllerTemplateAxis2D : IControllerTemplateElement
	{
		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060005CF RID: 1487
		Vector2 value { get; }

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060005D0 RID: 1488
		Vector2 valuePrev { get; }

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060005D1 RID: 1489
		IControllerTemplateAxis horizontal { get; }

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060005D2 RID: 1490
		IControllerTemplateAxis vertical { get; }
	}
}
