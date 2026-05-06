using System;

namespace Pathfinding
{
	// Token: 0x0200005E RID: 94
	public interface INavmesh
	{
		// Token: 0x060004F7 RID: 1271
		void GetNodes(Action<GraphNode> del);
	}
}
