using System;
using UnityEngine;

namespace Rewired
{
	// Token: 0x02000087 RID: 135
	public interface IControllerTemplateHat : IControllerTemplateElement
	{
		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x060005B1 RID: 1457
		Vector2 value { get; }

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x060005B2 RID: 1458
		Vector2 valuePrev { get; }

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x060005B3 RID: 1459
		IControllerTemplateButton up { get; }

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x060005B4 RID: 1460
		IControllerTemplateButton upRight { get; }

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x060005B5 RID: 1461
		IControllerTemplateButton right { get; }

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x060005B6 RID: 1462
		IControllerTemplateButton downRight { get; }

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x060005B7 RID: 1463
		IControllerTemplateButton down { get; }

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x060005B8 RID: 1464
		IControllerTemplateButton downLeft { get; }

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x060005B9 RID: 1465
		IControllerTemplateButton left { get; }

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x060005BA RID: 1466
		IControllerTemplateButton upLeft { get; }
	}
}
