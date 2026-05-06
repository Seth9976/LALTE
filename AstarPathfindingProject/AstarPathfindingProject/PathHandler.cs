using System;
using System.Text;

namespace Pathfinding
{
	// Token: 0x02000052 RID: 82
	public class PathHandler
	{
		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x000146AB File Offset: 0x000128AB
		public ushort PathID
		{
			get
			{
				return this.pathID;
			}
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x000146B3 File Offset: 0x000128B3
		public PathHandler(int threadID, int totalThreadCount)
		{
			this.threadID = threadID;
			this.totalThreadCount = totalThreadCount;
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x000146F0 File Offset: 0x000128F0
		public void InitializeForPath(Path p)
		{
			this.pathID = p.pathID;
			this.heap.Clear();
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x00014709 File Offset: 0x00012909
		public void DestroyNode(GraphNode node)
		{
			PathNode pathNode = this.GetPathNode(node);
			pathNode.node = null;
			pathNode.parent = null;
			pathNode.pathID = 0;
			pathNode.G = 0U;
			pathNode.H = 0U;
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x00014734 File Offset: 0x00012934
		public void InitializeNode(GraphNode node)
		{
			int nodeIndex = node.NodeIndex;
			if (nodeIndex >= this.nodes.Length)
			{
				PathNode[] array = new PathNode[Math.Max(128, this.nodes.Length * 2)];
				this.nodes.CopyTo(array, 0);
				for (int i = this.nodes.Length; i < array.Length; i++)
				{
					array[i] = new PathNode();
				}
				this.nodes = array;
			}
			this.nodes[nodeIndex].node = node;
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x000147AC File Offset: 0x000129AC
		public PathNode GetPathNode(int nodeIndex)
		{
			return this.nodes[nodeIndex];
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x000147B6 File Offset: 0x000129B6
		public PathNode GetPathNode(GraphNode node)
		{
			return this.nodes[node.NodeIndex];
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x000147C8 File Offset: 0x000129C8
		public void ClearPathIDs()
		{
			for (int i = 0; i < this.nodes.Length; i++)
			{
				if (this.nodes[i] != null)
				{
					this.nodes[i].pathID = 0;
				}
			}
		}

		// Token: 0x0400026D RID: 621
		private ushort pathID;

		// Token: 0x0400026E RID: 622
		public readonly int threadID;

		// Token: 0x0400026F RID: 623
		public readonly int totalThreadCount;

		// Token: 0x04000270 RID: 624
		public readonly BinaryHeap heap = new BinaryHeap(128);

		// Token: 0x04000271 RID: 625
		public PathNode[] nodes = new PathNode[0];

		// Token: 0x04000272 RID: 626
		public readonly StringBuilder DebugStringBuilder = new StringBuilder();
	}
}
