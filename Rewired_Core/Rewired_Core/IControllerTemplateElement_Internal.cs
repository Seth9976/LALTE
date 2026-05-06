using System;
using System.Collections.Generic;

namespace Rewired
{
	// Token: 0x02000090 RID: 144
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	internal interface IControllerTemplateElement_Internal
	{
		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060005E2 RID: 1506
		IControllerTemplate parent { get; }

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060005E3 RID: 1507
		int elementCount { get; }

		// Token: 0x060005E4 RID: 1508
		IControllerTemplateElement GetElement(int index);

		// Token: 0x060005E5 RID: 1509
		int GetElementTargets(ControllerElementTarget find, ref IList<ControllerTemplateElementTarget> list);
	}
}
