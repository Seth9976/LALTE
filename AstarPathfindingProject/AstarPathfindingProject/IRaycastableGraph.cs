using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200001A RID: 26
	public interface IRaycastableGraph
	{
		// Token: 0x0600019B RID: 411
		bool Linecast(Vector3 start, Vector3 end);

		// Token: 0x0600019C RID: 412
		bool Linecast(Vector3 start, Vector3 end, GraphNode hint);

		// Token: 0x0600019D RID: 413
		bool Linecast(Vector3 start, Vector3 end, GraphNode hint, out GraphHitInfo hit);

		// Token: 0x0600019E RID: 414
		bool Linecast(Vector3 start, Vector3 end, GraphNode hint, out GraphHitInfo hit, List<GraphNode> trace);

		// Token: 0x0600019F RID: 415
		bool Linecast(Vector3 start, Vector3 end, out GraphHitInfo hit, List<GraphNode> trace, Func<GraphNode, bool> filter);
	}
}
