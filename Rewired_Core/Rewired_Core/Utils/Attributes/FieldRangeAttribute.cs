using System;
using UnityEngine;

namespace Rewired.Utils.Attributes
{
	// Token: 0x020004F3 RID: 1267
	[AttributeUsage(256, AllowMultiple = false, Inherited = true)]
	public class FieldRangeAttribute : PropertyAttribute
	{
		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x060033D8 RID: 13272 RVA: 0x000369D0 File Offset: 0x00034BD0
		public float minFloat
		{
			get
			{
				return this.eWwospUXVpaDUHZQBVWfGsKEVwwA;
			}
		}

		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x060033D9 RID: 13273 RVA: 0x000369D8 File Offset: 0x00034BD8
		public float maxFloat
		{
			get
			{
				return this.pjwWyZUkjOsSRXtzAxywUewkAOQA;
			}
		}

		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x060033DA RID: 13274 RVA: 0x000369E0 File Offset: 0x00034BE0
		public int minInt
		{
			get
			{
				return this.xxEoVRlRTJAdhMJpOUllPJEffFQKA;
			}
		}

		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x060033DB RID: 13275 RVA: 0x000369E8 File Offset: 0x00034BE8
		public int maxInt
		{
			get
			{
				return this.eXOLnZAxRvqMcCqzQXCEMrTHRcHt;
			}
		}

		// Token: 0x060033DC RID: 13276 RVA: 0x000369F0 File Offset: 0x00034BF0
		public FieldRangeAttribute(float A_1, float A_2)
		{
			this.eWwospUXVpaDUHZQBVWfGsKEVwwA = A_1;
			this.pjwWyZUkjOsSRXtzAxywUewkAOQA = A_2;
			this.xxEoVRlRTJAdhMJpOUllPJEffFQKA = (int)A_1;
			this.eXOLnZAxRvqMcCqzQXCEMrTHRcHt = (int)A_2;
		}

		// Token: 0x060033DD RID: 13277 RVA: 0x00036A16 File Offset: 0x00034C16
		public FieldRangeAttribute(int A_1, int A_2)
		{
			this.xxEoVRlRTJAdhMJpOUllPJEffFQKA = A_1;
			this.eXOLnZAxRvqMcCqzQXCEMrTHRcHt = A_2;
			this.eWwospUXVpaDUHZQBVWfGsKEVwwA = (float)A_1;
			this.pjwWyZUkjOsSRXtzAxywUewkAOQA = (float)A_2;
		}

		// Token: 0x04001D32 RID: 7474
		private float eWwospUXVpaDUHZQBVWfGsKEVwwA;

		// Token: 0x04001D33 RID: 7475
		private float pjwWyZUkjOsSRXtzAxywUewkAOQA;

		// Token: 0x04001D34 RID: 7476
		private int xxEoVRlRTJAdhMJpOUllPJEffFQKA;

		// Token: 0x04001D35 RID: 7477
		private int eXOLnZAxRvqMcCqzQXCEMrTHRcHt;
	}
}
