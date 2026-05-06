using System;
using System.Collections.Generic;

namespace Rewired
{
	// Token: 0x0200007F RID: 127
	public interface IControllerTemplate
	{
		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x0600057F RID: 1407
		Controller controller { get; }

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000580 RID: 1408
		string name { get; }

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000581 RID: 1409
		Guid typeGuid { get; }

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000582 RID: 1410
		IList<IControllerTemplateElement> elements { get; }

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000583 RID: 1411
		int elementCount { get; }

		// Token: 0x06000584 RID: 1412
		IControllerTemplateElement GetElement(int id);

		// Token: 0x06000585 RID: 1413
		T GetElement<T>(int id) where T : class, IControllerTemplateElement;

		// Token: 0x06000586 RID: 1414
		int GetElementTargets(ControllerElementTarget target, IList<ControllerTemplateElementTarget> results);
	}
}
