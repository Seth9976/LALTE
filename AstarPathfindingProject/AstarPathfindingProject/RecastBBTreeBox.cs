using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200006E RID: 110
	public class RecastBBTreeBox
	{
		// Token: 0x060005EA RID: 1514 RVA: 0x0002388C File Offset: 0x00021A8C
		public RecastBBTreeBox(RecastMeshObj mesh)
		{
			this.mesh = mesh;
			Vector3 min = mesh.bounds.min;
			Vector3 max = mesh.bounds.max;
			this.rect = Rect.MinMaxRect(min.x, min.z, max.x, max.z);
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x000238E1 File Offset: 0x00021AE1
		public bool Contains(Vector3 p)
		{
			return this.rect.Contains(p);
		}

		// Token: 0x04000362 RID: 866
		public Rect rect;

		// Token: 0x04000363 RID: 867
		public RecastMeshObj mesh;

		// Token: 0x04000364 RID: 868
		public RecastBBTreeBox c1;

		// Token: 0x04000365 RID: 869
		public RecastBBTreeBox c2;
	}
}
