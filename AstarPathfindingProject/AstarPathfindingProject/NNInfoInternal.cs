using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000013 RID: 19
	public struct NNInfoInternal
	{
		// Token: 0x06000186 RID: 390 RVA: 0x00008402 File Offset: 0x00006602
		public NNInfoInternal(GraphNode node)
		{
			this.node = node;
			this.constrainedNode = null;
			this.clampedPosition = Vector3.zero;
			this.constClampedPosition = Vector3.zero;
			this.UpdateInfo();
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00008430 File Offset: 0x00006630
		public void UpdateInfo()
		{
			this.clampedPosition = ((this.node != null) ? ((Vector3)this.node.position) : Vector3.zero);
			this.constClampedPosition = ((this.constrainedNode != null) ? ((Vector3)this.constrainedNode.position) : Vector3.zero);
		}

		// Token: 0x040000EF RID: 239
		public GraphNode node;

		// Token: 0x040000F0 RID: 240
		public GraphNode constrainedNode;

		// Token: 0x040000F1 RID: 241
		public Vector3 clampedPosition;

		// Token: 0x040000F2 RID: 242
		public Vector3 constClampedPosition;
	}
}
