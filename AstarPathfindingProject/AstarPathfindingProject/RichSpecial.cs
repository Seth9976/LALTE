using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200000D RID: 13
	public class RichSpecial : RichPathPart
	{
		// Token: 0x06000158 RID: 344 RVA: 0x000078D3 File Offset: 0x00005AD3
		public override void OnEnterPool()
		{
			this.nodeLink = null;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x000078DC File Offset: 0x00005ADC
		public RichSpecial Initialize(NodeLink2 nodeLink, GraphNode first)
		{
			this.nodeLink = nodeLink;
			if (first == nodeLink.startNode)
			{
				this.first = nodeLink.StartTransform;
				this.second = nodeLink.EndTransform;
				this.reverse = false;
			}
			else
			{
				this.first = nodeLink.EndTransform;
				this.second = nodeLink.StartTransform;
				this.reverse = true;
			}
			return this;
		}

		// Token: 0x040000BC RID: 188
		public NodeLink2 nodeLink;

		// Token: 0x040000BD RID: 189
		public Transform first;

		// Token: 0x040000BE RID: 190
		public Transform second;

		// Token: 0x040000BF RID: 191
		public bool reverse;
	}
}
