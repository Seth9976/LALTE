using System;
using UnityEngine;

namespace Rewired
{
	// Token: 0x02000083 RID: 131
	public interface IControllerTemplateStick : IControllerTemplateElement
	{
		// Token: 0x170001BE RID: 446
		// (get) Token: 0x0600059C RID: 1436
		Vector3 value { get; }

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x0600059D RID: 1437
		Vector3 valuePrev { get; }

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x0600059E RID: 1438
		IControllerTemplateAxis horizontal { get; }

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x0600059F RID: 1439
		IControllerTemplateAxis vertical { get; }

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060005A0 RID: 1440
		IControllerTemplateAxis rotation { get; }
	}
}
