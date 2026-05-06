using System;

namespace Rewired
{
	// Token: 0x02000086 RID: 134
	public interface IControllerTemplateThrottle : IControllerTemplateElement
	{
		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060005AD RID: 1453
		float value { get; }

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060005AE RID: 1454
		float valuePrev { get; }

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060005AF RID: 1455
		IControllerTemplateAxis throttle { get; }

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060005B0 RID: 1456
		IControllerTemplateButton minDetent { get; }
	}
}
