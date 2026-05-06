using System;
using UnityEngine;

namespace Rewired
{
	// Token: 0x02000084 RID: 132
	public interface IControllerTemplateThumbStick : IControllerTemplateElement
	{
		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x060005A1 RID: 1441
		Vector2 value { get; }

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x060005A2 RID: 1442
		Vector2 valuePrev { get; }

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x060005A3 RID: 1443
		IControllerTemplateAxis horizontal { get; }

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060005A4 RID: 1444
		IControllerTemplateAxis vertical { get; }

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x060005A5 RID: 1445
		IControllerTemplateButton press { get; }
	}
}
