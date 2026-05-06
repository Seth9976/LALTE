using System;

namespace Pathfinding
{
	// Token: 0x02000021 RID: 33
	public enum GraphUpdateThreading
	{
		// Token: 0x04000116 RID: 278
		UnityThread,
		// Token: 0x04000117 RID: 279
		SeparateThread,
		// Token: 0x04000118 RID: 280
		UnityInit,
		// Token: 0x04000119 RID: 281
		UnityPost = 4,
		// Token: 0x0400011A RID: 282
		SeparateAndUnityInit = 3
	}
}
