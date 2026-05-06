using System;
using UnityEngine;

namespace Rewired.Utils.Attributes
{
	// Token: 0x020004F2 RID: 1266
	public class BitmaskToggleAttribute : PropertyAttribute
	{
		// Token: 0x060033D7 RID: 13271 RVA: 0x000369B3 File Offset: 0x00034BB3
		public BitmaskToggleAttribute(Type A_1)
		{
			this.propType = A_1;
		}

		// Token: 0x04001D2F RID: 7471
		public Type propType;

		// Token: 0x04001D30 RID: 7472
		public bool showNone = true;

		// Token: 0x04001D31 RID: 7473
		public bool showAll = true;
	}
}
