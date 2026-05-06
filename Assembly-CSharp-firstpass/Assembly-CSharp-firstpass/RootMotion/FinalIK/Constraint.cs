using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001A6 RID: 422
	[Serializable]
	public abstract class Constraint
	{
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000B70 RID: 2928 RVA: 0x0000E523 File Offset: 0x0000C723
		public bool isValid
		{
			get
			{
				return this.transform != null;
			}
		}

		// Token: 0x06000B71 RID: 2929
		public abstract void UpdateConstraint();

		// Token: 0x040007D9 RID: 2009
		public Transform transform;

		// Token: 0x040007DA RID: 2010
		public float weight;
	}
}
