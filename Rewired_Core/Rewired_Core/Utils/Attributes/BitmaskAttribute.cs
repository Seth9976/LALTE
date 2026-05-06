using System;
using UnityEngine;

namespace Rewired.Utils.Attributes
{
	// Token: 0x020004F1 RID: 1265
	public class BitmaskAttribute : PropertyAttribute
	{
		// Token: 0x060033D6 RID: 13270 RVA: 0x000369A4 File Offset: 0x00034BA4
		public BitmaskAttribute(Type A_1)
		{
			this.propType = A_1;
		}

		// Token: 0x04001D2E RID: 7470
		public Type propType;
	}
}
