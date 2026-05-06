using System;
using UnityEngine;

namespace Rewired
{
	// Token: 0x02000088 RID: 136
	public interface IControllerTemplateYoke : IControllerTemplateElement
	{
		// Token: 0x170001DD RID: 477
		// (get) Token: 0x060005BB RID: 1467
		Vector2 value { get; }

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x060005BC RID: 1468
		Vector2 valuePrev { get; }

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x060005BD RID: 1469
		IControllerTemplateAxis rotation { get; }

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x060005BE RID: 1470
		IControllerTemplateAxis pushPull { get; }
	}
}
