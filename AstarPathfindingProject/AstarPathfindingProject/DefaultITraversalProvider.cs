using System;

namespace Pathfinding
{
	// Token: 0x0200004E RID: 78
	public static class DefaultITraversalProvider
	{
		// Token: 0x0600039C RID: 924 RVA: 0x000139DC File Offset: 0x00011BDC
		public static bool CanTraverse(Path path, GraphNode node)
		{
			return node.Walkable && ((path.enabledTags >> (int)node.Tag) & 1) != 0;
		}

		// Token: 0x0600039D RID: 925 RVA: 0x000139FD File Offset: 0x00011BFD
		public static uint GetTraversalCost(Path path, GraphNode node)
		{
			return path.GetTagPenalty((int)node.Tag) + node.Penalty;
		}
	}
}
