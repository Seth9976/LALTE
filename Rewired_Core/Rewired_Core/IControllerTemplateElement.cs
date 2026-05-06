using System;

namespace Rewired
{
	// Token: 0x02000080 RID: 128
	public interface IControllerTemplateElement
	{
		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000587 RID: 1415
		int id { get; }

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000588 RID: 1416
		string descriptiveName { get; }

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000589 RID: 1417
		ControllerTemplateElementType type { get; }

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x0600058A RID: 1418
		bool exists { get; }

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x0600058B RID: 1419
		IControllerTemplateElementSource source { get; }
	}
}
