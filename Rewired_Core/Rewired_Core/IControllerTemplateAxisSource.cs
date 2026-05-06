using System;

namespace Rewired
{
	// Token: 0x0200008B RID: 139
	public interface IControllerTemplateAxisSource : IControllerTemplateElementSource
	{
		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060005CA RID: 1482
		bool splitAxis { get; }

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060005CB RID: 1483
		IControllerElementTarget fullTarget { get; }

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060005CC RID: 1484
		IControllerElementTarget positiveTarget { get; }

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060005CD RID: 1485
		IControllerElementTarget negativeTarget { get; }
	}
}
