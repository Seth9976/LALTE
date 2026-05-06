using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000068 RID: 104
	internal class TargetPool
	{
		// Token: 0x06000218 RID: 536 RVA: 0x000106EE File Offset: 0x0000E8EE
		internal TargetPool()
		{
			this.m_Pool = new List<int>();
			this.Get();
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00010708 File Offset: 0x0000E908
		internal int Get()
		{
			int num = this.Get(this.m_Current);
			this.m_Current++;
			return num;
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00010724 File Offset: 0x0000E924
		private int Get(int i)
		{
			int num;
			if (this.m_Pool.Count > i)
			{
				num = this.m_Pool[i];
			}
			else
			{
				while (this.m_Pool.Count <= i)
				{
					this.m_Pool.Add(Shader.PropertyToID("_TargetPool" + i.ToString()));
				}
				num = this.m_Pool[i];
			}
			return num;
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0001078B File Offset: 0x0000E98B
		internal void Reset()
		{
			this.m_Current = 0;
		}

		// Token: 0x04000259 RID: 601
		private readonly List<int> m_Pool;

		// Token: 0x0400025A RID: 602
		private int m_Current;
	}
}
