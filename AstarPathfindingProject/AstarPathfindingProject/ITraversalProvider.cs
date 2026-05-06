using System;

namespace Pathfinding
{
	// Token: 0x0200004D RID: 77
	public interface ITraversalProvider
	{
		// Token: 0x0600039A RID: 922
		bool CanTraverse(Path path, GraphNode node);

		// Token: 0x0600039B RID: 923
		uint GetTraversalCost(Path path, GraphNode node);
	}
}
