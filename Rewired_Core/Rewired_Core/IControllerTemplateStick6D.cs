using System;
using UnityEngine;

namespace Rewired
{
	// Token: 0x02000089 RID: 137
	public interface IControllerTemplateStick6D : IControllerTemplateElement
	{
		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x060005BF RID: 1471
		Vector3 position { get; }

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x060005C0 RID: 1472
		Vector3 positionPrev { get; }

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x060005C1 RID: 1473
		Vector3 rotation { get; }

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060005C2 RID: 1474
		Vector3 rotationPrev { get; }

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060005C3 RID: 1475
		IControllerTemplateAxis positionX { get; }

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060005C4 RID: 1476
		IControllerTemplateAxis positionY { get; }

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060005C5 RID: 1477
		IControllerTemplateAxis positionZ { get; }

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060005C6 RID: 1478
		IControllerTemplateAxis rotationX { get; }

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060005C7 RID: 1479
		IControllerTemplateAxis rotationY { get; }

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060005C8 RID: 1480
		IControllerTemplateAxis rotationZ { get; }
	}
}
