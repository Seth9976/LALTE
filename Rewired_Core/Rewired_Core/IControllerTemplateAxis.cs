using System;

namespace Rewired
{
	// Token: 0x02000082 RID: 130
	public interface IControllerTemplateAxis : IControllerTemplateElement
	{
		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000595 RID: 1429
		string positiveDescriptiveName { get; }

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000596 RID: 1430
		string negativeDescriptiveName { get; }

		// Token: 0x06000597 RID: 1431
		string GetDescriptiveName(AxisRange axisRange);

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000598 RID: 1432
		float value { get; }

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000599 RID: 1433
		float valuePrev { get; }

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x0600059A RID: 1434
		IControllerTemplateAxisSource source { get; }

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x0600059B RID: 1435
		IControllerTemplateButton AsButton { get; }
	}
}
