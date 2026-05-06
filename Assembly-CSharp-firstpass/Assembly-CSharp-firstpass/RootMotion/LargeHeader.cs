using System;
using UnityEngine;

namespace RootMotion
{
	// Token: 0x0200019B RID: 411
	public class LargeHeader : PropertyAttribute
	{
		// Token: 0x06000B09 RID: 2825 RVA: 0x0000CDC0 File Offset: 0x0000AFC0
		public LargeHeader(string name)
		{
			this.name = name;
			this.color = "white";
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x0000CDE5 File Offset: 0x0000AFE5
		public LargeHeader(string name, string color)
		{
			this.name = name;
			this.color = color;
		}

		// Token: 0x040007B4 RID: 1972
		public string name;

		// Token: 0x040007B5 RID: 1973
		public string color = "white";
	}
}
