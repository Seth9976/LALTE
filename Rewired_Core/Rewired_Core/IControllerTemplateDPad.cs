using System;
using UnityEngine;

namespace Rewired
{
	// Token: 0x02000085 RID: 133
	public interface IControllerTemplateDPad : IControllerTemplateElement
	{
		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x060005A6 RID: 1446
		Vector2 value { get; }

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x060005A7 RID: 1447
		Vector2 valuePrev { get; }

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x060005A8 RID: 1448
		IControllerTemplateButton up { get; }

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x060005A9 RID: 1449
		IControllerTemplateButton right { get; }

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060005AA RID: 1450
		IControllerTemplateButton down { get; }

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060005AB RID: 1451
		IControllerTemplateButton left { get; }

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x060005AC RID: 1452
		IControllerTemplateButton press { get; }
	}
}
