using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000056 RID: 86
	internal struct PostProcessEventComparer : IEqualityComparer<PostProcessEvent>
	{
		// Token: 0x06000120 RID: 288 RVA: 0x0000AC32 File Offset: 0x00008E32
		public bool Equals(PostProcessEvent x, PostProcessEvent y)
		{
			return x == y;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0000AC38 File Offset: 0x00008E38
		public int GetHashCode(PostProcessEvent obj)
		{
			return (int)obj;
		}
	}
}
