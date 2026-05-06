using System;

namespace UnityEngine
{
	// Token: 0x020001D5 RID: 469
	[AttributeUsage(256, Inherited = true, AllowMultiple = false)]
	public abstract class PropertyAttribute : Attribute
	{
		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x060015D8 RID: 5592 RVA: 0x0002316D File Offset: 0x0002136D
		// (set) Token: 0x060015D9 RID: 5593 RVA: 0x00023175 File Offset: 0x00021375
		public int order { get; set; }
	}
}
