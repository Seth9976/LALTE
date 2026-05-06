using System;
using UnityEngine;

namespace RootMotion
{
	// Token: 0x02000198 RID: 408
	public class InspectorComment : PropertyAttribute
	{
		// Token: 0x06000AE8 RID: 2792 RVA: 0x0000C481 File Offset: 0x0000A681
		public InspectorComment(string name)
		{
			this.name = name;
			this.color = "white";
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x0000C4A6 File Offset: 0x0000A6A6
		public InspectorComment(string name, string color)
		{
			this.name = name;
			this.color = color;
		}

		// Token: 0x04000796 RID: 1942
		public string name;

		// Token: 0x04000797 RID: 1943
		public string color = "white";
	}
}
