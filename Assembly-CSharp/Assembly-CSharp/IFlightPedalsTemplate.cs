using System;

namespace Rewired
{
	// Token: 0x020001B8 RID: 440
	public interface IFlightPedalsTemplate : IControllerTemplate
	{
		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060017D9 RID: 6105
		IControllerTemplateAxis leftPedal { get; }

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060017DA RID: 6106
		IControllerTemplateAxis rightPedal { get; }

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060017DB RID: 6107
		IControllerTemplateAxis slide { get; }
	}
}
