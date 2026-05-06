using System;

namespace Rewired
{
	// Token: 0x02000081 RID: 129
	public interface IControllerTemplateButton : IControllerTemplateElement
	{
		// Token: 0x170001AF RID: 431
		// (get) Token: 0x0600058C RID: 1420
		bool value { get; }

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x0600058D RID: 1421
		bool valuePrev { get; }

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x0600058E RID: 1422
		float pressure { get; }

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x0600058F RID: 1423
		float pressurePrev { get; }

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000590 RID: 1424
		bool justPressed { get; }

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000591 RID: 1425
		bool justReleased { get; }

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000592 RID: 1426
		bool justChangedState { get; }

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000593 RID: 1427
		IControllerTemplateButtonSource source { get; }

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000594 RID: 1428
		IControllerTemplateAxis AsAxis { get; }
	}
}
