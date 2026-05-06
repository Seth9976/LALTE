using System;
using UnityEngine;

namespace Rewired
{
	// Token: 0x0200008F RID: 143
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal interface IControllerTemplateAxis6D : IControllerTemplateElement
	{
		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060005D8 RID: 1496
		Vector3 position { get; }

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060005D9 RID: 1497
		Vector3 positionPrev { get; }

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060005DA RID: 1498
		Vector3 rotation { get; }

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060005DB RID: 1499
		Vector3 rotationPrev { get; }

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060005DC RID: 1500
		IControllerTemplateAxis positionX { get; }

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060005DD RID: 1501
		IControllerTemplateAxis positionY { get; }

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060005DE RID: 1502
		IControllerTemplateAxis positionZ { get; }

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060005DF RID: 1503
		IControllerTemplateAxis rotationX { get; }

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060005E0 RID: 1504
		IControllerTemplateAxis rotationY { get; }

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060005E1 RID: 1505
		IControllerTemplateAxis rotationZ { get; }
	}
}
