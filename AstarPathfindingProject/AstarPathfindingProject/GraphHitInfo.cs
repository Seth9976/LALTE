using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000010 RID: 16
	public struct GraphHitInfo
	{
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600017C RID: 380 RVA: 0x00008290 File Offset: 0x00006490
		public float distance
		{
			get
			{
				return (this.point - this.origin).magnitude;
			}
		}

		// Token: 0x0600017D RID: 381 RVA: 0x000082B6 File Offset: 0x000064B6
		public GraphHitInfo(Vector3 point)
		{
			this.tangentOrigin = Vector3.zero;
			this.origin = Vector3.zero;
			this.point = point;
			this.node = null;
			this.tangent = Vector3.zero;
		}

		// Token: 0x040000E1 RID: 225
		public Vector3 origin;

		// Token: 0x040000E2 RID: 226
		public Vector3 point;

		// Token: 0x040000E3 RID: 227
		public GraphNode node;

		// Token: 0x040000E4 RID: 228
		public Vector3 tangentOrigin;

		// Token: 0x040000E5 RID: 229
		public Vector3 tangent;
	}
}
